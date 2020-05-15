using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Links;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class DynamicValidator : RecipientBaseValidator<Dynamic>
    {
        public DynamicValidator()
        {
            RuleForEach(x => x.Links).SetValidator(new PolymorphicValidator<ILink>()
                .Add(new Links.Validation.EquityHolderValidator())
                .Add(new Links.Validation.ExerciseValidator())
                .Add(new Links.Validation.PlanValidator())
                .Add(new Links.Validation.RsAwardValidator())
                .Add(new Links.Validation.SecurityIssueValidator())
                .Add(new Links.Validation.SecurityValidator())
                .Add(new Links.Validation.SeedCapitalIssueValidator())
                .Add(new Links.Validation.StockOptionValidator()));
        }
    }
}
