using System;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Transactions
{
    public class PiuRepurchaseEvent : BaseEntity
    {
        public int EquityholderId { get; set; }
        public int AwardId { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public DateTime? ProcessedEventDate => RepurchaseDate;
        public DateTime? ScheduledDate { get; set; }
        public decimal SharesRepurchased { get; set; }
        public decimal EventShares => SharesRepurchased;
        public decimal RepurchasePrice { get; set; }
        public decimal? RepurchaseDateFmv { get; set; }
        public decimal? FMVonEventDate => RepurchaseDateFmv;
        public decimal  RepurchaseCost { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public IRestrictedAward RestrictedAward { get; set; }

        public PiuRepurchaseEvent()
        {
            EquityHolder = new EquityHolder();
            RestrictedAward = new PIU();
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new PiuRepurchaseEventValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public ISaveResult Update(ITransactionRepository repo, int companyId, int userId)
        {
            var errFac = new ResultErrorFactory();
            if (IsValid)
            {
                return repo.UpdatePiuRepurchaseEvent(this, companyId, userId);
            }

            var result = Validate();
            if (result.IsValid)
            {
                var saveResult = Update(repo, companyId, userId);
                return saveResult;
            }
            return errFac.GetErrorResult(result);
        }
    }
}