using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Plans;

namespace EM.Tests.Core.Factory
{
    public static class PerformanceCycleFactory
    {
        public static PerformanceCycleParameter PerformanceCycle(int planId, string planName)
        {
            var perf = new PerformanceCycleParameter();
            perf.CycleScheduleName = StaticRandom.GetString();
            perf.StockOptionPlans.Add(planId, planName);
            perf.UseGrantDateForCycleStartFlag = "Y";
            perf.PerformanceAwardType = PerformanceAwardType.Banking;

            var metric = new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "Metric1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 200
            };

            var segment = new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = 1,
                Unit = "Day(s)",
            };

            segment.PerformanceMetricSegments.Add(metric);
            perf.PerformanceCycleSegments.Add(segment);
            return perf;
        }

        public static PerformanceCycleParameter CreatePerformanceCycleSingleMetricSingleSegment(int planId, string planName, int duration, string unit, string name = null)
        {
            name = name ?? StaticRandom.GetString();

            var metricSegment = new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "Metric 1",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 999
            };

            var cycleSegment = new PerformanceCycleSegment()
            {
                CycleNumber = 1,
                PercentSharesGranted = 100,
                Time = duration,
                Unit = unit,
            };

            cycleSegment.PerformanceMetricSegments.Add(metricSegment);

            var cycleParameter = new PerformanceCycleParameter();
            cycleParameter.CycleScheduleName = name;
            cycleParameter.StockOptionPlans.Add(planId, planName);
            cycleParameter.UseGrantDateForCycleStartFlag = "Y";
            cycleParameter.PerformanceAwardType = PerformanceAwardType.Banking;
            cycleParameter.PerformanceCycleSegments.Add(cycleSegment);
            return cycleParameter;
        }

        public static PerformanceCycleParameter CreatePerformanceCycleSingleMetricMultipleSegments(int planId, string planName, int duration, string unit, int numSegments, string name = null)
        {
            name = name ?? StaticRandom.GetString();

            var metricSegment = new PerformanceMetricSegment()
            {
                MetricNumber = 1,
                MetricName = "Metric",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 999
            };

            var performanceCycleSegments = Enumerable.Range(1, numSegments).Select(i =>
                new PerformanceCycleSegment
                {
                    CycleNumber = i,
                    Time = duration,
                    Unit = unit,
                    PercentSharesGranted = 100.0 / numSegments,
                    PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                    {
                        metricSegment
                    }
                }
            );

            var cycleParameter = new PerformanceCycleParameter();
            cycleParameter.CycleScheduleName = name;
            cycleParameter.StockOptionPlans.Add(planId, planName);
            cycleParameter.UseGrantDateForCycleStartFlag = "Y";
            cycleParameter.PerformanceAwardType = PerformanceAwardType.Banking;
            cycleParameter.PerformanceCycleSegments.AddRange(performanceCycleSegments);
            return cycleParameter;
        }

        public static PerformanceCycleParameter CreatePerformanceCycleOneMonth(int planId, string planName, string name = null)
        {
            return CreatePerformanceCycleSingleMetricSingleSegment(planId, planName, 1, "Month(s)", name);
        }

        public static PerformanceCycleParameter CreatePerformanceCycleOneMonth(StockIncentivePlan plan, string name = null)
        {
            return CreatePerformanceCycleOneMonth(plan.Id, plan.PlanName, name);
        }

        public static PerformanceCycleParameter CreatePerformanceCycleOneYear(int planId, string planName, string name = null)
        {
            return CreatePerformanceCycleSingleMetricSingleSegment(planId, planName, 1, "Year(s)", name);
        }

        public static PerformanceCycleParameter CreatePerformanceCycleOneYear(StockIncentivePlan plan, string name = null)
        {
            return CreatePerformanceCycleOneYear(plan.Id, plan.PlanName, name);
        }

        public static PerformanceCycleParameter CreatePerformanceCycleFourQuartersTwoMetrics(StockIncentivePlan plan, DateTime? cycleStartDate = null, string cycleScheduleName = null)
        {
            cycleScheduleName = cycleScheduleName ?? StaticRandom.GetString();
            var useGrantDateForCycleStartFlag = cycleStartDate.HasValue ? "N" : "Y";

            var metricA = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Goal A",
                PercentOfCycleSegmentShares = 60,
                MinimumPerformanceFactor = 10,
                MaximumPerformanceFactor = 210
            };

            var metricB = new PerformanceMetricSegment
            {
                MetricNumber = 2,
                MetricName = "Goal B",
                PercentOfCycleSegmentShares = 40,
                MinimumPerformanceFactor = 50,
                MaximumPerformanceFactor = 250
            };

            var performanceCycleSegments = Enumerable.Range(1, 4).Select(i =>
                new PerformanceCycleSegment
                {
                    CycleNumber = i,
                    Time = 4,
                    Unit = "Quarter(s)",
                    PercentSharesGranted = 25,
                    PerformanceMetricSegments = new List<PerformanceMetricSegment>()
                    {
                        metricA,
                        metricB
                    }
                }
            );

            var performanceCycleParameter = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = cycleScheduleName,
                UseGrantDateForCycleStartFlag = useGrantDateForCycleStartFlag,
                CycleStartDate = cycleStartDate
            };
            performanceCycleParameter.StockOptionPlans.Add(plan.Id, plan.PlanName);
            performanceCycleParameter.PerformanceCycleSegments.AddRange(performanceCycleSegments);

            return performanceCycleParameter;
        }

        public static PerformanceCycleParameter CreatePerformanceCycle(StockIncentivePlan plan, VestingTemplate vestingTemplate, string cycleScheduleName = null)
        {
            cycleScheduleName = cycleScheduleName ?? StaticRandom.GetString();

            var performanceCycleParameter = new PerformanceCycleParameter()
            {
                PerformanceAwardType = PerformanceAwardType.Banking,
                CycleScheduleName = cycleScheduleName,
                UseGrantDateForCycleStartFlag = "Y",
                CycleStartDate = null,
                StockOptionPlans = new Dictionary<int, string> { { plan.Id, plan.PlanName } },
                PerformanceCycleSegments = new List<PerformanceCycleSegment>()
            };

            var metric = new PerformanceMetricSegment
            {
                MetricNumber = 1,
                MetricName = "Metric",
                PercentOfCycleSegmentShares = 100,
                MinimumPerformanceFactor = 0,
                MaximumPerformanceFactor = 200,
            };

            foreach (var vestingTemplateSegment in vestingTemplate.VestingTemplateSegments)
            {
                if (vestingTemplateSegment.VestFrequency == VestFrequency.OnceAtEnd)
                {
                    performanceCycleParameter.PerformanceCycleSegments.Add(new PerformanceCycleSegment
                    {
                        CycleNumber = performanceCycleParameter.PerformanceCycleSegments.Count + 1,
                        Time = vestingTemplateSegment.PeriodicUnits,
                        Unit = CommonDateTypeToPerformanceCycleParameterTimeUnit(vestingTemplateSegment.PeriodicUnitType),
                        PerformanceMetricSegments = new List<PerformanceMetricSegment> { metric },
                        PercentSharesGranted = (double)vestingTemplateSegment.VestingPercent,
                    });
                }
                else
                {
                    for (int unitIndex = 0; unitIndex < vestingTemplateSegment.PeriodicUnits; ++unitIndex)
                    {
                        performanceCycleParameter.PerformanceCycleSegments.Add(new PerformanceCycleSegment
                        {
                            CycleNumber = performanceCycleParameter.PerformanceCycleSegments.Count + 1,
                            Time = 1,
                            Unit = CommonDateTypeToPerformanceCycleParameterTimeUnit(vestingTemplateSegment.PeriodicUnitType),
                            PerformanceMetricSegments = new List<PerformanceMetricSegment> { metric },
                            PercentSharesGranted = (double)vestingTemplateSegment.VestingPercent / vestingTemplateSegment.PeriodicUnits,
                        });
                    }
                }
            }

            return performanceCycleParameter;
        }

        private static string CommonDateTypeToPerformanceCycleParameterTimeUnit(CommonDateType timeUnit)
        {
            switch (timeUnit)
            {
                case CommonDateType.Days:
                    return "Day(s)";
                case CommonDateType.Months:
                    return "Month(s)";
                case CommonDateType.Quarters:
                    return "Quarter(s)";
                case CommonDateType.Years:
                    return "Year(s)";
            }
            throw new ArgumentException($"timeUnit = {timeUnit}");
        }
    }
}
