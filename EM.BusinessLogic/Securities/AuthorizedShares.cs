using System;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities
{
    public class AuthorizedShares
    {
        public int SecurityId { get; set; }
        public DateTime AuthorizationDate { get; set; }
        public decimal Shares { get; set; }
        public string Comment { get; set; }

        [Transaction]
        public ValidationResult validate()
        {
            var validator = new AuthorizedSharesValidator();
            return validator.Validate(this);
        }
    }
}
