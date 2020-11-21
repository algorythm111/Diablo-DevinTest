using System;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.NetSuite
{
    public class NetSuite
    {

        [Transaction]
        //New Case: https://system.na3.netsuite.com/app/crm/support/supportcase.nl
        public static string GenerateNetSuiteCaseURL(string LoginID, string LandingURL = "https://system.na3.netsuite.com/app/crm/support/caselist.nl")
        {
            string PartnerID = "3434883";
            string CompanyID = "3434883";
            string url = "https://system.na3.netsuite.com/pages/partners/singlesignon.jsp?pid=" + PartnerID + "&pacct=" + PartnerID;
            //Try
            if (!string.IsNullOrEmpty(LoginID))
            {
                string authToken = createAuthToken(CompanyID, LoginID);
                url += "&a=" + authToken;
            }
            //Catch ex As Exception

            //End Try
            if (LandingURL != string.Empty)
                url += "&landingurl=" + LandingURL;
            return url;
        }



        //SJC NOTE: The following Main function was left in her from Netsuite.
        //           this is a good example of how we might use a web service to 
        //           perform the SSoMap function so the user doesn't need to first login.
        // Sub Main()

        // Dim port As New NetSuiteService()

        // Dim ssoCreds As New SsoCredentials()

        //Dim nsuseremail As String = "<NS USER MAPPING STRING>"
        //Dim password As String = "<NS PASSWORD>"
        //Dim companyID As String = "<NS ACCOUNT ID>"
        //Dim partnerID = "<PARTNER ID>"


        // System.IO.File.WriteAllText(TxtPath & "AuthToken.txt", url + authToken)

        //ssoCreds.email = nsuseremail
        //ssoCreds.password = password
        //ssoCreds.account = companyID
        //ssoCreds.partnerId = partnerID

        //Dim recordRef As New RecordRef()
        //recordRef.internalId = "3"

        //ssoCreds.role = recordRef

        //ssoCreds.authenticationToken = authToken

        //port.partnerInfo = New PartnerInfo()

        //port.applicationInfo = New ApplicationInfo()

        //Dim sessionResponse As SessionResponse = port.mapSso(ssoCreds)

        //Console.WriteLine("Status: " & sessionResponse.status.isSuccess)
        //Console.WriteLine("userId: " & sessionResponse.userId.name)

        //Console.Read()

        // End Sub


        //Note:  If the Keys change, this key below must be changed.  You can use the GetFileBytes 
        //       and showbytes functions to create this array from a private key (der file).
        [Transaction]
        public static string createAuthToken(string companyID, string mappingString)
        {
            string authToken = "";

            byte[] privateKey =
            {
                48,
                130,
                2,
                93,
                2,
                1,
                0,
                2,
                129,
                129,
                0,
                194,
                213,
                93,
                81,
                55,
                237,
                222,
                137,
                10,
                125,
                62,
                217,
                220,
                4,
                64,
                170,
                0,
                234,
                114,
                148,
                58,
                160,
                219,
                60,
                253,
                32,
                16,
                35,
                132,
                99,
                170,
                85,
                231,
                178,
                20,
                111,
                206,
                20,
                199,
                193,
                102,
                113,
                51,
                74,
                38,
                99,
                245,
                220,
                26,
                74,
                158,
                211,
                201,
                193,
                204,
                168,
                140,
                207,
                32,
                76,
                107,
                146,
                64,
                124,
                97,
                112,
                31,
                18,
                114,
                231,
                246,
                45,
                33,
                105,
                114,
                231,
                9,
                98,
                46,
                251,
                188,
                12,
                69,
                79,
                34,
                78,
                115,
                50,
                66,
                244,
                150,
                18,
                169,
                98,
                141,
                16,
                186,
                147,
                76,
                53,
                15,
                144,
                84,
                169,
                115,
                210,
                202,
                233,
                131,
                61,
                58,
                114,
                43,
                177,
                176,
                189,
                100,
                2,
                66,
                127,
                11,
                160,
                70,
                168,
                230,
                234,
                59,
                33,
                2,
                3,
                1,
                0,
                1,
                2,
                129,
                128,
                78,
                203,
                205,
                238,
                208,
                8,
                210,
                204,
                103,
                194,
                153,
                141,
                176,
                142,
                195,
                188,
                61,
                156,
                147,
                244,
                96,
                245,
                183,
                85,
                38,
                38,
                54,
                128,
                182,
                197,
                60,
                25,
                124,
                24,
                40,
                109,
                195,
                81,
                226,
                43,
                212,
                139,
                137,
                171,
                190,
                117,
                4,
                245,
                28,
                104,
                251,
                109,
                58,
                22,
                183,
                247,
                158,
                227,
                17,
                243,
                246,
                57,
                114,
                252,
                101,
                248,
                132,
                240,
                225,
                152,
                185,
                108,
                174,
                248,
                4,
                73,
                87,
                231,
                209,
                65,
                208,
                51,
                221,
                53,
                49,
                191,
                148,
                118,
                53,
                197,
                164,
                31,
                247,
                30,
                108,
                221,
                51,
                34,
                214,
                203,
                22,
                159,
                126,
                167,
                141,
                244,
                156,
                47,
                202,
                48,
                22,
                29,
                156,
                161,
                89,
                241,
                142,
                78,
                10,
                145,
                65,
                63,
                52,
                244,
                153,
                233,
                49,
                177,
                2,
                65,
                0,
                233,
                8,
                254,
                87,
                55,
                248,
                196,
                241,
                220,
                177,
                247,
                247,
                86,
                153,
                192,
                179,
                232,
                251,
                11,
                67,
                23,
                108,
                47,
                193,
                67,
                142,
                71,
                216,
                92,
                89,
                141,
                54,
                94,
                214,
                187,
                18,
                134,
                195,
                189,
                110,
                224,
                209,
                34,
                187,
                41,
                6,
                225,
                1,
                247,
                111,
                122,
                122,
                51,
                152,
                21,
                12,
                149,
                24,
                109,
                8,
                253,
                146,
                157,
                125,
                2,
                65,
                0,
                214,
                8,
                158,
                167,
                222,
                136,
                229,
                250,
                79,
                147,
                105,
                167,
                88,
                34,
                198,
                124,
                110,
                32,
                252,
                76,
                161,
                51,
                189,
                177,
                22,
                237,
                231,
                44,
                188,
                234,
                132,
                102,
                163,
                162,
                110,
                123,
                15,
                135,
                199,
                207,
                148,
                158,
                44,
                38,
                213,
                156,
                119,
                97,
                250,
                194,
                249,
                106,
                25,
                221,
                172,
                254,
                193,
                92,
                86,
                27,
                32,
                129,
                21,
                117,
                2,
                64,
                77,
                36,
                132,
                5,
                221,
                106,
                133,
                207,
                199,
                14,
                71,
                22,
                226,
                221,
                45,
                20,
                161,
                152,
                145,
                102,
                217,
                87,
                32,
                11,
                235,
                80,
                43,
                106,
                109,
                79,
                219,
                214,
                86,
                216,
                224,
                190,
                198,
                75,
                255,
                230,
                183,
                151,
                163,
                214,
                175,
                67,
                46,
                179,
                86,
                244,
                217,
                103,
                160,
                178,
                196,
                173,
                16,
                162,
                48,
                94,
                28,
                139,
                47,
                133,
                2,
                65,
                0,
                137,
                108,
                105,
                106,
                1,
                113,
                70,
                176,
                108,
                45,
                139,
                53,
                222,
                90,
                29,
                181,
                65,
                4,
                190,
                217,
                248,
                218,
                254,
                221,
                216,
                138,
                17,
                215,
                96,
                200,
                247,
                15,
                235,
                218,
                220,
                50,
                249,
                106,
                197,
                249,
                91,
                68,
                31,
                183,
                35,
                138,
                94,
                0,
                180,
                0,
                66,
                34,
                68,
                207,
                87,
                71,
                15,
                33,
                217,
                75,
                123,
                152,
                70,
                13,
                2,
                65,
                0,
                133,
                154,
                194,
                47,
                16,
                48,
                168,
                68,
                24,
                139,
                130,
                207,
                204,
                110,
                219,
                235,
                83,
                21,
                163,
                144,
                235,
                90,
                181,
                222,
                77,
                245,
                118,
                131,
                191,
                91,
                25,
                253,
                15,
                241,
                111,
                171,
                233,
                243,
                159,
                212,
                36,
                243,
                51,
                180,
                141,
                142,
                144,
                229,
                45,
                235,
                98,
                41,
                0,
                97,
                124,
                87,
                144,
                13,
                54,
                117,
                28,
                157,
                225,
                15
            };

            RSAParameters rsaParam = DecodeRSAPrivateKey(privateKey);

            //Dim rsaParam As RSAParameters = DecodeRSAPrivateKey(getFileBytes("C:\...wherever the file is")) ' This will allow you to read a new "der" file.

            double millis = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
            string millisStr = millis + "";
            if (millisStr.IndexOf(".") > -1)
                millisStr = millisStr.Substring(0, millisStr.Length - (millisStr.Length - millisStr.IndexOf(".")));
            string plainText = companyID + " " + mappingString + " " + millisStr;
            // System.IO.File.WriteAllText(TxtPath & "Unencrypted.txt", plainText)
            byte[] toEncrypt = StringToByteArray(plainText.Trim());

            byte[] encryptedBytes = privateEncrypt(toEncrypt, rsaParam);
            authToken = ByteToString(encryptedBytes);

            return authToken;
        }


        [Trace]
        private static byte[] StringToByteArray(string str)
        {
            return System.Text.Encoding.UTF8.GetBytes(str);
        }

        [Trace]
        private static string ByteToString(byte[] bytes)
        {
            string hex = BitConverter.ToString(bytes);
            hex = hex.Replace("-", "");
            return hex;
        }

        [Trace]
        private static string hexOf(int i)
        {
            string returnString = "";
            if (i < 10)
            {
                returnString = "" + i;
            }
            else
            {
                switch (i)
                {
                    case 10:
                        returnString = "A";
                        break;
                    case 11:
                        returnString = "B";
                        break;
                    case 12:
                        returnString = "C";
                        break;
                    case 13:
                        returnString = "D";
                        break;
                    case 14:
                        returnString = "E";
                        break;
                    case 15:
                        returnString = "F";
                        break;
                }
            }
            return returnString;
        }

        [Trace]
        private static byte[] privateEncrypt(byte[] toEncrypt, RSAParameters rsaParam)
        {

            byte[] bytes = null;
            bytes = rsaParam.Modulus;
            Array.Reverse(bytes);
            Array.Resize(ref bytes, bytes.Length + 1);
            BigInteger modulus = new BigInteger(bytes);

            //ShowBytes("modulus", modulus.ToByteArray())
            int modLength = getSignificantLength(rsaParam.Modulus);
            bytes = rsaParam.D;
            Array.Reverse(bytes);
            Array.Resize(ref bytes, bytes.Length + 1);
            BigInteger D = new BigInteger(bytes);
            //ShowBytes("D", D.ToByteArray())
            bytes = pkcs1PrivPad(toEncrypt, modLength);
            Array.Reverse(bytes);
            BigInteger data = new BigInteger(bytes);
            //ShowBytes("toEncrypt", toEncrypt)
            //ShowBytes("data", data.ToByteArray())
            BigInteger temp = BigInteger.ModPow(data, D, modulus);
            //ShowBytes("temp", temp.ToByteArray())
            bytes = temp.ToByteArray();
            byte[] encrypted = zeroPad(bytes, modLength);
            Array.Reverse(encrypted);
            //ShowBytes("encrypted", encrypted)
            return encrypted;
        }

        [Trace]
        private static BigInteger modPow(BigInteger @base, BigInteger exponent, BigInteger modulus)
        {
            BigInteger result = 1;
            //Console.WriteLine("Exponent: " & exponent.ToString())
            while (exponent > 0)
            {
                if (exponent % 2 == BigInteger.One)
                {
                    result = (result * @base) % modulus;
                }
                exponent = exponent >> 1;
                @base = (@base * @base) % modulus;
            }
            return result;
        }

        [Trace]
        private static byte[] zeroPad(byte[] raw, int modLength)
        {
            byte[] returnMe = new byte[modLength];

            int srcStart = Math.Max(raw.Length - modLength - 1, 0);
            int dstStart = Math.Max(0, modLength - raw.Length - 1);
            int length = Math.Max(modLength, raw.Length - 1);
            Console.WriteLine(raw.Length + " " + returnMe.Length + " " + modLength);

            //Sean Fix to stop Source Array overflow
            if (length > raw.Length)
                length = raw.Length;
            //length = Math.Min(raw.Length, length - dstStart)
            Array.Copy(raw, srcStart, returnMe, dstStart, length);
            for (int i = 0; i <= (modLength - raw.Length - 1); i++)
            {
                returnMe[i] = 0;
            }
            return returnMe;
        }

        [Trace]
        private static int getSignificantLength(byte[] raw)
        {
            int i = 0;
            while ((raw[i] == 0))
            {
                i = i + 1;
            }
            return raw.Length - i;
        }

        [Trace]
        private static byte[] pkcs1PrivPad(byte[] raw, int modLength)
        {
            MemoryStream os = new MemoryStream();
            int padLength = (modLength - raw.Length);
            if (padLength < 11)
                return raw;
            os.WriteByte(1);
            for (int i = 2; i <= padLength - 2; i++)
            {
                os.WriteByte(255);
            }
            os.WriteByte(0);
            os.Write(raw, 0, raw.Length);
            byte[] temp = os.ToArray();
            return temp;
        }

        [Trace]
        private static RSAParameters DecodeRSAPrivateKey(byte[] privKey)
        {
            byte[] MODULUS = null;
            byte[] E = null;
            byte[] D = null;
            byte[] P = null;
            byte[] Q = null;
            byte[] DP = null;
            byte[] DQ = null;
            byte[] IQ = null;

            MemoryStream mem = new MemoryStream(privKey);
            BinaryReader binr = new BinaryReader(mem);
            RSAParameters RSAparams = new RSAParameters();

            byte bt = 0;
            UInt16 twobytes = 0;
            int elems = 0;

            //Try
            twobytes = binr.ReadUInt16();
            if (twobytes == 33072)
            {
                binr.ReadByte();
            }
            else if (twobytes == 33328)
            {
                binr.ReadInt16();
            }
            else
            {
                return RSAparams;
            }
            twobytes = binr.ReadUInt16();
            if (twobytes != 258)
                return RSAparams;
            bt = binr.ReadByte();
            if (bt != 0)
                return RSAparams;

            elems = getIntegerSize(binr);
            MODULUS = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            E = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            D = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            P = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            Q = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            DP = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            DQ = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            IQ = binr.ReadBytes(elems);

            RSAparams.Modulus = MODULUS;
            RSAparams.D = D;
            RSAparams.Exponent = E;
            RSAparams.P = P;
            RSAparams.Q = Q;
            RSAparams.DP = DP;
            RSAparams.DQ = DQ;
            RSAparams.InverseQ = IQ;
            //'Catch ex As Exception
            //'Return RSAparams
            //'Finally
            binr.Close();
            binr.Dispose();
            mem.Close();
            mem.Dispose();
            //'End Try
            return RSAparams;
        }

        [Trace]
        private static int getIntegerSize(BinaryReader binr)
        {
            byte bt = 0;
            byte lowbyte = 0;
            byte highbyte = 0;
            int count = 0;
            bt = binr.ReadByte();
            if (bt != 2)
                return 0;
            bt = binr.ReadByte();
            if (bt == 129)
            {
                count = binr.ReadByte();
            }
            else
            {
                if (bt == 130)
                {
                    highbyte = binr.ReadByte();
                    lowbyte = binr.ReadByte();
                    byte[] modint = {
                    lowbyte,
                    highbyte,
                    0,
                    0
                };
                    count = BitConverter.ToInt32(modint, 0);
                }
                else
                {
                    count = bt;
                }
            }
            while (binr.ReadByte() == 0)
            {
                count = count - 1;
            }
            binr.BaseStream.Seek(-1, SeekOrigin.Current);
            return count;
        }

        //Sub ShowBytes(info As String, data() As Byte)
        //    Console.WriteLine("{0}  [{1} bytes]", info, data.Length)
        //    For i As Integer = 1 To data.Length
        //        Console.Write("{0:X2}  ", data(i - 1))
        //        If i Mod 16 = 0 Then Console.WriteLine()
        //    Next i
        //    Console.WriteLine(vbCrLf & vbCrLf)
        //End Sub

    }

    public class NetSuiteCrypto
    {
        [Transaction]
        public string CreateAuthToken(string companyID, string mappingString)
        {
            byte[] privateKey = { 48, 130, 2, 93, 2, 1, 0, 2, 129, 129, 0, 194, 213, 93, 81, 55, 237, 222, 137, 10, 125, 62, 217, 220, 4, 64, 170, 0, 234, 114, 148, 58, 160, 219, 60, 253, 32, 16, 35, 132, 99, 170, 85, 231, 178, 20, 111, 206, 20, 199, 193, 102, 113, 51, 74, 38, 99, 245, 220, 26, 74, 158, 211, 201, 193, 204, 168, 140, 207, 32, 76, 107, 146, 64, 124, 97, 112, 31, 18, 114, 231, 246, 45, 33, 105, 114, 231, 9, 98, 46, 251, 188, 12, 69, 79, 34, 78, 115, 50, 66, 244, 150, 18, 169, 98, 141, 16, 186, 147, 76, 53, 15, 144, 84, 169, 115, 210, 202, 233, 131, 61, 58, 114, 43, 177, 176, 189, 100, 2, 66, 127, 11, 160, 70, 168, 230, 234, 59, 33, 2, 3, 1, 0, 1, 2, 129, 128, 78, 203, 205, 238, 208, 8, 210, 204, 103, 194, 153, 141, 176, 142, 195, 188, 61, 156, 147, 244, 96, 245, 183, 85, 38, 38, 54, 128, 182, 197, 60, 25, 124, 24, 40, 109, 195, 81, 226, 43, 212, 139, 137, 171, 190, 117, 4, 245, 28, 104, 251, 109, 58, 22, 183, 247, 158, 227, 17, 243, 246, 57, 114, 252, 101, 248, 132, 240, 225, 152, 185, 108, 174, 248, 4, 73, 87, 231, 209, 65, 208, 51, 221, 53, 49, 191, 148, 118, 53, 197, 164, 31, 247, 30, 108, 221, 51, 34, 214, 203, 22, 159, 126, 167, 141, 244, 156, 47, 202, 48, 22, 29, 156, 161, 89, 241, 142, 78, 10, 145, 65, 63, 52, 244, 153, 233, 49, 177, 2, 65, 0, 233, 8, 254, 87, 55, 248, 196, 241, 220, 177, 247, 247, 86, 153, 192, 179, 232, 251, 11, 67, 23, 108, 47, 193, 67, 142, 71, 216, 92, 89, 141, 54, 94, 214, 187, 18, 134, 195, 189, 110, 224, 209, 34, 187, 41, 6, 225, 1, 247, 111, 122, 122, 51, 152, 21, 12, 149, 24, 109, 8, 253, 146, 157, 125, 2, 65, 0, 214, 8, 158, 167, 222, 136, 229, 250, 79, 147, 105, 167, 88, 34, 198, 124, 110, 32, 252, 76, 161, 51, 189, 177, 22, 237, 231, 44, 188, 234, 132, 102, 163, 162, 110, 123, 15, 135, 199, 207, 148, 158, 44, 38, 213, 156, 119, 97, 250, 194, 249, 106, 25, 221, 172, 254, 193, 92, 86, 27, 32, 129, 21, 117, 2, 64, 77, 36, 132, 5, 221, 106, 133, 207, 199, 14, 71, 22, 226, 221, 45, 20, 161, 152, 145, 102, 217, 87, 32, 11, 235, 80, 43, 106, 109, 79, 219, 214, 86, 216, 224, 190, 198, 75, 255, 230, 183, 151, 163, 214, 175, 67, 46, 179, 86, 244, 217, 103, 160, 178, 196, 173, 16, 162, 48, 94, 28, 139, 47, 133, 2, 65, 0, 137, 108, 105, 106, 1, 113, 70, 176, 108, 45, 139, 53, 222, 90, 29, 181, 65, 4, 190, 217, 248, 218, 254, 221, 216, 138, 17, 215, 96, 200, 247, 15, 235, 218, 220, 50, 249, 106, 197, 249, 91, 68, 31, 183, 35, 138, 94, 0, 180, 0, 66, 34, 68, 207, 87, 71, 15, 33, 217, 75, 123, 152, 70, 13, 2, 65, 0, 133, 154, 194, 47, 16, 48, 168, 68, 24, 139, 130, 207, 204, 110, 219, 235, 83, 21, 163, 144, 235, 90, 181, 222, 77, 245, 118, 131, 191, 91, 25, 253, 15, 241, 111, 171, 233, 243, 159, 212, 36, 243, 51, 180, 141, 142, 144, 229, 45, 235, 98, 41, 0, 97, 124, 87, 144, 13, 54, 117, 28, 157, 225, 15 };

            RSAParameters rsaParam = DecodeRSAPrivateKey(privateKey);

            double millis = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
            string millisStr = millis + "";
            if (millisStr.IndexOf(".", StringComparison.Ordinal) > -1) millisStr = millisStr.Substring(0, millisStr.Length - (millisStr.Length - millisStr.IndexOf(".", StringComparison.Ordinal)));
            string plainText = companyID + " " + mappingString + " " + millisStr;
            byte[] toEncrypt = Encoding.UTF8.GetBytes(plainText.Trim());

            byte[] encryptedBytes = privateEncrypt(toEncrypt, rsaParam);
            var authToken = ByteToString(encryptedBytes);

            return authToken;
        }

        [Trace]
        private RSAParameters DecodeRSAPrivateKey(byte[] privateKey)
        {
            MemoryStream mem = new MemoryStream(privateKey);
            BinaryReader binr = new BinaryReader(mem);
            RSAParameters RSAparams = new RSAParameters();

            var twobytes = binr.ReadUInt16();
            if (twobytes == 33072)
            {
                binr.ReadByte();
            }
            else if (twobytes == 33328)
            {
                binr.ReadInt16();
            }
            else
            {
                return RSAparams;
            }
            twobytes = binr.ReadUInt16();
            if (twobytes != 258)
                return RSAparams;
            var bt = binr.ReadByte();
            if (bt != 0)
                return RSAparams;

            var elems = getIntegerSize(binr);
            var MODULUS = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var E = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var D = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var P = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var Q = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var DP = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var DQ = binr.ReadBytes(elems);

            elems = getIntegerSize(binr);
            var IQ = binr.ReadBytes(elems);

            RSAparams.Modulus = MODULUS;
            RSAparams.D = D;
            RSAparams.Exponent = E;
            RSAparams.P = P;
            RSAparams.Q = Q;
            RSAparams.DP = DP;
            RSAparams.DQ = DQ;
            RSAparams.InverseQ = IQ;
            binr.Close();
            binr.Dispose();
            mem.Close();
            mem.Dispose();
            return RSAparams;
        }

        [Trace]
        private int getIntegerSize(BinaryReader binr)
        {
            int count;
            var bt = binr.ReadByte();
            if (bt != 2)
                return 0;
            bt = binr.ReadByte();
            if (bt == 129)
            {
                count = binr.ReadByte();
            }
            else
            {
                if (bt == 130)
                {
                    var highbyte = binr.ReadByte();
                    var lowbyte = binr.ReadByte();
                    byte[] modint = {
        lowbyte,
        highbyte,
        0,
        0
    };
                    count = BitConverter.ToInt32(modint, 0);
                }
                else
                {
                    count = bt;
                }
            }
            while (binr.ReadByte() == 0)
            {
                count = count - 1;
            }
            binr.BaseStream.Seek(-1, SeekOrigin.Current);
            return count;
        }

        [Trace]
        private string ByteToString(byte[] bytes)
        {
            string hex = BitConverter.ToString(bytes);
            hex = hex.Replace("-", "");
            return hex;
        }

        [Trace]
        private byte[] privateEncrypt(byte[] toEncrypt, RSAParameters rsaParam)
        {
            var bytes = rsaParam.Modulus;
            Array.Reverse(bytes);
            Array.Resize(ref bytes, bytes.Length + 1);
            BigInteger modulus = new BigInteger(bytes);

            int modLength = getSignificantLength(rsaParam.Modulus);
            bytes = rsaParam.D;
            Array.Reverse(bytes);
            Array.Resize(ref bytes, bytes.Length + 1);
            BigInteger D = new BigInteger(bytes);
            bytes = pkcs1PrivPad(toEncrypt, modLength);
            Array.Reverse(bytes);
            BigInteger data = new BigInteger(bytes);
            BigInteger temp = BigInteger.ModPow(data, D, modulus);
            bytes = temp.ToByteArray();
            byte[] encrypted = zeroPad(bytes, modLength);
            Array.Reverse(encrypted);
            return encrypted;
        }

        [Trace]
        private int getSignificantLength(byte[] raw)
        {
            int i = 0;
            while ((raw[i] == 0))
            {
                i = i + 1;
            }
            return raw.Length - i;
        }

        [Trace]
        private byte[] pkcs1PrivPad(byte[] raw, int modLength)
        {
            MemoryStream os = new MemoryStream();
            int padLength = (modLength - raw.Length);
            if (padLength < 11)
                return raw;
            os.WriteByte(1);
            for (int i = 2; i <= padLength - 2; i++)
            {
                os.WriteByte(255);
            }
            os.WriteByte(0);
            os.Write(raw, 0, raw.Length);
            byte[] temp = os.ToArray();
            return temp;
        }

        [Trace]
        private static byte[] zeroPad(byte[] raw, int modLength)
        {
            byte[] returnMe = new byte[modLength];

            int srcStart = Math.Max(raw.Length - modLength - 1, 0);
            int dstStart = Math.Max(0, modLength - raw.Length - 1);
            int length = Math.Max(modLength, raw.Length - 1);
            Console.WriteLine(raw.Length + " " + returnMe.Length + " " + modLength);

            //Sean Fix to stop Source Array overflow
            if (length > raw.Length)
                length = raw.Length;
            //length = Math.Min(raw.Length, length - dstStart)
            Array.Copy(raw, srcStart, returnMe, dstStart, length);
            for (int i = 0; i <= (modLength - raw.Length - 1); i++)
            {
                returnMe[i] = 0;
            }
            return returnMe;
        }
    }
}
