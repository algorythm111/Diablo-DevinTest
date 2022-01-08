namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IConnectorValidationRepository
    {
        bool IsUniqueFileNameCompanyIdentifier(string fileNameCompanyIdentifier, int companyId);
    }
}
