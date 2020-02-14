using EM.BusinessLogic.TokenStore.Enums;
using EM.Utilities.Extensions;
using System;
using System.Linq;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class TokenStoreRepositoryTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void CreateGUIDTokenTest()
        {
            for (int i = 0; i < 999999; i++)
            {
                //TokenStoreRepository.CreateHexToken(32, DateTime.Now.AddDays(30), 3);
                TokenStoreRepository.CreateDigitToken(6, DateTime.Now.AddDays(10), 3);
            }

            //var token = TokenStoreRepository.CreateToken(DateTime.Now.AddDays(30), 3);
            //var tokenHex = token.GetHexValue();
            //var token6Digit = token.GetDigitValue(6);
            //Assert.NotNull(token);
            //Assert.InRange(token.Id, 1, int.MaxValue);
            //var entity = Database.TOKEN_DATA.FirstOrDefault(x => x.TOKENDATAID == token.Id);
            //Assert.NotNull(entity);
            //Assert.Equal(entity.ATTEMPTS.ToInt(), token.Attempts);
            //Assert.Equal(entity.CREATED, token.Created);
            //Assert.Equal(entity.EXPIRATION, token.Expiration);
            //Assert.Equal(entity.TOKENDATAID.ToInt(), token.Id);
            //Assert.Equal(entity.MAXATTEMPTS.ToInt(), token.MaxAttempts);
            //Assert.Equal(entity.NOTVALIDBEFORE, token.NotValidBefore);
            //Assert.Equal(TokenValidity.Indeterminate, token.TokenValidity);
            //Assert.Equal(entity.TOKENKEY, token.Key);
            //Assert.Equal(entity.TOKENDATA, token.Data);
            //Assert.NotNull(entity.TOKEN_VALIDITY);
            //Assert.InRange(entity.TOKEN_VALIDITY.TOKENVALIDITYID, 1, decimal.MaxValue);
        }
    }
}
