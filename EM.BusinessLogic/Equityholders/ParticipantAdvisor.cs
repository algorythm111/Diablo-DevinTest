using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using System;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Equityholders
{
    public class ParticipantAdvisor : BaseEntity
    {
        public bool AccountActive { get; set; }
        public string AccountAssociationCode { get; set; }
        public string AccountNumber { get; set; }
        public string AccountTypeCode { get; set; }
        public int? AdvisorId { get; set; }
        public int BrokerId { get; set; }
        public int EquityHolderId { get; set; }
        public bool OnlineTradingAgreementOnFile { get; set; }
        public bool SloaOnFile { get; set; }
        public bool W8OnFile { get; set; }
        public bool W9OnFile { get; set; }
        public DateTime? DateOpened { get; set; }
        public DateTime? DateClosed { get; set; }
        public string WireRoutingNumber { get; set; }
        public string DefaultFixBroker { get; set; }
                                                                                                                                                             
        public ParticipantAdvisor()
        {
            AccountAssociationCode = "X";
            AccountTypeCode = "X";
        }

        [Transaction]
        public ISaveResult Save(IEquityHolderRepository equityHolderRepo, IEquityHolderValidationRepository valRepo, int userId, int companyId)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    var saveResult = equityHolderRepo.CreateParticipantAdvisor(this, userId);
                    return saveResult;
                }
                //persist their updated data
                var updateResult = equityHolderRepo.UpdateParticipantAdvisor(this, userId);
                return updateResult;
            }
            var result = Validate(valRepo, companyId);
            if (result.IsValid)
            {
                var saveResult = Save(equityHolderRepo, valRepo, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ISaveResult SaveAdvisor(IEquityHolderRepository equityHolderRepo, IEquityHolderValidationRepository valRepo, int userId, int companyId)
        {
            if (IsValid)
            {
                if (Id == 0)
                {
                    var saveResult = equityHolderRepo.CreateAdvisor(this, userId);
                    return saveResult;
                }
                //persist their updated data
                var updateResult = equityHolderRepo.UpdateAdvisor(this, userId);
                return updateResult;
            }
            var result = Validate(valRepo, companyId);
            if (result.IsValid)
            {
                var saveResult = SaveAdvisor(equityHolderRepo, valRepo, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(IEquityHolderValidationRepository validationRepo, int companyId)
        {
            var validator = new ParticipantAdvisorValidator(validationRepo, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
