using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.Tests.UI.TestBase;

namespace EM.Tests.UI.Factory
{
    public static class VestingTemplateFactory
    {
        /// <summary>
        /// Cliff after 1 day
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static VestingTemplate CreateOneDay(string name = null)
        {
            name = name ?? StaticRandom.GetString();

            var segment = new VestingTemplateSegment
            {
                SegmentNumber = 1,
                PeriodicUnits = 1,
                PeriodicUnitType = CommonDateType.Days,
                VestFrequency = VestFrequency.OnceAtEnd,
                VestingPercent = 100
            };

            var template = new VestingTemplate
            {
                ScheduleName = name,
                Description = name,
            };
            template.VestingTemplateSegments.Add(segment);

            return template;
        }

        /// <summary>
        /// Cliff after 1 month
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static VestingTemplate CreateOneMonth(string name = null)
        {
            name = name ?? StaticRandom.GetString();

            var segment = new VestingTemplateSegment
            {
                SegmentNumber = 1,
                PeriodicUnits = 1,
                PeriodicUnitType = CommonDateType.Months,
                VestFrequency = VestFrequency.OnceAtEnd,
                VestingPercent = 100
            };

            var template = new VestingTemplate
            {
                ScheduleName = name,
                Description = name,
            };
            template.VestingTemplateSegments.Add(segment);

            return template;
        }

        public static VestingTemplate CreateTwoMonth(string name = null)
        {
            name = name ?? StaticRandom.GetString();
            var segment = new VestingTemplateSegment
            {
                SegmentNumber = 1,
                PeriodicUnits = 2,
                PeriodicUnitType = CommonDateType.Months,
                VestFrequency = VestFrequency.Periodically,
                VestingPercent = 100
            };
            var vestingTemplate = new VestingTemplate
            {
                ScheduleName = name,
                Description = name,
            };
            vestingTemplate.VestingTemplateSegments.Add(segment);
            return vestingTemplate;
        }

        public static VestingTemplate CreateYears(params decimal[] vestingPercents)
        {
            var vestingTemplate = new VestingTemplate { ScheduleName = StaticRandom.GetString() };
            for (var segmentIndex = 0; segmentIndex < vestingPercents.Length; segmentIndex++)
            {
                vestingTemplate.VestingTemplateSegments.Add(new VestingTemplateSegment
                {
                    SegmentNumber = segmentIndex + 1,
                    PeriodicUnits = 1,
                    PeriodicUnitType = CommonDateType.Years,
                    VestFrequency = VestFrequency.OnceAtEnd,
                    VestingPercent = vestingPercents[segmentIndex]
                });
            }
            return vestingTemplate;
        }

        public static VestingTemplate CreateSingleSegment(CommonDateType unit, int numUnits, VestFrequency vestFrequency, string name = null)
        {
            name = name ?? StaticRandom.GetString();
            var segment = new VestingTemplateSegment
            {
                SegmentNumber = 1,
                PeriodicUnits = numUnits,
                PeriodicUnitType = unit,
                VestFrequency = vestFrequency,
                VestingPercent = 100
            };
            var vestingTemplate = new VestingTemplate
            {
                ScheduleName = name,
                Description = name,
            };
            vestingTemplate.VestingTemplateSegments.Add(segment);
            return vestingTemplate;
        }
    }
}
