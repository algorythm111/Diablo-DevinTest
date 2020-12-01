using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls
{
    public static class DownloadDataResultExtensions
    {
        [Transaction]
        public static void AddInvestorList(this DownloadDataResult ddr, List<InvestorDataObject> investorList)
        {
            ddr.InvestorDataObjects.AddRange(investorList);
        }

        [Transaction]
        public static void AddInvestor(this DownloadDataResult ddr, InvestorDataObject investor)
        {
            ddr.InvestorDataObjects.Add(investor);
        }

        [Transaction]
        public static void AddCommonSeriesList(this DownloadDataResult ddr, List<CommonSeriesData> commonSeriesList)
        {
            ddr.CommonSeriesData.AddRange(commonSeriesList);
        }

        [Transaction]
        public static void AddCommonSeries(this DownloadDataResult ddr, CommonSeriesData commonSeries)
        {
            ddr.CommonSeriesData.Add(commonSeries);
        }

        [Transaction]
        public static void AddCommonOwnershipList(this DownloadDataResult ddr, List<CommonOwnershipData> commonOwnershipList)
        {
            ddr.CommonOwnershipData.AddRange(commonOwnershipList);
        }

        [Transaction]
        public static void AddCommonOwnership(this DownloadDataResult ddr, CommonOwnershipData commonOwnership)
        {
            ddr.CommonOwnershipData.Add(commonOwnership);
        }

        [Transaction]
        public static void AddPreferredConvertibleSeriesList(this DownloadDataResult ddr, List<PreferredConvertibleSeriesData> preferredConvertibleSeriesList)
        {
            ddr.PreferredConvertibleSeriesData.AddRange(preferredConvertibleSeriesList);
        }

        [Transaction]
        public static void AddPreferredConvertibleSeries(this DownloadDataResult ddr, PreferredConvertibleSeriesData preferredConvertibleSeries)
        {
            ddr.PreferredConvertibleSeriesData.Add(preferredConvertibleSeries);
        }

        [Transaction]
        public static void AddPreferredNonConvertibleSeriesList(this DownloadDataResult ddr, List<PreferredNonConvertibleSeriesData> preferredNonConvertibleSeriesList)
        {
            ddr.PreferredNonConvertibleSeriesData.AddRange(preferredNonConvertibleSeriesList);
        }

        [Transaction]
        public static void AddPreferredNonConvertibleSeries(this DownloadDataResult ddr, PreferredNonConvertibleSeriesData preferredNonConvertibleSeries)
        {
            ddr.PreferredNonConvertibleSeriesData.Add(preferredNonConvertibleSeries);
        }

        [Transaction]
        public static void AddPreferredOwnershipList(this DownloadDataResult ddr, List<PreferredOwnershipData> preferredOwnershipList)
        {
            ddr.PreferredOwnershipData.AddRange(preferredOwnershipList);
        }

        [Transaction]
        public static void AddPreferredOwnershipSeries(this DownloadDataResult ddr, PreferredOwnershipData preferredOwnership)
        {
            ddr.PreferredOwnershipData.Add(preferredOwnership);
        }

        [Transaction]
        public static void AddOptionPlanSeriesList(this DownloadDataResult ddr, List<OptionPlanSeriesData> optionPlanSeriesList)
        {
            ddr.OptionPlanSeriesData.AddRange(optionPlanSeriesList);
        }

        [Transaction]
        public static void AddOptionPlanSeries(this DownloadDataResult ddr, OptionPlanSeriesData optionPlanSeries)
        {
            ddr.OptionPlanSeriesData.Add(optionPlanSeries);
        }

        [Transaction]
        public static void AddOptionPlanOwnershipList(this DownloadDataResult ddr, List<OptionPlanOwnershipData> optionPlanOwnershipList)
        {
            ddr.OptionPlanOwnershipData.AddRange(optionPlanOwnershipList);
        }

        [Transaction]
        public static void AddOptionPlanOwnership(this DownloadDataResult ddr, OptionPlanOwnershipData optionPlanOwnership)
        {
            ddr.OptionPlanOwnershipData.Add(optionPlanOwnership);
        }

        [Transaction]
        public static void AddOptionPlanExerciseList(this DownloadDataResult ddr, List<OptionPlanExerciseData> optionPlanExerciseList)
        {
            ddr.OptionPlanExerciseData.AddRange(optionPlanExerciseList);
        }

        [Transaction]
        public static void AddOptionPlanExercise(this DownloadDataResult ddr, OptionPlanExerciseData optionPlanExercise)
        {
            ddr.OptionPlanExerciseData.Add(optionPlanExercise);
        }

        [Transaction]
        public static void AddWarrantPlanSeriesList(this DownloadDataResult ddr, List<WarrantPlanSeriesData> warrantPlanSeriesList)
        {
            ddr.WarrantPlanSeriesData.AddRange(warrantPlanSeriesList);
        }

        [Transaction]
        public static void AddWarrantPlanSeries(this DownloadDataResult ddr, WarrantPlanSeriesData warrantPlanSeries)
        {
            ddr.WarrantPlanSeriesData.Add(warrantPlanSeries);
        }

        [Transaction]
        public static void AddWarrantPlanOwnershipList(this DownloadDataResult ddr, List<WarrantPlanOwnershipData> warrantPlanOwnershipList)
        {
            ddr.WarrantPlanOwnershipData.AddRange(warrantPlanOwnershipList);
        }

        [Transaction]
        public static void AddWarrantPlanOwnership(this DownloadDataResult ddr, WarrantPlanOwnershipData warrantPlanOwnership)
        {
            ddr.WarrantPlanOwnershipData.Add(warrantPlanOwnership);
        }

        [Transaction]
        public static void AddWarrantPlanExerciseList(this DownloadDataResult ddr, List<WarrantPlanExerciseData> warrantPlanExerciseList)
        {
            ddr.WarrantPlanExerciseData.AddRange(warrantPlanExerciseList);
        }

        [Transaction]
        public static void AddWarrantPlanExercise(this DownloadDataResult ddr, WarrantPlanExerciseData warrantPlanExercise)
        {
            ddr.WarrantPlanExerciseData.Add(warrantPlanExercise);
        }

        [Transaction]
        public static void AddvestingScheduleList(this DownloadDataResult ddr, List<VestingScheduleObjectData> vestingScheduleList)
        {
            ddr.VestingScheduleObjectData.AddRange(vestingScheduleList);
        }

        [Transaction]
        public static void AddVestingSchedule(this DownloadDataResult ddr, VestingScheduleObjectData vestingSchedule)
        {
            ddr.VestingScheduleObjectData.Add(vestingSchedule);
        }
    }
}
