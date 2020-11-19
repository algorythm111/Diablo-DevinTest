using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderGroup : BaseEntity
    {
        private readonly Lazy<EquityHolderGroupValidator> _validator =
            new Lazy<EquityHolderGroupValidator>(() => new EquityHolderGroupValidator());

        private readonly Lazy<ResultErrorFactory> _errFactory =
            new Lazy<ResultErrorFactory>(() => new ResultErrorFactory());

        public int HeadEquityHolderId { get; set; }
        public DateTime CreationDateTime { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public EquityHolder HeadEquityHolder { get; set; }
        public User CreatedBy { get; set; }
        public User LastModifiedBy { get; set; }
        public bool GroupMemberManagementEnabled { get; set; }
        public List<EquityHolderGroupMember> GroupMembers { get; set; }

        [Transaction]
        public ISaveResult Save(IEquityHolderGroupRepository equityHolderGroupRepository, int userId, int companyId)
        {
            if (this.IsValid)
            {
                if (this.Id == 0)
                {
                    return equityHolderGroupRepository.CreateGroup(companyId, this, userId);
                }

                return equityHolderGroupRepository.UpdateGroup(companyId, this, userId);
            }

            ValidationResult validationResult = this.Validate();
            if (validationResult.IsValid)
            {
                return this.Save(equityHolderGroupRepository, userId, companyId);
            }

            return _errFactory.Value.GetErrorResult(validationResult);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            ValidationResult result = _validator.Value.Validate(this);
            this.IsValid = result.IsValid;
            return result;
        }
    }
}
