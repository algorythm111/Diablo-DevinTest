using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// Converts strings to enums for Automapper
    /// </summary>
    public static class ReverseReportEnumMapping
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="reportSource"></param>
        /// <returns></returns>
        [Trace]
        public static ReportSource MapReportSource(string reportSource)
        {
            return reportSource?.GetValueFromDescription<ReportSource>() ?? ReportSource.Standard;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="reportFrequency"></param>
        /// <returns></returns>
        [Trace]
        public static ScheduleFrequency MapScheduleFrequency(string reportFrequency)
        {
            return reportFrequency?.GetValueFromDescription<ScheduleFrequency>() ?? ScheduleFrequency.Daily;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ftpFlag"></param>
        /// <returns></returns>
        [Trace]
        public static FtpFlag MapFtpFlag(string ftpFlag)
        {
            return ftpFlag?.GetValueFromDescription<FtpFlag>() ?? FtpFlag.N;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="interval"></param>
        /// <returns></returns>
        [Trace]
        public static Interval MapInterval(string interval)
        {
            return interval?.GetValueFromDescription<Interval>() ?? Interval.N;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="state"></param>
        /// <returns></returns>
        [Trace]
        public static State MapState(string state)
        {
            return state?.GetValueFromDescription<State>() ?? State.A;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userFlag"></param>
        /// <returns></returns>
        [Trace]
        public static ExternalUserFlag MapExternalUserFlag(string userFlag)
        {
            return userFlag?.GetValueFromDescription<ExternalUserFlag>() ?? ExternalUserFlag.N;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterType"></param>
        /// <returns></returns>
        [Trace]
        public static FilterType MapFilterType(string filterType)
        {
            return filterType?.GetValueFromDescription<FilterType>() ?? FilterType.Text;
        }

    }
}