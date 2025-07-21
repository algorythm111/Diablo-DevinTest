using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISecuritiesRepository
    {
        int SecuritiesWithoutDefaultMarketPrices(int companyId);
        List<Security> GetSecurityList(int companyId);
        Security GetSecurity(int securityId, int companyId);
        List<Security> GetProposedSecurityList(int companyId, int userId);
        Security GetProposedSecurity(int securityId, int companyId, int userId);
        ISaveResult SaveSecurity(Security security, int userId, int roleId, int equityHolderId);
        ISaveResult PersistSecurityRights(Security security, int userId, int roleId, int empSRepId, int companyFirmId);
        ISaveResult DeleteSecurity(int securityId, int companyId);
        ISaveResult DeleteProposedSecurity(int securityId, int companyId, int userId);
        List<MarketPrice> GetMarketPrices(int securityId, int companyId, int pageSize = 1000, int page = 1, Dictionary<string, List<string>> filters = null, string sortColumn = "PriceDate", bool sortDescending = false);
        MarketPrice GetMarketPrice(int securityId, int companyId, DateTime asOfDate);
        List<BlackoutPeriod> GetBlackoutPeriods(int securityId);
        List<StockSplit> GetStockSplits(int securityId);
        List<AuthorizedShares> GetAuthorizedShares(int securityId);
        SecurityOptions GetSecurityOptions(int companyId);
        Task<ISaveResult> SaveMarketPriceAsync(int companyId, MarketPrice price, int securityId, CancellationToken cancellationToken = default);
        BlackoutPeriod GetBlackoutPeriodDetails(int securityId, int periodId);
        ISaveResult SaveBlackoutPeriod(BlackoutPeriod period, int securityId, int userId);
        ISaveResult DeleteBlackoutPeriod(int securityId, int periodId);
        ISaveResult DeleteMarketPrice(int companyId, int securityId, DateTime priceDate);
        ISaveResult SaveStockSplits(List<StockSplit> splits, int securityId, int userId);
        decimal GetMarketPrice(DateTime asOfDate, int stockOptionPlanId, string priceType);
        decimal GetMarketPriceForESPP(DateTime asOfDate, int esppPlanId, string priceType);
        int CountMarketPrices(int securityId, int sessionVarsCompanyId, Dictionary<string, List<string>> filters = null);
        decimal? GetCommonStockLastClosePrice(int companyId);
        IConvertSeriesResult ConvertProposedSecurity(int securityId, int companyId, int userId, int roleId, int equityHolderId);

        string GetSecurityCurrency(int securityId, int companyId);
        Task<List<string>> GetTickers(int companyId, CancellationToken cancellationToken = default);
    }
}
