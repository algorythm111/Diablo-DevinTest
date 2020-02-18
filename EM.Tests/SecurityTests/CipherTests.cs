using System;
using EM.BusinessLogic.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.SecurityTests
{
    public class CipherTests
    {
        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void BlowfishTest()
        {
            string key = "STOCKCRO$$";
            var unixTime = DateTime.Now.ToUnixEpochTimeMilliSeconds();
            string testString = "account=10999911-6-X&rrcode=D09&timestamp=" + unixTime;
            var blowFish = new Blowfish(key);
            string encryptedTest = blowFish.Encipher(testString);
            string decrypted = blowFish.Decipher(encryptedTest);
            decrypted = decrypted.Replace("\0", "");
            Assert.Equal(testString, decrypted);
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void AESTest()
        {
            string testString = @"http://foo.com/bar/baz?returnurl=http://dubdubdub.certent.com/somesite";
            string iv = "1234567890123456";
            string key = "e*#2$+~K7_322rsJ3=0sQ~l2";
            var encryptedString = AES.Encrypt(testString, key, iv);
            var decryptedString = AES.Decrypt(encryptedString, key, iv);
            decryptedString = decryptedString.Replace("\0", "");
            Assert.Equal(testString,decryptedString);
        }
    }
}
