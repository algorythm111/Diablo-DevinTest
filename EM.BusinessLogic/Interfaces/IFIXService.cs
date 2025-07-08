using EM.BusinessLogic.Enums;
using EM.BusinessLogic.FIXServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface IFIXService
    {
        (int fixOrderId, string errorMessage) CreateFIXOrder(
            string webserviceHost,
            string SUID,
            decimal fixBrokerID,
            string accountNumber,
            string tickerSymbol,
            decimal shareQuantity,
            decimal sharePrice,
            DateTime expirationDate,
            FixOrderType orderType,
            FixTimeInForce timeInForce,
            FixTransactionType transactionType,
            string transactionID,
            string traderInfo);

        (int fixOrderId, string errorMessage, FIXEngineReturnCode returnCode) CancelReplaceOrder(
            string webserviceHost,
            string SUID,
            decimal originalFixOrderId,
            decimal fixBrokerID,
            string accountNumber,
            string tickerSymbol,
            decimal shareQuantity,
            decimal limitPrice,
            DateTime expirationDate);
    }
}
