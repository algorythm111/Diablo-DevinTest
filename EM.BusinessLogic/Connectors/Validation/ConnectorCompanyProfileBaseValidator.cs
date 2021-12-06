using FluentValidation;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class ConnectorCompanyProfileBaseValidator : AbstractValidator<ConnectorCompanyProfileBase>
    {
        public ConnectorCompanyProfileBaseValidator()
        {
            RuleForEach(x => x.ExportFileDefinitions).SetValidator(new ExportFileDefinitionValidator());
        }
    }
}
