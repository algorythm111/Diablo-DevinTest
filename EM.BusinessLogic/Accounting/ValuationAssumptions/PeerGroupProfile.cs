using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Accounting.ValuationAssumptions
{
    public class PeerGroupProfile : BaseEntity
    {
        public int CompanyId { get; set; }
        public PeerGroupCalcTicker PeerGroupCalcTicker { get; set; }

        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository, int userId)
        {
            if (IsValid)
            {
                return accountingRepository.SavePeerGroupProfile(this, userId);
            }
            var result = Validate();
            if (IsValid)
            {
                return Save(accountingRepository, userId);
            }

            var errResult = new ResultErrorFactory();
            return errResult.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new PeerGroupProfileValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
