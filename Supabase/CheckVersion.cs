using GW2_WvW_Attendance_Uploader.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GW2_WvW_Attendance_Uploader.Supabase
{
    internal class VersionCheckResponse
    {
        [JsonPropertyName("allowed")]
        public bool Allowed { get; set; }

        [JsonPropertyName("forceUpdate")]
        public bool ForceUpdate { get; set; }

        [JsonPropertyName("updateAvailable")]
        public bool UpdateAvailable { get; set; }

        [JsonPropertyName("latestVersion")]
        public string? LatestVersion { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }
    internal class VersionCheck
    {
        private static readonly HttpClient _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        internal static async Task<VersionCheckResponse?> CheckVersion(string appVersion, string platform)
        {
            try
            {
                // Setup the request
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{SupabaseConstants.SupabaseUrl}/functions/v1/check-version");

                // Required Supabase Edge Function headers
                request.Headers.Add("apikey", SupabaseConstants.SupabaseAnonKey);
                request.Headers.Add("x-app-version", appVersion);
                request.Headers.Add("x-platform", platform);

                // Send the call to Supabase
                using HttpResponseMessage response = await _httpClient.SendAsync(request);
                string responseBody = await response.Content.ReadAsStringAsync();

                // Pull out the result
                var result = JsonSerializer.Deserialize<VersionCheckResponse>(responseBody);

                if (!response.IsSuccessStatusCode || result == null)
                {
                    throw new ApplicationVersionCheckException($"[VERSION] [ERROR] Exception in Supabase version check: {response.StatusCode.ToString()}");
                }
                else
                {
                    _ = Logger.Log("[VERSION] App version retrieved...");
                }

                return result;
            }
            catch (Exception ex)
            {
                _ = Logger.Log($"[VERSION] [ERROR] Exception in Supabase version check: {ex.Message}");
                throw;
            }
        }
    }
}
