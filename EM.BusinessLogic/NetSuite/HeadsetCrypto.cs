using System;
using System.Security.Cryptography;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.NetSuite
{
    public class HeadsetCrypto
    {
        [Transaction]
        public string HeadsetEncrypt(string plainText, string InKey, string InIV, PaddingMode PaddingMode, CipherMode CipherMode)
        {
            byte[] Key = null;
            byte[] IV = null;

            Key = KeyStringToHexByteArray(InKey);
            IV = KeyStringToHexByteArray(InIV);

            if (InKey == null || InKey.Length <= 0)
            {
                throw new ArgumentNullException("Key");
            }
            if (InIV == null || InIV.Length <= 0)
            {
                throw new ArgumentNullException("IV");
            }


            byte[] encrypted = null;
            // Create an AesCryptoServiceProvider object
            // with the specified key and IV.
            using (System.Security.Cryptography.AesCryptoServiceProvider aesAlg = new System.Security.Cryptography.AesCryptoServiceProvider())
            {

                aesAlg.Key = Key;
                aesAlg.IV = IV;
                aesAlg.Padding = PaddingMode;
                aesAlg.Mode = CipherMode;


                // Create a decrytor to perform the stream transform.
                System.Security.Cryptography.ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                System.IO.MemoryStream msEncrypt = new System.IO.MemoryStream();
                using (System.Security.Cryptography.CryptoStream csEncrypt = new System.Security.Cryptography.CryptoStream(msEncrypt, encryptor, System.Security.Cryptography.CryptoStreamMode.Write))
                {
                    using (System.IO.StreamWriter swEncrypt = new System.IO.StreamWriter(csEncrypt))
                    {
                        //Write all data to the stream.
                        swEncrypt.Write(plainText);
                    }
                    encrypted = msEncrypt.ToArray();

                }

            }

            // Return the encrypted bytes from the memory stream.
            return BitConverter.ToString(encrypted).Replace("-", string.Empty);

        }

        [Transaction]
        public byte[] KeyStringToHexByteArray(string Key)
        {
            return StringToByteArray(StringToHexString(Key));
        }

        [Transaction]
        public byte[] StringToByteArray(string hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = null;
            bytes = new byte[(NumberChars / 2)];
            for (int i = 0; i <= NumberChars - 1; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }
            return bytes;
        }

        [Transaction]
        public string StringToHexString(string str)
        {
            string functionReturnValue = null;
            functionReturnValue = string.Empty;
            int NumberChars = str.Length;
            for (int i = 0; i <= NumberChars - 1; i++)
            {
                functionReturnValue += Asc(str.Substring(i, 1).ToCharArray()[0]).ToString("X");
            }
            return functionReturnValue;
        }

        [Transaction]
        public static int Asc(char c)
        {
            int converted = c;
            if (converted >= 0x80)
            {
                byte[] buffer = new byte[2];
                // if the resulting conversion is 1 byte in length, just use the value
                if (System.Text.Encoding.ASCII.GetBytes(new char[] { c }, 0, 1, buffer, 0) == 1)
                {
                    converted = buffer[0];
                }
                else
                {
                    // byte swap bytes 1 and 2;
                    converted = buffer[0] << 16 | buffer[1];
                }
            }
            return converted;
        }

    }
}
