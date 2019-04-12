using FluentValidation;

namespace EM.BusinessLogic.Users.Validation
{
    public class SSOCertificateValidator : AbstractValidator<SSOCertificate>
    {
        public SSOCertificateValidator()
        {
            RuleFor(x => x.PrivateKey).NotEmpty();
            RuleFor(x => x.PrivateKeyPassword).NotEmpty();
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
