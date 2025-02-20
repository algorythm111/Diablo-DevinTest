using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;

namespace EM.BusinessLogic.Awards
{
    public interface IStockOption : IAward
    {
        DateTime OptionExpirationDate { get; set; }
        DateTime? ExerciseExpirationDate { get; set; }
        decimal SharesGranted { get; set; }
        decimal GrantPrice { get; set; }
        string StockExchangeCurrency { get; set; }
        CurrencyInput GrantPriceInput { get; set; }
        decimal ExercisableShares { get; set; }
        decimal SharesPendingExercise { get; set; }
        decimal ExercisedShares { get; set; }
        decimal UnvestedShares { get; }
        decimal VestedAndExercisedShares { get; }
        decimal UnvestedAndExercisedShares { get; }
        List<OptionFairValueOverride> FairValueOverrides { get; set; }
        List<StockOptionCancellation>  Cancellations { get; set; }
        bool ReturnExerciseToBroker { get; set; }
        bool ShowReturnExerciseToBroker { get; set; }
        decimal? OriginalSharesGranted { get; set; }
        decimal? MarketPriceAtAward { get; set; } // add this for list page
        decimal? ISO422ID { get; set; }
        List<TerminationOverride> TerminationOverrides { get; set; }
        ISaveResult Save(IAwardRepository repo, IAwardValidationRepository valRepo, IPlanRepository planRepo, int userId, int companyId);
        ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, DateTime cancelDate);
        ISaveResult Cancel(IAwardRepository repo, int companyId, int userId, Cancellation cancellation);
        void Exercise();
        void Reprice();

    }
}
