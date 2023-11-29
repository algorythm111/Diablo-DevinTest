using System.Linq;
using System.Runtime.Remoting.Contexts;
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
                    })
                    .WithMessage("Baseline currency cannot be removed.")
                    .Must((currencySettings, currencies, context) =>
                    {
                        var symbols = currencies.Select(x => x.IsoSymbol);
                        var symbolsInUse = repo.GetCurrencySymbolsInUse(company.Id);
                        return !symbolsInUse.Except(symbols).Any();
                    })
                    .WithMessage("Currency used in security, plan or grant cannot be removed.");
            }).Otherwise(() =>
            {
                var errorMsg = string.Empty;
                RuleFor(x => x.Currencies)
                    .NotEmpty()
                    .Must((currencySettings, currencies, context) => {
                        var baselineCurrencySymbol = repo.GetBaselineCurrencySymbol(company.Id, company.Currency);
                        var isoCode =  baselineCurrencySymbol != null ?
                             currencies.FirstOrDefault(c => c.IsoSymbol == baselineCurrencySymbol).IsoSymbol : string.Empty;
                        errorMsg = repo.CanDeselectMultiCurrency(company.Id, isoCode);
                        return string.IsNullOrWhiteSpace(errorMsg);
                    })
                    .WithMessage((_) => {
                        return errorMsg;
                    });
            });
        }
    }
}