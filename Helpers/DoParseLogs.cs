using GW2_WvW_Attendance_Uploader;
using GW2_WvW_Attendance_Uploader.Helpers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Security.Permissions;
using System.Text;

namespace GW2_WvW_Attendance_Uploader.Helpers
{
    internal class ParseLogsResponse
    {
        public enum StatusCode
        {
            Success,
            PartialSuccess,
            Failed,
            Failed_ArcDPSPath,
            Failed_CombatLogRetrieval,
            Failed_NoLogs,
            Failed_BadToken,
            NoStatus
        }

        public StatusCode Status { get; set; } = StatusCode.NoStatus;
        public int TotalLogFilesParsed { get; set; } = 0;
        public int TotalLogFilesFailedParsing { get; set; } = 0;
        public int TotalAttendeesDetected { get; set; } = 0;
        public int TotalNonWvWLogs { get; set; } = 0;
        public int TotalUniqueAttendeesFoundInLogs { get; set; } = 0; // This is what we send to Supabase
        public int TotalUniqueAttendeesStoredInDatabase { get; set; } = 0; // Others may have already uploaded these attendees so this is what Supabase stored


        public List<Supabase.UploadAttendanceResponse> UploadAttendanceResponseList { get; set; } = new List<Supabase.UploadAttendanceResponse>();
        public string ErrorMessage { get; set; } = "";
    }

