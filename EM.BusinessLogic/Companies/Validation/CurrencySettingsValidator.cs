using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Companies.Validation
{
    public class CurrencySettingsValidator : AbstractValidator<CurrencySettings>
    {
        public CurrencySettingsValidator(ICompanyValidationRepository repo, Company company)
        {
            When(x => x.AllowMultiCurrency, () =>
            {
                RuleFor(x => x.Currencies)
                    .NotEmpty()
                    .Must((currencySettings, currencies, context) =>
                    {
                        var baselineCurrencySymbol = repo.GetBaselineCurrencySymbol(company.Id, company.Currency);
                        return baselineCurrencySymbol != null
                            && currencies.Any(c => c.IsoSymbol == baselineCurrencySymbol);
                    });
            });
        }
    }
}