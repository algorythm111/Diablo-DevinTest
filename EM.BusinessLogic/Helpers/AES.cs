using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Helpers
{
    public static class AES
    {
        public static string Decrypt(string InCipherText, string InKey, string InIV)
        {
            return Decrypt(InCipherText, InKey, InIV, PaddingMode.Zeros, CipherMode.CBC);
        }

        [Transaction]
        public static string Decrypt(string InCipherText, string InKey, string InIV, PaddingMode PaddingMode, CipherMode CipherMode)
        {
            // Check arguments.
            var cipherText = Convert.FromBase64String(InCipherText);
            var key = Encoding.Default.GetBytes(InKey);
            var iv = Encoding.Default.GetBytes(InIV);

            if (cipherText.Length <= 0)
            {
                return "";
            }
            if (InKey == null || InKey.Length <= 0)
            {
                throw new ArgumentNullException("InKey");
            }
            if (InIV == null || InIV.Length <= 0)
            {
                throw new ArgumentNullException("InIV");
            }



            // Declare the string used to hold the decrypted text.
            string plaintext;

            // Create an AesCryptoServiceProvider object
            // with the specified key and IV.
            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;
                aesAlg.Padding = PaddingMode;
                aesAlg.Mode = CipherMode;

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {


                    // Used to get string from byte array
                    //Dim pos As Integer = msDecrypt.Position
                    //msDecrypt.Position = 0
                    //Dim reader As New System.IO.StreamReader(msDecrypt)
                    //Dim str As String = reader.ReadToEnd()
                    //msDecrypt.Position = pos

                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {

                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
            return plaintext;

        }

        [Transaction]
        public static string Encrypt(string plainText, string InKey, string InIV)
        {
            return Encrypt(plainText, InKey, InIV, PaddingMode.Zeros, CipherMode.CBC);
        }

        [Transaction]
        public static string Encrypt(string plainText, string InKey, string InIV, PaddingMode PaddingMode, CipherMode CipherMode)
        {
            // Check arguments.

            var key = Encoding.Default.GetBytes(InKey);
            var iv = Encoding.Default.GetBytes(InIV);

            if (InKey == null || InKey.Length <= 0)
            {
                throw new ArgumentNullException("InKey");
            }
            if (InIV == null || InIV.Length <= 0)
            {
                throw new ArgumentNullException("InIV");
            }

            byte[] encrypted;
            // Create an AesCryptoServiceProvider object
            // with the specified key and IV.
            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {

                aesAlg.Key = key;
                aesAlg.IV = iv;
                aesAlg.Padding = PaddingMode;
                aesAlg.Mode = CipherMode;


                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                            swEncrypt.Flush();
                            csEncrypt.FlushFinalBlock();
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            // Return the encrypted bytes from the memory stream.
            return Convert.ToBase64String(encrypted);
        }
    }
}
