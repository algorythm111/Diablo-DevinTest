using EM.BusinessLogic.TokenStore.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class TokenEnumTranslator
    {
        //token_validity.tokenvaliditycode
        [Transaction]
        public TokenValidity TranslateTokenValidity(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return TokenValidity.Undefined;
            code = code.Trim().ToUpper();
            if (code == "INDETERMINATE") return TokenValidity.Indeterminate;
            if (code == "USED") return TokenValidity.Used;
            if (code == "EXPIRED") return TokenValidity.Expired;
            if (code == "MAXATTEMPTSREACHED") return TokenValidity.MaxAttemptsReached;
            if (code == "SYSTEMREVOKED") return TokenValidity.SystemRevoked;
            if (code == "MANUALLYREVOKED") return TokenValidity.ManuallyRevoked;
            throw new ArgumentException("Cannot translate " + code + " to a TokenValidity enum");
        }

        [Transaction]
        public string TranslateTokenValidity(TokenValidity code)
        {
            if (code == TokenValidity.Undefined) return string.Empty;
            if (code == TokenValidity.Indeterminate) return "Indeterminate";
            if (code == TokenValidity.Used) return "Used";
            if (code == TokenValidity.Expired) return "Expired";
            if (code == TokenValidity.MaxAttemptsReached) return "MaxAttemptsReached";
            if (code == TokenValidity.SystemRevoked) return "SystemRevoked";
            if (code == TokenValidity.ManuallyRevoked) return "ManuallyRevoked";
            throw new ArgumentException("Unsupported value for " + code);
        }
    }
}
