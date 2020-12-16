using System.Linq;
using EM.BusinessLogic.Brokers;
using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class CompanyBrokerSettingsValidator : AbstractValidator<CompanyBrokerSettings>
    {
        static CompanyBrokerSettingsValidator()
        {
            ValidStcBufferAmountValues = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        }

        public CompanyBrokerSettingsValidator()
        {
            RuleFor(x => x.BrokerId).NotNull();
            RuleFor(x => x.NonSection16DefaultBroker).NotNull();
            RuleFor(x => x.NonSection16DedicatedFixBroker).NotNull();
            RuleFor(x => x.NonSection16FAFacilitatesSDS).NotNull();
            RuleFor(x => x.NonSection16FAFacilitatesNonSDS).NotNull();
            RuleFor(x => x.NonSection16BrokerSDS).NotNull();
            RuleFor(x => x.NonSection16BrokerNonSDS).NotNull();
            RuleFor(x => x.Section16DefaultBroker).NotNull();
            RuleFor(x => x.Section16DedicatedFixBroker).NotNull();
            RuleFor(x => x.Section16FAFacilitatesSDS).NotNull();
            RuleFor(x => x.Section16FAFacilitatesNonSDS).NotNull();
            RuleFor(x => x.Section16BrokerSDS).NotNull();
            RuleFor(x => x.Section16BrokerNonSDS).NotNull();

            RuleFor(x => x.SupportFixSellAll).NotNull();
            RuleFor(x => x.SupportFixSellRemaining).NotNull();
            RuleFor(x => x.SupportFixSellToCover).NotNull();
            
            When(x =>!string.IsNullOrEmpty(x.FacilitationAccountNbr), () => {
                RuleFor(x => x.FacilitationAccountNbr).Matches(@"^\d{0,9}$")
                 .WithMessage("Facilitation Account should be numeric value with max length 9");
            });
            When(x => x.StcBufferAmount.HasValue, () => {
                RuleFor(cbs => cbs.StcBufferAmount.Value)
                    .InclusiveBetween(ValidStcBufferAmountValues.Min(), ValidStcBufferAmountValues.Max())
                    .WithMessage($"Sell to Cover buffer amount must be between {ValidStcBufferAmountValues.Min()} " +
                                 $"and {ValidStcBufferAmountValues.Max()}");
            });
        }

        public static int[] ValidStcBufferAmountValues { get; }
    }
}