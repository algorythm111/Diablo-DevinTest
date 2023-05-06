using EM.BusinessLogic.Interfaces.Persistence;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class FileManagerRepository : SessionInfoRepository, IFileManagerRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FileManagerRepository>();
        public FileManagerRepository(IOracleContext databaseContext) : base(databaseContext)
        { }

        public string GetRootFolder(int companyId)
        {
            return context.BS__EMS_COMPANIES.Where(a => a.COMPANYID == companyId)
                    .Select(a => a.CLIENTCOMPANYID)
                    .FirstOrDefault();
        }
    }
}