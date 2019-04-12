using FluentValidation;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class FilterConfigurationValidator : AbstractValidator<FilterConfigurationDefinition>
    {
        public FilterConfigurationValidator()
        {
            //RuleFor(x => x.SiteID).NotEmpty();
            RuleFor(x => x.ScheduleType).NotEmpty();
            RuleFor(x => x.Type).NotEmpty();
            RuleFor(x => x.Filter).NotEmpty();
            RuleFor(x => x.Format).NotEmpty();
            RuleFor(x => x.HeaderFooter).NotEmpty();
            RuleFor(x => x.FileName).NotEmpty();
            RuleFor(x => x.FileID).NotEmpty();
        }
    }
}
