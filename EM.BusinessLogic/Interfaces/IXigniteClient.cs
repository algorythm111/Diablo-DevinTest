using System;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices.XIgnite.Models;

namespace EM.BusinessLogic.Interfaces
{
    public interface IXigniteClient
    {
        Task<XigniteGlobalHistoricalQuote[]> GetGlobalHistoricalQuotes(
            string identifiers, XigniteIdentifierType identifierType, DateTime identifierAsOfDate, XigniteAdjustmentMethod adjustmentMethod, DateTime asOfDate);

        Task<XigniteGlobalHistoricalQuotes> GetGlobalHistoricalQuotesRange(
            string tickerSymbol, XigniteIdentifierType symbol, DateTime? identifierAsOfDate, XigniteAdjustmentMethod adjustmentMethod, DateTime beginDate, DateTime endDate);
    }
}