using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace EM.LogiServices.Common
{
    /// <summary>
    /// AES Operation
    /// </summary>
    public class SymmetricKeyEncryptDecrypt
    {
        public static string EncryptString(string key, string plainText)
        {
            byte[] encrypted;
            byte[] iv;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.GenerateIV();
                iv = aes.IV;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
                    {
                        streamWriter.Write(plainText);
                    }
                    encrypted = memoryStream.ToArray();
                }
            }

            byte[] combinedIvCt = new byte[iv.Length + encrypted.Length];
            Buffer.BlockCopy(iv, 0, combinedIvCt, 0, iv.Length);
            Buffer.BlockCopy(encrypted, 0, combinedIvCt, iv.Length, encrypted.Length);

            return Convert.ToBase64String(combinedIvCt);
        }

        public static string DecryptString(string key, string cipherText)
        {
            byte[] fullCipher = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);

                byte[] iv = new byte[aes.BlockSize / 8];
                byte[] cipher = new byte[fullCipher.Length - iv.Length];

                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
                Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);

                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(cipher))
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                using (StreamReader streamReader = new StreamReader(cryptoStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }
    }
}
