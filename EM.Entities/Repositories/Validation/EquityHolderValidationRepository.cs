using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.Entities.Repositories.Validation
{
    public class EquityHolderValidationRepository : SessionInfoRepository, IEquityHolderValidationRepository
    {
        public EquityHolderValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public bool IsUniqueTaxId(string taxId, int companyId, int equityHolderId)
        {
            var count = context.Database.SqlQuery<int>("select count(*) from ems_equityholder where companyid = :company and taxid = crypt(:taxid) and equityholderid != :equityHolderId", companyId,taxId, equityHolderId).FirstOrDefault();
            return count == 0;
        }

        public bool IsUniqueEquityholderCode(string equityholderCode, int companyId, int equityHolderId)
        {
            var count =
                context.EMS_EQUITYHOLDERS.Where(
                    x =>
                        x.EQUITYHOLDERCODE == equityholderCode && x.COMPANYID == companyId &&
                        x.EQUITYHOLDERID != equityHolderId).ToList().Count;
            return count == 0;
        }
    }
}