    internal class DoParseLogs
    {
        public async Task<ParseLogsResponse> ParseAndUploadSequentialAsync(CancellationToken ct = default)
        {
            ParseLogsResponse response = new ParseLogsResponse();

            if (!Directory.Exists(Configuration.ArcDPSCombatLogFilePath))
            {
                _ = Logger.Log($"[ERROR] Could not locate directory {Configuration.ArcDPSCombatLogFilePath}");
                response.Status = ParseLogsResponse.StatusCode.Failed_ArcDPSPath;
                response.ErrorMessage = $"[ERROR] Could not locate directory {Configuration.ArcDPSCombatLogFilePath}";
                return response;
            }

            // always re-grab combat logs fresh inside here
            var (success, processedLogs, combatLogsToParse, message) = CombatLogFilesHelper.RetrieveCombatLogInformation();
            if (!success)
            {
                _ = Logger.Log($"[ERROR] Could not retrieve log files {message}");
                response.Status = ParseLogsResponse.StatusCode.Failed_CombatLogRetrieval;
                response.ErrorMessage = $"[ERROR] Could not retrieve log files {message}";
                return response;
            }

            if (combatLogsToParse == null || combatLogsToParse?.Count == 0)
            {
                _ = Logger.Log("[INFO] No combat logs to parse");
                response.Status = ParseLogsResponse.StatusCode.Failed_NoLogs;
                response.ErrorMessage = "[INFO] No combat logs to parse";
                return response;
            }



            // Check if our token is ok or not
            UploadToken.TokenStatus tokenStatus = UploadToken.GetStatus();
            if (tokenStatus == UploadToken.TokenStatus.Invalid)
            {
                response.Status = ParseLogsResponse.StatusCode.Failed_BadToken;
                response.ErrorMessage = "[ERROR] Invalid token. Please re-enter and try again.";
                return response;
            }
            if (tokenStatus == UploadToken.TokenStatus.Expired || tokenStatus == UploadToken.TokenStatus.Unknown)
            {
                // Attempt to validate it
                tokenStatus = await UploadToken.Validate();

                // if it is still not valid, return
                if (tokenStatus != UploadToken.TokenStatus.Valid)
                {
                    response.Status = ParseLogsResponse.StatusCode.Failed_BadToken;
                    response.ErrorMessage = $"[ERROR] Token validation failed: {tokenStatus}...";
                    return response;
                }
            }

            DateTime start = DateTime.Now;
            _ = Logger.Log($"[PARSER] ** Begin Parsing {start.ToString("yyyy-MM-dd hh:mm:ss")}");

            // Standard collections are completely safe and faster than ConcurrentDictionary here
            var uniqueAttendees = new Dictionary<(string AccountName, DateOnly Date, int BossId), AgentInfo>();
            var currentBatchLogs = new List<(string FilePath, FightMetadata Data)>();

            foreach (string filePath in combatLogsToParse)
            {
                ct.ThrowIfCancellationRequested();

                FightMetadata? fightData = Parser.EvtcParser.ParseMetadata(filePath);
                if (fightData == null)
                {
                    response.TotalLogFilesFailedParsing++;
                    _ = Logger.Log($"[PARSER ERROR]    {filePath} failed to parse");
                    continue;
                }

                /////////////////////////////////////////////////////////////
                /// We only want WvW logs!!
                /////////////////////////////////////////////////////////////

                if (fightData.BossId != 1)
                {
                    // still add to the batch logs so we mark it parsed but don't deal with the attendees
                    response.TotalLogFilesParsed++;
                    response.TotalNonWvWLogs++;
                    currentBatchLogs.Add((filePath, fightData));
                    _ = Logger.Log($"[PARSER]    Non-WvW file detected {filePath}. Skipping attendance data...");
                    continue;
                }

                // Resume processing since this is a WvW file
                response.TotalLogFilesParsed++;
                int attendeeCount = fightData.Attendees?.Count ?? 0;
                response.TotalAttendeesDetected += attendeeCount;
                currentBatchLogs.Add((filePath, fightData));

                int uniqueAttendeeCount = 0;


                // Get the date from the fight
                var combatDate = DateOnly.FromDateTime(fightData.EncounterDateLocal);
                if (fightData.Attendees != null)
                {
                    // Populate the attendees into the unique attendee list (it auto filters duplicates out
                    foreach (AgentInfo aPlayer in fightData.Attendees)
                    {
                        aPlayer.EncounterDate = fightData.EncounterDateLocal;
                        if (uniqueAttendees.TryAdd((aPlayer.AccountName, combatDate, fightData.BossId), aPlayer))
                        { uniqueAttendeeCount++; }
                    }
                }

                response.TotalUniqueAttendeesFoundInLogs += uniqueAttendeeCount;

                _ = Logger.Log($"[PARSER]    {filePath} parsed. {attendeeCount} attendees in encounter. {uniqueAttendeeCount} unique to this date: {combatDate}");

                // Once unique attendees hit 300+, ship to Supabase, mark batch logs parsed, and reset
                if (uniqueAttendees.Count >= 300)
                {
                    Supabase.UploadAttendanceResponse uploadResponse = await FlushBatchAsync(uniqueAttendees, currentBatchLogs);

                    // set the supabase response into the response object
                    response.UploadAttendanceResponseList.Add(uploadResponse);
                    response.Status = GetMyStatus(uploadResponse.Success, response.Status);
                }
            }

            // Flush any remaining attendees (< 300) at the end
            if (uniqueAttendees.Count > 0)
            {
                Supabase.UploadAttendanceResponse? uploadResponse = await FlushBatchAsync(uniqueAttendees, currentBatchLogs);
                // set the supabase response into the response object
                response.UploadAttendanceResponseList.Add(uploadResponse);
                response.Status = GetMyStatus(uploadResponse.Success, response.Status);
            }

            DateTime end = DateTime.Now;
            TimeSpan duration = end - start;
            StringBuilder logLine = new StringBuilder();
            _ = Logger.Log($"[PARSER] ** End Parsing {end.ToString("yyyy-MM-dd hh:mm:ss")}");
            _ = Logger.Log($"            Parsed {response.TotalLogFilesParsed} logs in {duration.TotalSeconds:F2} seconds...");
            _ = Logger.Log($"            Total attendees across all files: {response.TotalAttendeesDetected}...");
            _ = Logger.Log($"            Total unique attendees across all files: {response.TotalUniqueAttendeesFoundInLogs}...");
            _ = Logger.Log($"            Total attendees filtered due to duplicate attendance on same combat date: {response.TotalAttendeesDetected - response.TotalUniqueAttendeesFoundInLogs}");
            _ = Logger.Log($"            Total attendees stored in database: {response.TotalUniqueAttendeesStoredInDatabase}");
            _ = Logger.Log($"            Total attendees filtered in database due to duplicate attendance on same combat date: {response.TotalUniqueAttendeesFoundInLogs - response.TotalUniqueAttendeesStoredInDatabase}");
            _ = Logger.Log($"            Total calls to database: {response.UploadAttendanceResponseList.Count}");


            return response;
        }

