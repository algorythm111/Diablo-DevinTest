namespace EM.BusinessLogic.Awards
{
    public interface IPerformanceRestrictedAward : IRestrictedAward, IPerformanceAward
    {        
        decimal? FinalPerformanceFactor { get; set; }
    }
}
