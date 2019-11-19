using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Orders;
using EM.Entities.Brokers;

namespace EM.Entities.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private readonly IFIXService fixService;
        private readonly IOracleContext dbContext;

        public OrderRepository(IOracleContext dbCtx, IFIXService fixSvc)
        {
            fixService = fixSvc;
            dbContext = dbCtx;
        }

        #region Business Service layer
        public string CancelOrder(CancelPendingOrderRequest cancelOrderRequest)
        {
            throw new NotImplementedException();
        }

        public ChangeLimitOrderResult ChangeLimitOrder(ChangeLimitOrderRequest newLimitRequest)
        {
            throw new NotImplementedException();
        }

        public BrokerOrderSetup GetBrokerSetupForOrders(decimal companyId, decimal brokerId)
        {
            var companyBroker = this.GetCompanyBroker(companyId, brokerId);
            if (companyBroker == null) { return null; }

            return new BrokerOrderSetup()
            {
                GtcOrderEnabled = "Y" == companyBroker.GTCLIMITORDERSUPPORTEDFLAG,
                LimitOrderEnabled = "Y" == companyBroker.DAYLIMITORDERSUPPORTEDFLAG,
                TickSizeEnabled = "Y" == companyBroker.SUPPORTMINPRICEINCREMENTFLAG,
                UserDollarForMaxAmount = "D" == companyBroker.SHAREORDOLLARAMOUNTCODE,
                MaxTransactionAmount = companyBroker.MAXVALUEFIXTRANSACTION,
                TickSize = companyBroker.MINPRICEINCREMENT,
                TickSizeError = companyBroker.MINPRICEINCREMENTERRORMSG
            };
        }
        #endregion

        #region Repo + infrastructure layer
        public virtual EMS_COMPANY_BROKER GetCompanyBroker(decimal companyId, decimal brokerId)
        {
            return dbContext.EMS_COMPANY_BROKERS.AsNoTracking()
                .FirstOrDefault(cb => cb.COMPANYID == companyId && cb.BROKERID == brokerId);
        }
        #endregion
    }
}
