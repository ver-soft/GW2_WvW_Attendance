using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GW2_WvW_Attendance_Uploader.Supabase
{
    /// <summary>
    /// Return structure from the database upload call
    /// </summary>
    internal class UploadAttendanceResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("received")]
        public int Received { get; set; }

        [JsonPropertyName("unique_valid")]
        public int UniqueValid { get; set; }

        [JsonPropertyName("inserted")]
        public int Inserted { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("details")]
        public List<string>? Details { get; set; }

        public System.Net.HttpStatusCode ServerResponse { get; set; }
    }

    /// <summary>
    /// Class for uploading the wvw attendance records to Supabase
    /// </summary>
    internal class SupabaseUploader
    {
        // Reuse a single static HttpClient instance across all uploads to avoid socket exhaustion
        private static readonly HttpClient _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };


        /// <summary>
        /// Actual upload function for sending the data to Supabase
        /// </summary>
        /// <param name="attendeeList"></param>
        /// <param name="parsedLogList"></param>
        /// <param name="uploadToken"></param>
        /// <returns></returns>
        internal static async Task<UploadAttendanceResponse> UploadAttendanceData(List<AgentInfo> attendeeList)
        {
            try
            {
                // Turn the agent info into the JSON required for the upload to Supabase
                var records = attendeeList
                    .Where(a => !string.IsNullOrWhiteSpace(a.AccountName))
                    .Select(a => new Dictionary<string, string>
                    {
                        { "name", a.AccountName.Trim() },
                        { "date", a.EncounterDate.ToString("yyyy-MM-dd") }
                    })
                    .ToList();

                var payload = new Dictionary<string, object>
                {
                    { "records", records }
                };

                // Setup the request
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{SupabaseConstants.SupabaseUrl}/functions/v1/upload-attendance");

                // Required Supabase Edge Function headers
                request.Headers.Add("apikey", SupabaseConstants.SupabaseAnonKey);
                request.Headers.Add("x-upload-token", Configuration.UploadToken);
                request.Headers.Add("x-app-version", Configuration.AppVersion);
                request.Content = JsonContent.Create(payload);

                // Send the call to Supabase
                using HttpResponseMessage response = await _httpClient.SendAsync(request);
                string responseBody = await response.Content.ReadAsStringAsync();

                // Pull out the result
                var result = JsonSerializer.Deserialize<UploadAttendanceResponse>(responseBody);

                // If we can't deserialize, we have a problem
                if (result == null) { throw new Exception("Could not deserialize upload response"); }

                // We are not null so contine
                result?.ServerResponse = response.StatusCode;

                if (!response.IsSuccessStatusCode || result is { Success: false })
                {
                    string errorDetail = result?.Error ?? responseBody;
                    _ = Logger.Log($"[ERROR] Supabase upload failed ({(int)response.StatusCode}): {errorDetail}");
                    throw new Exceptions.SupabaseUploadException($"[ERROR] Supabase upload failed ({(int)response.StatusCode}): {errorDetail}");
                }

                return result; // I already checked for null above and threw an exception to the catch so we should be fine
            }
            catch(Exceptions.SupabaseUploadException)
            { throw; }
            catch (Exception ex)
            {
                // only throw an upload exception
                throw new Exceptions.SupabaseUploadException($"[ERROR] Exception in SupabaseUploader.UploadAttendanceData: {ex.Message}", ex);
            }
        }
    }
}
