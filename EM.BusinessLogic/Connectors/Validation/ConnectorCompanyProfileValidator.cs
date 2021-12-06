using FluentValidation;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class ConnectorCompanyProfileValidator : AbstractValidator<ConnectorCompanyProfile>
    {
        public ConnectorCompanyProfileValidator()
        {
            Include(new ConnectorCompanyProfileBaseValidator());
        }
    }
}
