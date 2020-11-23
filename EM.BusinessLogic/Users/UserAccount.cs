using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Users.Enums;
using EM.BusinessLogic.Users.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Users
{
    public class UserAccount : BaseEntity
    {
        public decimal UalUserId { get; set; }

        public string LoginId { get; set; }

        public string DisplayLoginId => UalUserId == 0 ? LoginId : "******";

        public decimal CompanyId { get; set; }

        public string FullName { get; set; }
        public string Name => UalUserId == 0 ? FullName.Trim().Length > 40 ? FullName.Trim().Substring(0, 39) : FullName.Trim() : "******";
        public string UpperName => FullName.ToUpper();

        public byte[] PasswordByte { get; set; }
        public string Password { get; set; }

        public DateTime? LastLogin { get; set; }
        public string RoleName { get; set; }
        public decimal RoleId { get; set; }
        public UserAccountsYesNo SSOEnabled { get; set; }
        public string SecurityLevel { get; set; }

        public string ChangeSecurityLevel
        {
            get
            {
                if (SecurityLevel.Equals("Read Only")) return "Change to Read-Write";
                return SecurityLevel.Equals("Read-Write") ? "Change to Read Only" : string.Empty;
            }
        }

        public UserAccountsYesNo AccountDisabled { get; set; }
        public UserAccountsYesNo AccountPermanentDisabled { get; set; }
        public DateTime? PasswordModifiedDate { get; set; }
        public UserAccountsYesNo PasswordNeverExpires { get; set; }
        public UserAccountsYesNo PasswordMustChange { get; set; }
        public UserAccountsYesNo PasswordRestrictedFlag { get; set; }

        public UserAccountStatus Status
        {
            get
            {
                if (AccountPermanentDisabled == UserAccountsYesNo.Yes)
                    return UserAccountStatus.Disabled;

                if (AccountDisabled == UserAccountsYesNo.Yes)
                    return UserAccountStatus.Locked;

                if (PasswordMustChange == UserAccountsYesNo.No && PasswordModifiedDate.HasValue && AccountDisabled == UserAccountsYesNo.No)
                    return UserAccountStatus.Active;

                if (PasswordMustChange == UserAccountsYesNo.Yes && !PasswordModifiedDate.HasValue && AccountDisabled == UserAccountsYesNo.No)
                    return UserAccountStatus.New;

                if (PasswordMustChange == UserAccountsYesNo.Yes && PasswordNeverExpires == UserAccountsYesNo.No && AccountDisabled == UserAccountsYesNo.No)
                    return UserAccountStatus.Reset;

                return UserAccountStatus.Active;
            }
        }

        public bool PasswordChangeEnabled => PasswordRestrictedFlag == UserAccountsYesNo.No && UalUserId == 0;

        public UserAccountsYesNo UserAtLarge => UalUserId == 0 ? UserAccountsYesNo.No : UserAccountsYesNo.Yes;
        public bool NotUserAtLarge => UalUserId == 0;

        public string EquityHolderCode { get; set; }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new UserAccountValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }


        #region overrides of objects

        [Transaction]
        public override string ToString()
        {
            #if DEBUG
            return $"UserId : {Id}, CompanyId : {CompanyId}, RoleId : {RoleId}";
            #else
            return base.ToString();
            #endif
        }

        [Trace]
        protected bool Equals(UserAccount other)
        {
            return Id == other.Id && CompanyId == other.CompanyId && RoleId == other.RoleId;
        }

        [Transaction]
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((UserAccount)obj);
        }

        [Transaction]
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = Id.GetHashCode();
                hashCode = (hashCode * 397) ^ CompanyId.GetHashCode();
                hashCode = (hashCode * 397) ^ RoleId.GetHashCode();
                return hashCode;
            }
        }
        #endregion overrides of objects

    }
}
