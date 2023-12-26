using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Taxes.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Taxes
{
    public class TaxItem : BaseEntity
    {
        public int companyId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool DefaultTaxItem { get; set; }
        public bool IsFICAMedicare { get; set; }
        public string Country { get; set; }
        public string StateOrProvince { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public RoundingRule RoundingRule { get; set; }
        public TaxAddressApplication ApplyTo { get; set; }
        public int Precision { get; set; }
        public decimal? MinAnnualSupplementalCompensation { get; set; }
        public decimal? MaxAnnualSupplementalCompensation { get; set; }
        public List<TaxItemRate> TaxItemRates;
        public string WithholdingSalaryLimit { get; set; }
        public DateTime? TaxItemEffectiveDate { get; set; }
        public string MostRecentRateOrAmount { get; set; }
        public decimal? BrokerJurisdictionId { get; set; }
        [NotMapped]
        public string IsoCurrencyCode { get; set; }
        public TaxItem()
        {
            TaxItemRates = new List<TaxItemRate>();
        }

        [Transaction]
        public ISaveResult Save(ITaxRepository taxRepository, ITaxValidationRepository validationRepository, int userId)
        {
            var result = Validate(validationRepository);
            if (IsValid)
            {
                return taxRepository.SaveTaxItem(this, companyId, userId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(ITaxValidationRepository validationRepository)
        {
            var validator = new TaxItemValidator(validationRepository);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
