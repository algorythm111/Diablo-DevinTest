using FluentValidation;

namespace EM.BusinessLogic.Reports.Validation
{
    public class BatchReportValidator : AbstractValidator<BatchReport>
    {
        public BatchReportValidator()
        {
            RuleFor(x => x.BatchName).NotEmpty();
            RuleFor(x => x.Id).NotNull();
            RuleFor(x => x.CompanyId).NotEmpty();
            RuleFor(x => x.DestinationFolder).NotEmpty();
        }
    }
}
