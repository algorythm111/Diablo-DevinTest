using System;
using EM.Utilities.Extensions;
using Microsoft.AspNet.Identity;
using NewRelic.Api.Agent;

namespace EM.Identity
{
    /// <summary>
    /// Does not actually hash/unhash passwords, but instead exists as a pass through mechanism to Oracle
    /// that plays nice with the custom UserManager.
    /// </summary>
    public class OraclePasswordHasher : IPasswordHasher
    {

        [Transaction]
        public string HashPassword(string password)
        {
            // Oracle is responsible for this. This class is just an Oracle pass through.
            throw new NotImplementedException();
        }

        [Transaction]
        public PasswordVerificationResult VerifyHashedPassword(string hashedPassword, string providedPassword)
        {
            // we need to decode the hashedPassword as it was base64 encoded from the already hashed password coming out of Oracle
            string actualHashedPassword = hashedPassword;
            string newHash = providedPassword.Base64Encode();

            if (newHash == actualHashedPassword)
            {
                return PasswordVerificationResult.Success;
            }
            else
            {
                return PasswordVerificationResult.Failed;
            }
        }
    }
}