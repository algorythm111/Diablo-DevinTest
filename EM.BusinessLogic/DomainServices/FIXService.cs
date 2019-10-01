using EM.BusinessLogic.FIXServiceReference;
using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.DomainServices
{
    public class FIXService: IFIXService
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


        public FIXService()
        {
        }

        public (int fixOrderId, string errorMessage) CreateFIXOrder(string SUID,
            int brokerID,
            string accountNumber,
            string tickerSymbol,
            int shareQuantity,
            decimal sharePrice,
            DateTime expirationDate,
            string transactionID)
        {
            var orderClient = new OrdersSoapClient();

            FixOrderType orderType = FixOrderType.Market;
            FixTimeInForce timeInForce = FixTimeInForce.Day;


            FixSide side = FixSide.Sell;
            string transactionType = "L";

            int fixOrderId = -1;
            string errorMessage = string.Empty;

            try
            {
                var createOrderResult = orderClient.CreateOrder(SUID,
                    orderType,
                    side,
                    timeInForce,
                    transactionType,
                    transactionID,
                    brokerID,
                    accountNumber,
                    tickerSymbol,
                    shareQuantity,
                    sharePrice,
                    expirationDate,
                    ref fixOrderId,
                    ref errorMessage);
            }
            catch (Exception ex)
            {

            }
            return (fixOrderId, errorMessage);
        }
    }
}
