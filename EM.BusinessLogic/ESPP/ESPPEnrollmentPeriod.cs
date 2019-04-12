using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.ESPP.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEnrollmentPeriod : BaseEntity
    {
        public string Prefix { get; set; }
        public decimal EnrollmentNumber { get; set; }
        public string Description { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CloseDayCutOffTime { get; set; }
        public int? PurchasePeriodId { get; set; }
        public int OfferingPeriodId { get; set; }
        public string AppliesToPurchasePeriod { get; set; }
        public ISaveResult Save(IESPPValidationRepository validationRepo, IESPPOfferingPeriodsRepository repo, int companyId, int offeringPeriodId, int? enrollmentPeriodId)
        {
            var validationResult = Validate(validationRepo, companyId, enrollmentPeriodId);
            if (validationResult.IsValid)
            {
                return repo.SaveEnrollmentPeriod(companyId, offeringPeriodId, this);
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validationResult);
        }

        private ValidationResult Validate(IESPPValidationRepository repo, int companyId, int? enrollmentPeriodId)
        {
            var validator = new ESPPEnrollmentPeriodsValidator(repo, companyId, enrollmentPeriodId);
            var validationResult = validator.Validate(this);
            IsValid = validationResult.IsValid;
            return validationResult;
        }
    }
}
