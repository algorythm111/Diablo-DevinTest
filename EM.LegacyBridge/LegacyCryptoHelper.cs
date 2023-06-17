using NewRelic.Api.Agent;
using System;
using System.Security.Cryptography;
using System.Text;

namespace EM.LegacyBridge
{
    /// <summary>
    /// TripleDES encryption helper forklifted from the old base classes.
    /// </summary>
    public static class LegacyCryptoHelper
    {
        private const string EncryptKey = "9SkaiaFaalsisKAd";

        private static readonly byte[] SymmetricAlgorithmKey;

        static LegacyCryptoHelper()
        {
            byte[] buff = Encoding.ASCII.GetBytes(EncryptKey);
            using (var md5 = MD5.Create())
            {
                SymmetricAlgorithmKey = md5.ComputeHash(buff);
            }
        }

        [Transaction]
        public static string Encrypt(string input)
        {
            string result = string.Empty;
            try
            {
                using (SymmetricAlgorithm aes = Aes.Create())
                {
                    aes.Key = SymmetricAlgorithmKey;
                    aes.Mode = CipherMode.ECB;
                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    {
                        byte[] buff = Encoding.ASCII.GetBytes(input);
                        result = Convert.ToBase64String(encryptor.TransformFinalBlock(buff, 0, buff.Length));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }

        [Transaction]
        public static string Decrypt(string input)
        {
            string result = string.Empty;
            try
            {
                using (SymmetricAlgorithm aes = Aes.Create())
                {
                    aes.Key = SymmetricAlgorithmKey;
                    aes.Mode = CipherMode.ECB;
                    using (ICryptoTransform decryptor = aes.CreateDecryptor())
                    {
                        byte[] buff = Convert.FromBase64String(input);
                        result = Encoding.ASCII.GetString(decryptor.TransformFinalBlock(buff, 0, buff.Length));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
    }
}
