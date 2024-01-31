using System;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.ESPP.Validation;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEquityholderPayrollData : BaseEntity
    {
        public decimal EquityholderId { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal? AnnualSalary { get; set; }
        public ESPPEquityholderPayPeriod PayPeriodFrequency { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public decimal? LastModUserId { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public string EquityholderCode { get; set; }
        public decimal? PayrollDataId { get; set; }
        public decimal HdnEquityholderId { get; set; }
        public DateTime HdnAsOfDate { get; set; }
        public string AnnualSalaryCurrency { get; set; }

        public string PayFrequency { get; set; }

        [Transaction]
        public ISaveResult Save(int companyId, int userId, IESPPValidationRepository validationRepo, IESPPEquityholderPayrollDataRepository repo, bool createnew)
        {
            var validationResult = Validate(validationRepo, companyId);
            if (createnew)
            {
                IsValid = validationResult.IsValid;
            }
            else
            //onupdate check if there is change eqh id and asofdate
            {
                if (this.EquityholderId == this.HdnEquityholderId && this.AsOfDate == this.HdnAsOfDate)
                {
                    IsValid = true;
                }
                else
                {
                    IsValid = validationResult.IsValid;
                }
            }
            if (IsValid )
            {
                return repo.SaveEsppEquityholderPayrollData( userId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate( IESPPValidationRepository repo, int companyId)
        {
            var validator = new ESPPEquityholderPayrollDataValidator(repo);
            var validationResult = validator.Validate(this);
            return validationResult;
        }

    }
}
