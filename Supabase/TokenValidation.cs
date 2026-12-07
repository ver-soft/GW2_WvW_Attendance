using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GW2_WvW_Attendance_Uploader.Supabase
{
    internal class ValidateTokenResponse
    {
        [JsonPropertyName("valid")]
        public bool Valid { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }

    internal record ValidateTokenRequest(
        [property: JsonPropertyName("token")] string Token
    );

    internal class TokenValidation
    {
        private static readonly HttpClient _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        internal static async Task<ValidateTokenResponse?> ValidateToken(string uploadToken)
        {
            try
            {
                var payload = new ValidateTokenRequest(Token: uploadToken);

                // Setup the request
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{SupabaseConstants.SupabaseUrl}/functions/v1/validate-token");

                // Required Supabase Edge Function headers
                request.Headers.Add("apikey", SupabaseConstants.SupabaseAnonKey);
                //request.Headers.Add("x-upload-token", Configuration.UploadToken);
                request.Content = JsonContent.Create(payload);

                // Send the call to Supabase
                using HttpResponseMessage response = await _httpClient.SendAsync(request);
                string responseBody = await response.Content.ReadAsStringAsync();

                // Pull out the result
                var result = JsonSerializer.Deserialize<ValidateTokenResponse>(responseBody);

                if (!response.IsSuccessStatusCode)
                {
                    string errorDetail = result?.Error ?? responseBody;
                    _ = Logger.Log($"[VALIDATION] [ERROR] Supabase request failed ({(int)response.StatusCode}): {errorDetail}");
                }
                else
                {
                    _ = Logger.Log("[VALIDATION] Token validated successfully...");
                }

                return result;
            }
            catch (Exception ex)
            {
                _ = Logger.Log($"[VALIDATION] [ERROR] Exception in Supabase token validation: {ex.Message}");
                return null;
            }
        }
    }
}
