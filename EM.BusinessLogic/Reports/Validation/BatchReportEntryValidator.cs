using FluentValidation;

namespace EM.BusinessLogic.Reports.Validation
{
    public class BatchReportEntryValidator : AbstractValidator<BatchReportEntry>
    {
        public BatchReportEntryValidator()
        {
            RuleFor(x => x.ReportBatchId).NotEmpty();
        }
    }
}
