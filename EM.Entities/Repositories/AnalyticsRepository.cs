using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Helpers;
using EM.Entities.Results;
using System;
using System.Collections.Generic;

namespace EM.Entities.Repositories
{
    public class AnalyticsRepository : SessionInfoRepository, IAnalyticsRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private readonly IXignite _xignite;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public AnalyticsRepository(IOracleContext databaseContext, IXignite xIgnite)
            : base(databaseContext)
        {
            _reverseLookup = new ReverseLookup(databaseContext);
            _xignite = xIgnite;
        }

        public List<ManagementCarveOut> GetManagementCarveOuts(int companyId)
        {
            return new List<ManagementCarveOut>();
        }

        public ManagementCarveOut GetManagementCarveOut(int managementCarveOutId)
        {
            return new ManagementCarveOut();
        }

        public ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId)
        {
            var saveResult = new SaveResult();
            return saveResult;
        }
    }
}