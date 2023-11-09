using EM.BusinessLogic.FxRates.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;

namespace EM.BusinessLogic.FxRates
{
    public class FxRateToCreate : FxRateBase
    {
        public DateTime AsOfDate { get; set; }

        public string FromCurrency { get; set; }

        public string ToCurrency { get; set; }

        [Transaction]
        public ValidationResult validate()
        {
            var validator = new FxRateCreateValidator();
            return validator.Validate(this);
        }
    }
}
