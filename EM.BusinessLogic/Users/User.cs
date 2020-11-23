using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Users
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string OfficePhone { get; set; }
        public string LoginId { get; set; }

        [Transaction]
        public ISaveResult Save(IUserManagementRepository userManagementRepository, int userId)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    var saveResult = userManagementRepository.CreateUser(this, userId);
                    return saveResult;
                }

                var updateResult = userManagementRepository.UpdateUser(this, userId);
                return updateResult;
            }

            var result = Validate();
            if (result.IsValid)
            {
                var saveResult = Save(userManagementRepository, userId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);

        }

        [Transaction]
        public ISaveResult Delete(IUserManagementRepository userManagementRepository, int userId)
        {
            var result = userManagementRepository.DeleteUser(userId);
            return result;
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new UserValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        #region overrides

        [Transaction]
        public override string ToString()
        {
            #if DEBUG
            return $"UserId : {Id}, FirstName : {FirstName}, LastName : {LastName}";
            #else
            return base.ToString();
            #endif
        }

        [Trace]
        protected bool Equals(User other)
        {
            return Id == other.Id && FirstName == other.FirstName && LastName == other.LastName;
        }

        [Transaction]
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((User) obj);
        }

        [Transaction]
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = Id.GetHashCode();
                if (FirstName != null) hashCode = (hashCode * 397) ^ FirstName.GetHashCode();
                if (LastName != null) hashCode = (hashCode * 397) ^ LastName.GetHashCode();
                return hashCode;
            }
        }

        #endregion overrides

    }
}