using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.TokenStore.Enums;
using System;

namespace EM.BusinessLogic.TokenStore
{
    public class Token : BaseEntity
    {
        public int Attempts { get; set; }
        public DateTime Created { get; set; }
        public DateTime Expiration { get; set; }
        public int MaxAttempts { get; set; }
        public DateTime NotValidBefore { get; set; }
        public TokenValidity TokenValidity { get; set; }
        public string TokenValue { get; set; }
    }
}
