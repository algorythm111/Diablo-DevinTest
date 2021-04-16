using EM.BusinessLogic.TokenStore;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ITokenStoreRepository
    {
        Token CreateDigitToken(int length, DateTime expiration, int maxAttempts, DateTime? notValidBefore = null);
        Token CreateHexToken(int length, DateTime expiration, int maxAttempts, DateTime? notValidBefore = null);
        //IEnumerable<decimal> GetActiveTokenIds();
        //IEnumerable<decimal> GetActiveTokenIds(string tokenValue);
        TokensSnapshot GetTokensSnapshot(string tokenValue);
        //IEnumerable<decimal> GetValidTokenIds();
        //IEnumerable<decimal> GetValidTokenIds(string tokenValue);
        void IncrementTokenAttempts(IEnumerable<decimal> tokenIds);
        void RevokeTokens(IEnumerable<decimal> tokenIds);
        //bool TokenExists(string tokenValue);
        //bool TryGetTokenValidity(string tokenValue, out TokenValidity tokenValidity);
        void UseToken(decimal tokenId);
        void RelateToken(decimal queueId, int tokenId);
    }
}
