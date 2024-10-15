using System.Linq;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Accounting.Validations
{
    class PeerGroupVolatilityValidator : AbstractValidator<PeerGroupVolatility>
    {
        public PeerGroupVolatilityValidator(IAccountingRepository repo)
        {
            RuleFor(x => x.CalculationStartDate).NotEmpty().When(x => x.Id != 0);
            RuleFor(x => x.CalculationEndDate).NotEmpty();
            RuleFor(x => x.Frequency).NotNull();
            RuleFor(x => x.CalculationStartDate.Date).LessThan(x => x.CalculationEndDate.Date).WithMessage("Calculation Start Date must be less than Calculation End Date.");
            RuleFor(x => x)
                .Must(x => ProfileWeightedAverageMustAddToHundred(x.CompanyId, repo))
                .WithMessage("The Weighting Percent of your Peer Companies must total 100.");
        }

        [Trace]
        private bool ProfileWeightedAverageMustAddToHundred(int companyId, IAccountingRepository repo)
        {
            var profileTickers = repo.GetPeerGroupProfile(companyId);
            return profileTickers.Sum(x => x.PeerGroupCalcTicker.TickerWeightingPercent) == 100;
        }
    }
    

}
