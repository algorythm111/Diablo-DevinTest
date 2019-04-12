using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public interface ISupportsDEU
    {
        DividendEquivalentType DividendEquivalentType { get; set; }
        decimal TargetDEUSharesGranted { get; set; }
        decimal DEUSharesScheduledToVest { get; set; }
        decimal DEUSharesCancelledDueToPerformance { get; set; }
        decimal DEUIncrementalShares { get; set; }
        decimal ActualDEUSharesEarned { get; set; }
    }
}
