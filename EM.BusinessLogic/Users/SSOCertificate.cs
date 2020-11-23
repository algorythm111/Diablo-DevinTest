using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Users.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Users
{
    public class SSOCertificate : BaseEntity
    {
        public string PrivateKeyPassword { get; set; }
        public byte[] PrivateKey { get; set; }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new SSOCertificateValidator();
            return validator.Validate(this);
        }
    }
}
