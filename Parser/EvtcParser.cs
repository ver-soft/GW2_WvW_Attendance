using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Reflection;
using System.Text;

namespace GW2_WvW_Attendance_Uploader.Parser
{
    public class EvtcParser
    {
        /// <summary>
        /// A very slim version of the parser to only capture attendance data
        /// Because we are not going into the combat details, the overhead is very small and fast
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="Exceptions.ParserException"></exception>
        public static FightMetadata? ParseMetadata(string filePath)
        {
            // Ensure the file exists
            if (!File.Exists(filePath))
            {
                throw new Exceptions.ParserException($"File {filePath} does not exist");
            }
            // Ensure it has the proper extension
            bool validExtension = filePath.EndsWith(".zevtc", StringComparison.OrdinalIgnoreCase) ||
                                  filePath.EndsWith(".evtc", StringComparison.OrdinalIgnoreCase) ||
                                  filePath.EndsWith(".evtc.zip", StringComparison.OrdinalIgnoreCase);
            if (!validExtension)
            {
                throw new Exceptions.ParserException($"File {filePath} is not a valid EVTC file");
            }


            var metadata = new FightMetadata();
            metadata.FileName = filePath;

            // Open the file stream (which may or may not be compressed)
            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            ZipArchive? archive = null;
            Stream? unzippedStream = null;
            Stream dataStream; // target reader which will be used later regarless of zipped or not

            // Check for compression
            if (filePath.EndsWith(".zevtc", StringComparison.OrdinalIgnoreCase) ||
                filePath.EndsWith(".evtc.zip", StringComparison.OrdinalIgnoreCase))
            {
                // it is compressed
                archive = new ZipArchive(fileStream, ZipArchiveMode.Read);
                if (archive.Entries.Count != 1)
                {
                    throw new Exceptions.ParserException($"File {filePath} is not a valid compressed EVTC file");
                }

                unzippedStream = archive.Entries[0].Open();
                dataStream = unzippedStream; // assign the unzipped stream to the dataStream for reading
            }
            else
            {
                // it is not compressed
                dataStream = fileStream; // assign the original file stream to the dataStream for reading
            }

            try
            {
                // assign the reader to the stream
                using var reader = new BinaryReader(dataStream, Encoding.UTF8, leaveOpen: true);

                // --- PHASE 1: HEADER & ENCOUNTER TYPE ---
                byte[] magic = reader.ReadBytes(4);
                byte[] buildBytes = reader.ReadBytes(8);
                metadata.EvtcVersion = Encoding.UTF8.GetString(buildBytes).TrimEnd('\0');

                byte revision = reader.ReadByte();
                metadata.BossId = reader.ReadUInt16(); // If this is 1, it's WvW!
                var details = Helpers.BossData.GetEncounterDetails(metadata.BossId);
                metadata.Category = details.Category;
                metadata.Subcategory = details.Subcategory;
                metadata.EncounterName = details.EncounterName;


                reader.ReadByte(); // Padding

                // --- PHASE 2: AGENTS (ATTENDEES & FILE OWNER) ---
                uint agentCount = reader.ReadUInt32();
                for (uint i = 0; i < agentCount; i++)
                {
                    ulong addr = reader.ReadUInt64();
                    uint prof = reader.ReadUInt32();
                    uint elite = reader.ReadUInt32();

                    // Skip toughness, concentration, healing, condition (8 bytes total)
                    reader.ReadBytes(12);

                    // The name field is 68 bytes, null-terminated.
                    // For players, it contains "CharacterName\0:AccountName\0Subgroup\0..."
                    byte[] nameBytes = reader.ReadBytes(68);

                    string rawNameString = Encoding.UTF8.GetString(nameBytes).TrimEnd('\0');
                    string[] nameParts = rawNameString.Split('\0');

                    // If it has an account name block, it's a real player character
                    if (nameParts.Length > 1 && !string.IsNullOrEmpty(nameParts[1]) && nameParts[1].StartsWith(":"))
                    {
                        bool isValidProfession = (prof >= 1 && prof <= 9) || prof >= 55;

                        if (isValidProfession)
                        {
                            var agent = new AgentInfo
                            {
                                CharacterName = nameParts[0],
                                AccountName = nameParts[1].TrimStart(':'),
                                AgentAddress = addr,
                                BossID = metadata.BossId
                            };

                            metadata.Attendees.Add(agent);
                        }
                    }
                }

                // --- EXTENSION: READ THE FIRST COMBAT EVENT FOR THE RECORDER ---
                // 1. Skip past the Skills array completely to land at the combat events
                uint skillCount = reader.ReadUInt32();
                for (uint i = 0; i < skillCount; i++)
                {
                    reader.ReadInt32(); // skillId
                    reader.ReadBytes(64); // skill name bytes
                }

                // 2. Read the very first combat event (64 bytes fixed structure)
                while (dataStream.CanRead)
                {
                    try
                    {
                        reader.ReadBytes(8); // Bytes 0-7: time

                        // Bytes 8-15: src_agent
                        ulong srcAgent = reader.ReadUInt64();

                        reader.ReadBytes(8); // Bytes 16-23: dst_agent

                        // Bytes 24-31: value & buff_dmg (Unix timestamps when is_statechange == 9)
                        uint serverUnixTime = reader.ReadUInt32(); // Bytes 24-27: value
                        uint localUnixTime = reader.ReadUInt32();  // Bytes 28-31: buff_dmg

                        reader.ReadBytes(24); // Bytes 32-55: skip remaining fields to reach byte 56

                        // Byte 56: is_statechange
                        byte isStateChange = reader.ReadByte();

                        reader.ReadBytes(7); // Bytes 57-63: read the last 7 to round out the 64

                        // Look for the combat start date (CBTS_SQCOMBATSTART)
                        if (isStateChange == 9)
                        {
                            // Store on your metadata object (e.g., as DateTimeOffset or DateTime)
                            metadata.EncounterDateLocal = DateTimeOffset.FromUnixTimeSeconds(localUnixTime).LocalDateTime;
                        }

                        // Look for the point of view
                        if (isStateChange == 13) // PointOfView Event found [MON09D]
                        {
                            var recorder = metadata.Attendees.Find(a => a.AgentAddress == srcAgent);
                            if (recorder != null)
                            {
                                metadata.FileOwnerAccount = recorder.AccountName;
                                metadata.FileOwnerCharacter = recorder.CharacterName;
                            }
                            break; // 🎯 Escape loop immediately after finding the recorder!
                        }

                        // Safety Fallthrough: If we accidentally read into standard combat entries 
                        // without seeing a PoV (very rare/corrupt logs), stop checking after state changes pass
                        if (isStateChange == 0 && metadata.Attendees.Count > 0 && !string.IsNullOrEmpty(metadata.FileOwnerAccount))
                        {
                            break;
                        }
                    }
                    catch (EndOfStreamException)
                    {
                        break; // Stream ended naturally or safely interrupted
                    }
                }
            }

            finally
            {
                // Clean up zip objects immediately upon early exit if they were instantiated
                unzippedStream?.Dispose();
                archive?.Dispose();
            }

            return metadata;
        }
    }
}