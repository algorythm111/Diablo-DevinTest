using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using Hangfire;
using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Infrastructure
{
    public class LongSharesLotUpdateManager : ILongSharesLotUpdateManager
    {
        private Dictionary<decimal, List<decimal>> CompanyLots { get; set; }

        public LongSharesLotUpdateManager()
        {
            CompanyLots = new Dictionary<decimal, List<decimal>>();
        }

        [Transaction]
        public void Add(decimal companyId, decimal lotId)
        {
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (lotId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(lotId), "Argument must be greater than zero.");
            }
            List<decimal> lots;
            if (CompanyLots.ContainsKey(companyId))
            {
                lots = CompanyLots[companyId];
            }
            else
            {
                lots = new List<decimal>();
                CompanyLots.Add(companyId, lots);
            }
            if (!lots.Contains(lotId))
            {
                lots.Add(lotId);
            }
        }

        [Transaction]
        public void EnqueueUpdates()
        {
            foreach (var keyValue in CompanyLots)
            {
                BackgroundJob.Enqueue<ILongSharesRepository>(r => r.CompleteSoldLongShareSales(keyValue.Key, keyValue.Value));
            }
        }
    }
}
