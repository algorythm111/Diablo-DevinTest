using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class ConnectorCompanyProfileValidator : AbstractValidator<ConnectorCompanyProfile>
    {
        public ConnectorCompanyProfileValidator(IConnectorValidationRepository connectorValidationRepository, int companyId)
        {
            RuleFor(x => x.FileNameCompanyIdentifier)
                .MaximumLength(10)
                .When(x => !string.IsNullOrEmpty(x.FileNameCompanyIdentifier));

            RuleFor(x => x.FileNameCompanyIdentifier)
                .Matches(@"^[0-9a-zA-Z]+$")
                .When(x => !string.IsNullOrEmpty(x.FileNameCompanyIdentifier));

            RuleFor(x => x.FileNameCompanyIdentifier)
                .Must(x => connectorValidationRepository.IsUniqueFileNameCompanyIdentifier(x, companyId))
                .When(x => !string.IsNullOrEmpty(x.FileNameCompanyIdentifier))
                .WithMessage(x => "The value for the File Name Company Identifier is not unique. Please specify another value.");
        }
    }
}
