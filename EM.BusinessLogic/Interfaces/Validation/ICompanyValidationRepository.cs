using EM.BusinessLogic.Companies;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ICompanyValidationRepository
    {
        bool IsGrantPackageLinked(int companyId);
        bool IsPlanLinked(int companyId);
        bool IsExerciseAgreementTypeChanged(int companyId, string v);
        string GetBaselineCurrencySymbol(int companyId, string countryCode);
        ISet<string> GetCurrencySymbolsInUse(int companyId);
        string CanDeselectMultiCurrency(int companyId, string isoSymbol = "");
    }
}
