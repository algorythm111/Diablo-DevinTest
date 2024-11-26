using System;
using System.Collections.Generic;
using EM.BusinessLogic.Dividends.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Dividends
{
    public class DEUVestingScheduleDetails
    {
        public decimal? DESequenceNumber { get; set; }
        public string GrantNumber { get; set; }
        public string DivEquivType { get; set; }
        public decimal? DividendEquivalentUnits { get; set; }
        public decimal Vested { get; set; }
        public decimal Unvested { get; set; }
        public decimal EarnedCash { get; set; }
        public decimal UnearnedCash { get; set; }
        public decimal CancelledShares { get; set; }
        public decimal? CurrentResidual { get; set; }
        public decimal? PreviousResidual { get; set; }
        public decimal CancelledCashPlusInterest { get; set; }
        public decimal IncrementalCash { get; set; }
        public DateTime? RecordDate { get; set; }
        public int DeuPecision { get; set; }
        public bool IsScheduleEditable { get; set; }

        public string DEVestMethod { get; set; }
        public List<DateTime> VestingScheduleAsOfDates { get; set; }

        public decimal TotalSegmentShares { get; set; }
        public DateTime? SelectedAsOfDate { get; set; }
        public decimal? DivEquivId { get; set; }
        public List<DEVestingSegment> DEVestingSegments { get; set; }
        public bool IsValid { get; set; }

        [Trace]
        public ValidationResult Validate(IDividendValidationRepository dividendRepo)
        {
            var validator = new DEUVestingScheduleDetailsValidator(dividendRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        public ISaveResult UpdateDeVestingScheduleSegments(
            IDividendRepository repo, IDividendValidationRepository validationRepository, DEUVestingScheduleDetails deuVestingScheduleDetails)
        {
            var result = deuVestingScheduleDetails.Validate(validationRepository);

            if (result.IsValid)
            {
                var saveResult = repo.UpdateDeVestingScheduleSegments(deuVestingScheduleDetails.DivEquivId.ToInt(),
                    deuVestingScheduleDetails.SelectedAsOfDate.ToDateTime(), deuVestingScheduleDetails.DEVestingSegments);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        public DEUVestingScheduleDetails()
        {
            DEVestingSegments = new List<DEVestingSegment>();
            VestingScheduleAsOfDates = new List<DateTime>();
        }
    }
}

