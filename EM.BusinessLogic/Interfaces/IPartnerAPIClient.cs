using EM.BusinessLogic.LongShares;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface IPartnerAPIClient
    {
        Task<BalanceAndPositions> GetAccountBalanceAndPositionsAsync(string accountNumber, string tickerSymbol, CancellationToken cancellationToken = default);
        int GetMaxApiRetries();
        int? GetMaxRequestBatchSize();
        Task<Dictionary<string, TdaQuote>> GetTdaRealtimeQuote(string accountNumber, params string[] tickerSymbols);
        Task<bool> SendAddLotsRequestAsync(AddLotRequests addLotRequests);
        Task<List<DepositResponse>> SendDepositRequestAsync(SharesDepositRequests sharesDepositRequests);
        Task<List<RSSaleResponse>> SendRSSaleRequestAsync(RSSaleRequests rsSaleRequests);
        Task<bool> SendUpdateLotsRequestAsync(UpdateLotsRequests updLotsRequests);
        Task<bool> BeginProcessingNotification(string tickerSymbol);
    }
}
