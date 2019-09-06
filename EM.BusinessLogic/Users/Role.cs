using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Users.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Users
{
    /// <summary>
    /// Role describing a security level, such as SOA
    /// </summary>
    public class Role : BaseEntity
    {
        private readonly IUserRepository _repository;

        public string Name { get; set; }
        public int ParentRoleId { get; set; }
        public bool CompanyRequired { get; set; }
        public bool ProxyCompanyRequired { get; set; }
        public bool StandardRole { get; set; }
        
        private bool _proxyEquityHolderRequired;
        public bool ProxyEquityHolderRequired
        {
            get
            {
                return _proxyEquityHolderRequired;  
            }
            set
            {
                _proxyEquityHolderRequired = value;
                ProxyCompanyRequired = value;
            }
        }

        public bool Active { get; set; }

        public Role(IUserRepository repository)
        {
            _repository = repository;
        }


        public ValidationResult Validate()
        {
            var validator = new RoleValidator();
            return validator.Validate(this);
        }
    }
}