        private async Task<Supabase.UploadAttendanceResponse> FlushBatchAsync(
            Dictionary<(string AccountName, DateOnly Date, int BossId), AgentInfo> uniqueAttendees,
            List<(string FilePath, FightMetadata Data)> batchLogs)
        {
            Supabase.UploadAttendanceResponse? uploadResponse = null;

            try
            {
                // 1. Ship uniqueAttendees.Values (safely <= 500) to Supabase
                uploadResponse = await UploadToSupabaseAsync(uniqueAttendees.Values.ToList());

                // if null, throw into the catch
                if (uploadResponse is null) { throw new Exception("Null response from database upload request"); }

                // We are not null, so proceed
                _ = Logger.Log($"[PARSER] Uploaded {uniqueAttendees.Count} attendance records to Supabase: {uploadResponse?.Success ?? false}...");

                // only if the response is true do we to into the block
                if (uploadResponse is { Success: true })
                {
                    // 2. Mark only this uploaded batch's files as .parsed (only if the upload succeeded)
                    bool logged = CombatLogFilesHelper.WriteProcessedLogMarkers(batchLogs);
                    _ = Logger.Log($"[PARSER] Successfully marked {batchLogs.Count} combat files as parsed: {logged}...");
                }
            }
            catch (Exception ex)
            {
                if (uploadResponse == null) { uploadResponse = new Supabase.UploadAttendanceResponse(); }
                uploadResponse.Success = false;
                uploadResponse.Error = $"[UPLOADER] ERROR uploading to Supabase: {ex.Message}";
                _ = Logger.Log($"[UPLOADER] ERROR uploading to Supabase: {ex.Message}");

            }
            finally
            {
                // 3. Reset for the next batch. Regardless of failures, we want to keep moving past.
                //    We will retry these in a later run
                uniqueAttendees.Clear();
                batchLogs.Clear();
            }

            return uploadResponse;
        }

        private async Task<Supabase.UploadAttendanceResponse> UploadToSupabaseAsync(List<AgentInfo> fightData)
        {
            try
            {
                // Attempt to upload the fight data
                var uploadResponse = await Supabase.SupabaseUploader.UploadAttendanceData(fightData);

                // Throw into the catch so we always have a response object (despite the warning at the bottom)
                if (uploadResponse == null) { throw new Exception("Null response from upload call"); }

                // Not null so we can log data pertaining to the response
                _ = Logger.Log($"[UPLOADER] Upload successful:    {uploadResponse?.Success ?? false}... ");
                _ = Logger.Log($"[UPLOADER] Received by Supabase: {uploadResponse?.Received ?? -1}... ");
                _ = Logger.Log($"[UPLOADER] Unique valid:         {uploadResponse?.UniqueValid ?? -1}");
                _ = Logger.Log($"[UPLOADER] Inserted:             {uploadResponse?.Inserted ?? -1}");
                if (uploadResponse is not { Success: true })
                {
                    _ = Logger.Log($"[UPLOADER] Error:                {uploadResponse?.Error ?? "-"}");
                }

                return uploadResponse; // I already checked for null and threw into the catch so we should be fine here
            }
            catch (Exception ex)
            {
                Supabase.UploadAttendanceResponse exceptionResponse = new Supabase.UploadAttendanceResponse();
                exceptionResponse.Success = false;
                exceptionResponse.Error = $"[UPLOADER] ERROR uploading to Supabase: {ex.Message}";
                _ = Logger.Log($"[UPLOADER] ERROR uploading to Supabase: {ex.Message}");
                return exceptionResponse;
            }
        }


        private ParseLogsResponse.StatusCode GetMyStatus(bool uploadSuccess, ParseLogsResponse.StatusCode currentStatus)
        {
            ParseLogsResponse.StatusCode myStatusCode = ParseLogsResponse.StatusCode.NoStatus;

            // if the response status is NoStatus, this is our first attempt so, if succeeded, it is Success, if failed, failed
            if (uploadSuccess)
            {
                switch (currentStatus)
                {
                    case ParseLogsResponse.StatusCode.Success:
                    case ParseLogsResponse.StatusCode.PartialSuccess:
                        // do nothing, just leave it as the current status
                        myStatusCode = currentStatus;
                        break;
                    case ParseLogsResponse.StatusCode.NoStatus:
                        // set the value to success as this is the first one and it is success
                        myStatusCode = ParseLogsResponse.StatusCode.Success;
                        break;
                    case ParseLogsResponse.StatusCode.Failed:
                        // It previously failed and now succeeded so it is partial
                        myStatusCode = ParseLogsResponse.StatusCode.PartialSuccess;
                        break;
                }
            }
            else
            {
                switch (currentStatus)
                {
                    case ParseLogsResponse.StatusCode.Failed:
                    case ParseLogsResponse.StatusCode.PartialSuccess:
                        // do nothing, just leave it as either failed or partial success
                        myStatusCode = currentStatus;
                        break;
                    case ParseLogsResponse.StatusCode.NoStatus:
                        // set the value to failed as this is the first one and it is failed
                        myStatusCode = ParseLogsResponse.StatusCode.Failed;
                        break;
                    case ParseLogsResponse.StatusCode.Success:
                        // It previously succeeded and now failed so it is partial
                        myStatusCode = ParseLogsResponse.StatusCode.PartialSuccess;
                        break;
                }
            }

            return myStatusCode;
        }
    }
}
