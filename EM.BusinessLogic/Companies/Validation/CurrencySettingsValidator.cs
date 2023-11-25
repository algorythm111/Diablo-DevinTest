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
                    })
                    .WithMessage("Baseline currency cannot be removed.")
                    .Must((currencySettings, currencies, context) =>
                    {
                        var symbols = currencies.Select(x => x.IsoSymbol);
                        var symbolsInUse = repo.GetCurrencySymbolsInUse(company.Id);
                        return !symbolsInUse.Select(x=>x.IsoSymbol).Except(symbols).Any();
                    })
                    .WithMessage("Currency used in security, plan or grant cannot be removed.");
            });

            When(x => !x.AllowMultiCurrency, () =>
            {
                RuleFor(x => x.AllowMultiCurrency == false)
                  .Must((currencySettings, currencies, context) =>
                  {
                      var symbolsInUse = repo.GetCurrencySymbolsInUse(company.Id);
                      return !symbolsInUse.Any();
                  })
                  .WithMessage("Currency used in security, plan or grant cannot be removed.");           
            });
        }
    }
}