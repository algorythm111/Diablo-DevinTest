using EM.BusinessLogic.Interfaces.Validation;
using System.Linq;

namespace EM.Entities.Repositories.Validation
{
    public class ConnectorValidationRepository : SessionInfoRepository, IConnectorValidationRepository
    {
        public ConnectorValidationRepository(IOracleContext context)
            : base(context)
        {

        }

        public bool IsUniqueFileNameCompanyIdentifier(string fileNameCompanyIdentifier, int companyId)
        {
            return !context.EMS_CONNECTOR_COMPANY.Any(
                x => x.COMPANYID != companyId
                  && x.FILENAMECOMPANYIDENTIFIER.ToUpper() == fileNameCompanyIdentifier.ToUpper());
        }
    }
}
