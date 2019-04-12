using FluentValidation;

namespace EM.BusinessLogic.Reports.Validation
{
    public class SubmitBatchValidator : AbstractValidator<SubmitBatch>
    {
        public SubmitBatchValidator()
        {
            RuleFor(x => x.BatchReportId).NotEmpty();
            RuleFor(x => x.DestinationFolder).NotEmpty();
            RuleFor(x => x.ReportDateSelection).NotEmpty();
            RuleFor(x => x.NotifyOnCompletion).NotNull();
            RuleFor(x => x.ReportDates).NotEmpty().When(x => x.ReportDateSelection == "Custom Range").WithMessage("Required Report Dates for Custom Range.");
            RuleFor(x => x.DateRangeSelected).NotEmpty().When(x => x.ReportDateSelection == "Custom Range").WithMessage("Required Report Span for Custom Range.");

            RuleFor(x => x.FiscalPeriod).NotEmpty().When(x => x.ReportDateSelection == "Fiscal Period").WithMessage("Required Fiscal Period Selection.");
        }
    }
}
