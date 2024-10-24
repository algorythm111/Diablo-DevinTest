using System.Collections.Generic;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.CapControls
{
    public static class DownloadDataResultExtensions
    {
        [Trace]
        public static void AddInvestorList(this DownloadDataResult ddr, List<InvestorDataObject> investorList)
        {
            ddr.InvestorDataObjects.AddRange(investorList);
        }

        [Trace]
        public static void AddInvestor(this DownloadDataResult ddr, InvestorDataObject investor)
        {
            ddr.InvestorDataObjects.Add(investor);
        }

        [Trace]
        public static void AddCommonSeriesList(this DownloadDataResult ddr, List<CommonSeriesData> commonSeriesList)
        {
            ddr.CommonSeriesData.AddRange(commonSeriesList);
        }

        [Trace]
        public static void AddCommonSeries(this DownloadDataResult ddr, CommonSeriesData commonSeries)
        {
            ddr.CommonSeriesData.Add(commonSeries);
        }

        [Trace]
        public static void AddCommonOwnershipList(this DownloadDataResult ddr, List<CommonOwnershipData> commonOwnershipList)
        {
            ddr.CommonOwnershipData.AddRange(commonOwnershipList);
        }

        [Trace]
        public static void AddCommonOwnership(this DownloadDataResult ddr, CommonOwnershipData commonOwnership)
        {
            ddr.CommonOwnershipData.Add(commonOwnership);
        }

        [Trace]
        public static void AddPreferredConvertibleSeriesList(this DownloadDataResult ddr, List<PreferredConvertibleSeriesData> preferredConvertibleSeriesList)
        {
            ddr.PreferredConvertibleSeriesData.AddRange(preferredConvertibleSeriesList);
        }

        [Trace]
        public static void AddPreferredConvertibleSeries(this DownloadDataResult ddr, PreferredConvertibleSeriesData preferredConvertibleSeries)
        {
            ddr.PreferredConvertibleSeriesData.Add(preferredConvertibleSeries);
        }

        [Trace]
        public static void AddPreferredNonConvertibleSeriesList(this DownloadDataResult ddr, List<PreferredNonConvertibleSeriesData> preferredNonConvertibleSeriesList)
        {
            ddr.PreferredNonConvertibleSeriesData.AddRange(preferredNonConvertibleSeriesList);
        }

        [Trace]
        public static void AddPreferredNonConvertibleSeries(this DownloadDataResult ddr, PreferredNonConvertibleSeriesData preferredNonConvertibleSeries)
        {
            ddr.PreferredNonConvertibleSeriesData.Add(preferredNonConvertibleSeries);
        }

        [Trace]
        public static void AddPreferredOwnershipList(this DownloadDataResult ddr, List<PreferredOwnershipData> preferredOwnershipList)
        {
            ddr.PreferredOwnershipData.AddRange(preferredOwnershipList);
        }

        [Trace]
        public static void AddPreferredOwnershipSeries(this DownloadDataResult ddr, PreferredOwnershipData preferredOwnership)
        {
            ddr.PreferredOwnershipData.Add(preferredOwnership);
        }

        [Trace]
        public static void AddOptionPlanSeriesList(this DownloadDataResult ddr, List<OptionPlanSeriesData> optionPlanSeriesList)
        {
            ddr.OptionPlanSeriesData.AddRange(optionPlanSeriesList);
        }

        [Trace]
        public static void AddOptionPlanSeries(this DownloadDataResult ddr, OptionPlanSeriesData optionPlanSeries)
        {
            ddr.OptionPlanSeriesData.Add(optionPlanSeries);
        }

        [Trace]
        public static void AddOptionPlanOwnershipList(this DownloadDataResult ddr, List<OptionPlanOwnershipData> optionPlanOwnershipList)
        {
            ddr.OptionPlanOwnershipData.AddRange(optionPlanOwnershipList);
        }

        [Trace]
        public static void AddOptionPlanOwnership(this DownloadDataResult ddr, OptionPlanOwnershipData optionPlanOwnership)
        {
            ddr.OptionPlanOwnershipData.Add(optionPlanOwnership);
        }

        [Trace]
        public static void AddOptionPlanExerciseList(this DownloadDataResult ddr, List<OptionPlanExerciseData> optionPlanExerciseList)
        {
            ddr.OptionPlanExerciseData.AddRange(optionPlanExerciseList);
        }

        [Trace]
        public static void AddOptionPlanExercise(this DownloadDataResult ddr, OptionPlanExerciseData optionPlanExercise)
        {
            ddr.OptionPlanExerciseData.Add(optionPlanExercise);
        }

        [Trace]
        public static void AddWarrantPlanSeriesList(this DownloadDataResult ddr, List<WarrantPlanSeriesData> warrantPlanSeriesList)
        {
            ddr.WarrantPlanSeriesData.AddRange(warrantPlanSeriesList);
        }

        [Trace]
        public static void AddWarrantPlanSeries(this DownloadDataResult ddr, WarrantPlanSeriesData warrantPlanSeries)
        {
            ddr.WarrantPlanSeriesData.Add(warrantPlanSeries);
        }

        [Trace]
        public static void AddWarrantPlanOwnershipList(this DownloadDataResult ddr, List<WarrantPlanOwnershipData> warrantPlanOwnershipList)
        {
            ddr.WarrantPlanOwnershipData.AddRange(warrantPlanOwnershipList);
        }

        [Trace]
        public static void AddWarrantPlanOwnership(this DownloadDataResult ddr, WarrantPlanOwnershipData warrantPlanOwnership)
        {
            ddr.WarrantPlanOwnershipData.Add(warrantPlanOwnership);
        }

        [Trace]
        public static void AddWarrantPlanExerciseList(this DownloadDataResult ddr, List<WarrantPlanExerciseData> warrantPlanExerciseList)
        {
            ddr.WarrantPlanExerciseData.AddRange(warrantPlanExerciseList);
        }

        [Trace]
        public static void AddWarrantPlanExercise(this DownloadDataResult ddr, WarrantPlanExerciseData warrantPlanExercise)
        {
            ddr.WarrantPlanExerciseData.Add(warrantPlanExercise);
        }

        [Trace]
        public static void AddvestingScheduleList(this DownloadDataResult ddr, List<VestingScheduleObjectData> vestingScheduleList)
        {
            ddr.VestingScheduleObjectData.AddRange(vestingScheduleList);
        }

        [Trace]
        public static void AddVestingSchedule(this DownloadDataResult ddr, VestingScheduleObjectData vestingSchedule)
        {
            ddr.VestingScheduleObjectData.Add(vestingSchedule);
        }
    }
}
