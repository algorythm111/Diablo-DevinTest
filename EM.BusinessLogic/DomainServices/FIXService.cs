using EM.BusinessLogic.Enums;
using EM.BusinessLogic.FIXServiceReference;
using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.DomainServices
{
    public class FIXService: IFIXService
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const string FIXOrderWebservicePath = "sys/EASIFIX/Orders.asmx";

        public FIXService()
        {
        }

        public (int fixOrderId, string errorMessage) CreateFIXOrder(
            string webserviceHost,
            string SUID,
            decimal brokerID,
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
                var orderClient = CreateFixOrderSoapClient(webserviceHost);
                var createOrderResult = orderClient.CreateOrder(SUID,
                    orderType,
                    FixSide.Sell,
                    timeInForce,
                    transactionType.ToString(),
                    transactionID,
                    (int)brokerID,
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
            catch (Exception ex)
            {
                Log.Error("Failed to submit FIX order", ex);
                errorMessage = ex.Message;
            }
            return (fixOrderId, errorMessage);
        }

        private OrdersSoapClient CreateFixOrderSoapClient(string host)
        {
            var address = $"{host}/{FIXOrderWebservicePath}";
            Binding binding = host.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase) ?
                new BasicHttpsBinding() : (Binding)new BasicHttpBinding();

            return new OrdersSoapClient(binding, new EndpointAddress(address));
        }
    }
}
