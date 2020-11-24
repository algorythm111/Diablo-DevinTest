using EM.BusinessLogic.Enums;
using EM.BusinessLogic.FIXServiceReference;
using EM.BusinessLogic.Interfaces;
using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.DomainServices
{
    public class FIXService: IFIXService
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const string FIXOrderWebservicePath = "sys/EASIFIX/Orders.asmx";

        public FIXService()
        { }

        [Transaction]
        public (int fixOrderId, string errorMessage) CreateFIXOrder(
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
            string transactionID)
        {
            int fixOrderId = -1;
            string errorMessage = string.Empty;
            try
            {
                using (var orderClient = CreateFixOrderSoapClient(webserviceHost))
                { 
                    var createOrderResult = orderClient.CreateOrder(SUID,
                        orderType,
                        FixSide.Sell,
                        timeInForce,
                        transactionType.ToString(),
                        transactionID,
                        (int)fixBrokerID,
                        accountNumber,
                        tickerSymbol,
                        (int)shareQuantity,
                        sharePrice,
                        expirationDate,
                        ref fixOrderId,
                        ref errorMessage);

                    FIXEngineReturnCode returnCode = (FIXEngineReturnCode)createOrderResult;

                    if (fixOrderId < 1 ||
                        (returnCode != FIXEngineReturnCode.Success &&
                        returnCode != FIXEngineReturnCode.ExchangeClosedOrderQueued))
                    {
                        fixOrderId = -1;
                        errorMessage = returnCode.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("Failed to submit FIX order", ex);
                errorMessage = ex.Message;
            }
            return (fixOrderId, errorMessage);
        }

        [Transaction]
        public (int fixOrderId, string errorMessage, FIXEngineReturnCode returnCode) CancelReplaceOrder(
            string webserviceHost,
            string SUID,
            decimal originalFixOrderId,
            decimal fixBrokerID,
            string accountNumber,
            string tickerSymbol,
            decimal shareQuantity,
            decimal limitPrice,
            DateTime expirationDate)
        {
            int fixOrderId = -1;
            string errorMessage = string.Empty;
            FIXEngineReturnCode returnCode = FIXEngineReturnCode.None;
            try
            {
                using (var orderClient = CreateFixOrderSoapClient(webserviceHost))
                {
                    var changeLimitPriceResult = orderClient.CancelReplaceOrder(SUID,
                        originalFixOrderId.ToString(),
                        FixSide.Sell,
                        (int)fixBrokerID,
                        accountNumber,
                        tickerSymbol,
                        (int)shareQuantity,
                        limitPrice,
                        expirationDate,
                        ref fixOrderId,
                        ref errorMessage);

                    returnCode = (FIXEngineReturnCode)changeLimitPriceResult;

                    if (fixOrderId < 1 ||
                        (returnCode != FIXEngineReturnCode.Success &&
                        returnCode != FIXEngineReturnCode.ExchangeClosedOrderQueued))
                    {
                        fixOrderId = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("Failed to submit FIX order", ex);
                errorMessage = ex.Message;
            }
            return (fixOrderId, errorMessage, returnCode);
        }

        [Trace]
        private OrdersSoapClient CreateFixOrderSoapClient(string host)
        {
            var address = $"{host}/{FIXOrderWebservicePath}";
            Binding binding = host.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase) ?
                new BasicHttpsBinding() : (Binding)new BasicHttpBinding();

            return new OrdersSoapClient(binding, new EndpointAddress(address));
        }
    }
}
