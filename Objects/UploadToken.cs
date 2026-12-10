using GW2_WvW_Attendance_Uploader.Exceptions;
using GW2_WvW_Attendance_Uploader.Supabase;
using System;
using System.Collections.Generic;
using System.Text;

namespace GW2_WvW_Attendance_Uploader
{
    internal static class UploadToken
    {
        internal enum TokenStatus
        {
            Valid,
            Invalid,
            Expired,
            Unknown
        }

        private static TokenStatus _tokenStatus = TokenStatus.Unknown;

        internal static string Token { get; set; } = "";
        internal static DateTime TokenValidationExpiration { get; set; } = DateTime.MinValue;
        
        /// <summary>
        /// If the last validation attempt was prior to NOW then set it to expired
        /// Otherwise, leave the status as-is: Invalid or Unkown or even Valid
        /// </summary>
        /// <returns>Current status of the validity of the token</returns>
        internal static TokenStatus GetStatus()
        {
            // If the token is expired
            switch(_tokenStatus)
            {
                case TokenStatus.Valid:
                    // If now is still before the expiration time, we are valid, otherwise mark it expired
                    _tokenStatus = DateTime.Now < TokenValidationExpiration ? TokenStatus.Valid : TokenStatus.Expired;
                    break;
            }

            return _tokenStatus;
        }

        /// <summary>
        /// The attempt to validate will return to the caller 
        /// if the token is valid, invalid or some other error
        /// </summary>
        /// <returns>Current status on the validity of the token</returns>
        internal async static Task<TokenStatus> Validate()
        {
            return await Validate(Token);
        }
        internal async static Task<TokenStatus> Validate(string tokenToValidate)
        {
            try
            {
                bool validationResult = await TokenValidation.ValidateToken(tokenToValidate);

                if (validationResult) // always returns true from above, or an exception if not valid
                {
                    // set the expiration time to 12 hours into the future
                    TokenValidationExpiration = DateTime.Now.AddHours(+12);
                    _tokenStatus = TokenStatus.Valid;
                    Token = tokenToValidate;
                }
            }

            catch (MissingSupabaseUploadTokenException mtex)
            {
                // The call was missing a token in the first place so we don't know the status
                _tokenStatus = TokenStatus.Unknown;
                _ = Logger.Log($"[VALIDATION] ERROR: Unkown token status: {mtex.Message}");
                throw;
            }
            catch (InvalidSupabaseUploadTokenException itex)
            {
                // The call was missing a token in the first place so we don't know the status
                _tokenStatus = TokenStatus.Invalid;
                _ = Logger.Log($"[VALIDATION] ERROR: Invalid token: {itex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                _tokenStatus = TokenStatus.Unknown;
                _ = Logger.Log($"[VALIDATION] ERROR: Unkown token status: {ex.Message}");
                throw;

            }

            return _tokenStatus;
        }
    }
}
