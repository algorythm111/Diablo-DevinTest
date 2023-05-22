using EM.BusinessLogic.Interfaces.Persistence;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class FileManagerRepository : SessionInfoRepository, IFileManagerRepository
    {
        public FileManagerRepository(IOracleContext databaseContext) : base(databaseContext) { }

        public string GetRootFolder(int companyId)
        {
            return context.BS__EMS_COMPANIES.Where(a => a.COMPANYID == companyId)
                    .Select(a => a.CLIENTCOMPANYID)
                    .FirstOrDefault();
        }
    }
}