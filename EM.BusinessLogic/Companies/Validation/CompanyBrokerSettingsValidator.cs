using EM.BusinessLogic.Brokers;
using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class CompanyBrokerSettingsValidator : AbstractValidator<CompanyBrokerSettings>
    {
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
        }
    }
}
