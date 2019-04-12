using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans;

namespace EM.Tests.DataGeneration
{
    public class PerformanceCycleGenerator
    {
        private readonly IAwardRepository _awardRepo;

        public PerformanceCycleGenerator(IAwardRepository awardRepo)
        {
            _awardRepo = awardRepo;
        }

        public void CleanupGeneratedData(PerformanceCycleParameter perfCycle, int companyId)
        {
            _awardRepo.DeletePerformanceCycleParameter(companyId, perfCycle.Id);
        }

        public PerformanceCycleParameter GeneratePerformanceCycleParameter(int companyId, StockIncentivePlan plan)
        {
            var perf = new PerformanceCycleParameter();
            perf.CycleScheduleName = "I LIKE TOAST";
            perf.StockOptionPlans.Add(plan.Id, plan.PlanName);
            perf.UseGrantDateForCycleStartFlag = "Y";
            perf.PerformanceCycleSegments.Add(new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = 30,
                Unit = "Day(s)"
            });
            perf.PerformanceCycleSegments[0].PerformanceMetricSegments.Add(new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "TEST Metric 1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 110
            });

            var result = _awardRepo.SavePerformanceCycleParameter(perf, companyId, 0, true);
            perf.Id = result.CreatedIds.First();
            return perf;
        }

    }
}
