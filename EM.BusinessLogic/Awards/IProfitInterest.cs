
namespace EM.BusinessLogic.Awards
{
    public interface IProfitInterest: IRestrictedAward
    {
        decimal GrantPrice { get; set; }
    }
}
