using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.Entities.Repositories.Validation
{
    public class TaxValidationRepository : SessionInfoRepository, ITaxValidationRepository
    {
        public TaxValidationRepository(IOracleContext oracleContext) : base(oracleContext)
        {
            
        }

        public bool IsDuplicateName(string name, int companyId)
        {
            return context.EMS_TAX_ITEMS.FirstOrDefault(x => x.COMPANYID == companyId && x.ITEMNAME == name.Trim()) != null;
        }
    }
}
