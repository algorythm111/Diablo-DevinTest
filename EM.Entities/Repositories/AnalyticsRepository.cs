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
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public AnalyticsRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
            _reverseLookup = new ReverseLookup(databaseContext);
        }

        public List<ManagementCarveOut> GetManagementCarveOutList(int companyId)
        {
            return new List<ManagementCarveOut>() { 
                new ManagementCarveOut() {
                    CarveOutName = "Carve-Out Variable #1",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.VariableAmount,
                    TotalAllocated = 68.58m,
                    CreatedBy = "ADMIN123",
                    CreateDate = new DateTime(2019, 4, 1)
                },
                new ManagementCarveOut() {
                    CarveOutName = "Carve-Out Fix #1",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedAmount,
                    TotalAllocated = 29.65m,
                    CreatedBy = "ADMIN9876",
                    CreateDate = new DateTime(2019, 9, 30)
                },
                new ManagementCarveOut() {
                    CarveOutName = "Carve-Out Fix #2",
                    CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                    TotalAllocated = 72.36m,
                    CreatedBy = "CEO9998",
                    CreateDate = new DateTime(2019, 3, 31)
                },
            };
        }

        public ManagementCarveOutSecurity GetManagementCarveOut(int managementCarveOutId)
        {
            return new ManagementCarveOutSecurity()
            {
                Id = managementCarveOutId,
                CarveOutName = "Carve-Out Fix #2",
                CarveOutBasis = BusinessLogic.Analytics.Enums.CarveOutBasis.FixedRate,
                CreatedBy = "CEO9998",
                CreateDate = new DateTime(2019, 31, 3),
                Amount = 100,
                IssueDate = new DateTime(2019, 31, 3),
                PayoutBasis = BusinessLogic.Analytics.Enums.PayoutBasis.DistributableEquity
            };
        }

        public ISaveResult DeleteManagementCarveOut(int managementCarveOutId, int companyId)
        {
            var saveResult = new SaveResult();
            return saveResult;
        }
    }
}