
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceCycleParameterValidator : AbstractValidator<PerformanceCycleParameter>
    {
        public PerformanceCycleParameterValidator(IAwardValidationRepository repo, int companyId)
        {
            RuleFor(x => x.StockOptionPlans.Count).GreaterThan(0);
            RuleFor(x => x.CycleScheduleName).NotEmpty();
            RuleFor(x => x).Must(x => x.PerformanceAwardType == PerformanceAwardType.Banking);
            RuleFor(x => x.CycleStartDate).NotEmpty().When(x => x.UseGrantDateForCycleStartFlag == "N");
            RuleFor(x => x.UseGrantDateForCycleStartFlag).NotEmpty();
            RuleFor(x => x).Must(x => repo.IsDuplicateScheduleName(x.CycleScheduleName, companyId)).When(x => x.Id == 0).WithMessage("Duplicate Schedule Name");
            RuleFor(x => x.PerformanceCycleSegments).Must(x => x.Count == 1).When(x => x.ApplyToHybridModel);
            RuleFor(x => x.ApplyToHybridModel).Equal(true).When(x => x.IsHybridModel);

            RuleFor(x => x.PerformanceCycleSegments.Sum(y => y.PercentSharesGranted)).Must(sum => sum.CompareDouble(100));
            RuleForEach(x => x.PerformanceCycleSegments).SetValidator(x => new PerformanceCycleSegmentValidator(x.IsHybridModel, x.ApplyToHybridModel));

        }
    }
}
