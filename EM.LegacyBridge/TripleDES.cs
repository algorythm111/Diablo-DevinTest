using NewRelic.Api.Agent;
using System;
using System.Security.Cryptography;
using System.Text;

namespace EM.LegacyBridge
{
    /// <summary>
    /// TripleDES encryption helper forklifted from the old base classes.
    /// </summary>
    public class TripleDES
    {
        
        private static string EncryptKey = "9SkaiaFaalsisKAd";

        [Transaction]
        public static string Encrypt(string Input)
        {
            string result = string.Empty;
            try
            {
                MD5CryptoServiceProvider cryptMD5Hash = new MD5CryptoServiceProvider();
                TripleDESCryptoServiceProvider cryptDES3 = new TripleDESCryptoServiceProvider();
                cryptDES3.Key = cryptMD5Hash.ComputeHash(Encoding.ASCII.GetBytes(EncryptKey));
                cryptDES3.Mode = CipherMode.ECB;
                ICryptoTransform desdencrypt = cryptDES3.CreateEncryptor();
                byte[] buff = Encoding.ASCII.GetBytes(Input);
                result = Convert.ToBase64String(desdencrypt.TransformFinalBlock(buff, 0, buff.Length));
                cryptMD5Hash.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }

        [Transaction]
        public static string Decrypt(string Input)
        {
            string result = string.Empty;
            try
            {
                MD5CryptoServiceProvider cryptMD5Hash = new MD5CryptoServiceProvider();
                TripleDESCryptoServiceProvider cryptDES3 = new TripleDESCryptoServiceProvider();
                cryptDES3.Key = cryptMD5Hash.ComputeHash(Encoding.ASCII.GetBytes(EncryptKey));
                cryptDES3.Mode = CipherMode.ECB;
                ICryptoTransform desdencrypt = cryptDES3.CreateDecryptor();
                byte[] buff = Convert.FromBase64String(Input);
                result = Encoding.ASCII.GetString(desdencrypt.TransformFinalBlock(buff, 0, buff.Length));
                cryptMD5Hash.Dispose();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }

    }
}
