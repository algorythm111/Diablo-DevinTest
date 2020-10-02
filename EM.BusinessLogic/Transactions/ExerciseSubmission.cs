using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Transactions
{
    public class ExerciseSubmission : BaseEntity
    {
        public int CompanyId { get; set; }
        public int BrokerId { get; set; }
        public int AdvisorId { get; set; }

        // step 1
        public int EquityHolderId { get; set; }

        // step 2
        public bool IsSar{ get; set; }
        public int AwardId { get; set; }

        // step 3
        public DateTime? ExerciseDate { get; set; }
        public decimal SharesToExercise { get; set; }
        public ExerciseStatus ExerciseStatus { get; set; }

        // step 4
        public AwardPaymentMethod AwardPaymentMethod { get; set; } // STC, WTC, Cash, Cashless (sell all shares to be exercised)
        public TaxPaymentMethod TaxPaymentMethod { get; set; } // STC, WTC, Cash
        public ShareElectionMethod ShareElectionMethod { get; set; }
        public decimal SalePrice { get; set; } // availability depends on award/tax payment types. See Brad's chart.
        public decimal FMVforSharePayment { get; set; } // availability depends on award/tax payment types
        public decimal FMVforExerciseDate { get; set; } // availability depends on award/tax payment types
        public bool SellRemaining { get; set; } // availability depends on award/tax payment types

        // FIX specific
        public bool BypassAutomaticExecution { get; set; }
        public OrderActionType OrderActionType { get; set; }
        public decimal LimitPrice { get; set; }


        // other
        public StockSwapMethod StockSwapMethod { get; set; }
        public decimal SurrenderedShares { get; set; }
        public bool Take83bElection { get; set; }
        public DateTime? ElectionDateFor83b { get; set; }
        public bool Is10b51Trade { get; set; }

        /// <summary>
        /// Creates a new exercise
        /// </summary>
        /// <returns></returns>
        public ISaveResult CreateExercise(
            ITransactionRepository repo, ITransactionValidationRepository valRepo, IEquityHolderRepository eqHolderRepo, int companyId, int userId, int roleId)
        {
            var errFac = new ResultErrorFactory();
            if (IsValid)
            {
                if (Id == 0)
                {
                    // create new exercise
                    var saveResult = repo.CreateExercise(companyId, userId, roleId, this);
                    if (!saveResult.Successful) return saveResult;

                    Id = saveResult.CreatedIds.First();

                    return saveResult;
                }
                return errFac.GetErrorResult(new List<string> { "Exercise already exists" });
            }

            CompanyId = companyId;
            var result = Validate(valRepo, eqHolderRepo);
            if (result.IsValid)
            {
                var saveResult = CreateExercise(repo, valRepo, eqHolderRepo, companyId, userId, roleId);
                return saveResult;
            }
            return errFac.GetErrorResult(result);
        }

        public ValidationResult Validate(ITransactionValidationRepository valRepo, IEquityHolderRepository eqHolderRepo)
        {
            var validator = new ExerciseSubmissionValidator(valRepo, eqHolderRepo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

    }
}
