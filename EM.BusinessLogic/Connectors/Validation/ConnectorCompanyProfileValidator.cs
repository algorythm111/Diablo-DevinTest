using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class ConnectorCompanyProfileValidator : AbstractValidator<ConnectorCompanyProfile>
    {
        public ConnectorCompanyProfileValidator(IConnectorValidationRepository connectorValidationRepository)
        {
            RuleFor(x => x.FileNameCompanyIdentifier).MaximumLength(10);
            RuleFor(x => x.FileNameCompanyIdentifier).Matches(@"^[0-9a-zA-Z]+$");

            RuleFor(x => x.FileNameCompanyIdentifier)
            .Must(connectorValidationRepository.IsUniqueFileNameCompanyIdentifier)
            .WithMessage(x => "The value for the File Name Company Identifier is not unique. Please specify another value.")
            .When(x => x.ConnectorInterfaceType == Enums.ConnectorInterfaceType.BDBI);
        }
    }
}
