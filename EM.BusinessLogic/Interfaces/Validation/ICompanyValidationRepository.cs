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
        IList<InUseCurrencySymbol> GetCurrencySymbolsInUse(int companyId);
    }
}
