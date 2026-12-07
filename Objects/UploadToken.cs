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
            var validationResult = await TokenValidation.ValidateToken(tokenToValidate);

            if (validationResult is { Valid: true })
            {
                // set the expiration time to 12 hours into the future
                TokenValidationExpiration = DateTime.Now.AddHours(+12);
                _tokenStatus = TokenStatus.Valid;
                Token = tokenToValidate;
            }
            else // validation failed
            {
                _tokenStatus = (validationResult?.Error?.Contains("Invalid or inactive", StringComparison.OrdinalIgnoreCase) == true) ? TokenStatus.Invalid : TokenStatus.Unknown;
            }

            return _tokenStatus;
        }
    }
}
