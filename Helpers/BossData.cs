using System;
using System.Collections.Generic;
using System.Text;

namespace GW2_WvW_Attendance_Uploader.Helpers
{
    public static class BossData
    {
        public static (string Category, string Subcategory, string EncounterName) GetEncounterDetails(ushort bossId)
        {
            return bossId switch
            {
                // === WORLD VS WORLD (WvW) ===
                1 => ("WvW", "Public/GvG", "World vs World"),

                // === RAIDS ===
                // Wing 1: Vale Guardian, Gorseval, Sabetha
                0x3C4E => ("Raid", "Wing 1 (Forsaken Thicket)", "Vale Guardian"),
                0x3C45 => ("Raid", "Wing 1 (Forsaken Thicket)", "Gorseval the Multifarious"),
                0x3C46 => ("Raid", "Wing 1 (Forsaken Thicket)", "Sabetha the Saboteur"),
                // Wing 2: Slothasor, Matthias
                0x3EFB => ("Raid", "Wing 2 (Salvation Pass)", "Slothasor"),
                0x3EFD => ("Raid", "Wing 2 (Salvation Pass)", "Matthias Gabrel"),
                // Wing 4: Cairn, Mursaat Overseer, Samarog, Deimos
                17194 => ("Raid", "Wing 4 (Bastion of the Penitent)", "Cairn the Indomitable"),
                17172 => ("Raid", "Wing 4 (Bastion of the Penitent)", "Mursaat Overseer"),
                17188 => ("Raid", "Wing 4 (Bastion of the Penitent)", "Samarog"),
                17154 => ("Raid", "Wing 4 (Bastion of the Penitent)", "Deimos"),
                // Wing 7: Cardinal Sabir, Cardinal Adina, Qadim the Peerless
                22006 => ("Raid", "Wing 7 (The Key of Ahdashim)", "Cardinal Adina"),
                21964 => ("Raid", "Wing 7 (The Key of Ahdashim)", "Cardinal Sabir"),
                22000 => ("Raid", "Wing 7 (The Key of Ahdashim)", "Qadim the Peerless"),

                // === STRIKE MISSIONS ===
                // Icebrood Saga
                22154 => ("Strike Mission", "Icebrood Saga", "Shiverpeaks Pass"),
                22436 => ("Strike Mission", "Icebrood Saga", "Whisper of Jormag"),
                22343 => ("Strike Mission", "Icebrood Saga", "Boneskinner"),
                // End of Dragons
                24033 => ("Strike Mission", "End of Dragons", "Aetherblade Hideout (Mai Trin)"),
                23957 => ("Strike Mission", "End of Dragons", "Xunlai Junkyard (Ankka)"),
                24485 => ("Strike Mission", "End of Dragons", "Harvest Temple (The Void)"),
                // Secrets of the Obscure
                25642 => ("Strike Mission", "Secrets of the Obscure", "Cosmic Observatory (Dagda)"),
                25953 => ("Strike Mission", "Secrets of the Obscure", "Temple of Febe (Cerus)"),

                // === FRACTALS OF THE MISTS ===
                23254 => ("Fractal", "Nightmare", "MAMA"),
                23257 => ("Fractal", "Nightmare", "Siax the Unclean"),
                23270 => ("Fractal", "Nightmare", "Ensolyss of the Torment"),
                24258 => ("Fractal", "Shattered Observatory", "Skorvald the Shatterer"),
                24249 => ("Fractal", "Shattered Observatory", "Artsariiv"),
                24266 => ("Fractal", "Shattered Observatory", "Arkk"),
                25371 => ("Fractal", "Sunqua Peak", "Sorrowful Spellcaster (Ai)"),
                26231 => ("Fractal", "Silent Surf", "Kanaxai"),

                // === GOLEMS (Testing Area) ===
                16199 => ("Special", "Testing Area", "Standard Kitty Golem"),
                19645 => ("Special", "Testing Area", "Large Kitty Golem"),

                // Fallback for everything else
                _ => ("Unknown", "General", $"Encounter ID {bossId}")
            };
        }
    }
}
