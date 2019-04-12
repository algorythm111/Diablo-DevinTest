using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public static class DownloadDataResultExtensions
    {
        public static void AddInvestorList(this DownloadDataResult ddr, List<InvestorDataObject> investorList)
        {
            ddr.InvestorDataObjects.AddRange(investorList);
        }

        public static void AddInvestor(this DownloadDataResult ddr, InvestorDataObject investor)
        {
            ddr.InvestorDataObjects.Add(investor);
        }

        public static void AddCommonSeriesList(this DownloadDataResult ddr, List<CommonSeriesData> commonSeriesList)
        {
            ddr.CommonSeriesData.AddRange(commonSeriesList);
        }

        public static void AddCommonSeries(this DownloadDataResult ddr, CommonSeriesData commonSeries)
        {
            ddr.CommonSeriesData.Add(commonSeries);
        }

        public static void AddCommonOwnershipList(this DownloadDataResult ddr, List<CommonOwnershipData> commonOwnershipList)
        {
            ddr.CommonOwnershipData.AddRange(commonOwnershipList);
        }

        public static void AddCommonOwnership(this DownloadDataResult ddr, CommonOwnershipData commonOwnership)
        {
            ddr.CommonOwnershipData.Add(commonOwnership);
        }

        public static void AddPreferredConvertibleSeriesList(this DownloadDataResult ddr, List<PreferredConvertibleSeriesData> preferredConvertibleSeriesList)
        {
            ddr.PreferredConvertibleSeriesData.AddRange(preferredConvertibleSeriesList);
        }

        public static void AddPreferredConvertibleSeries(this DownloadDataResult ddr, PreferredConvertibleSeriesData preferredConvertibleSeries)
        {
            ddr.PreferredConvertibleSeriesData.Add(preferredConvertibleSeries);
        }

        public static void AddPreferredNonConvertibleSeriesList(this DownloadDataResult ddr, List<PreferredNonConvertibleSeriesData> preferredNonConvertibleSeriesList)
        {
            ddr.PreferredNonConvertibleSeriesData.AddRange(preferredNonConvertibleSeriesList);
        }

        public static void AddPreferredNonConvertibleSeries(this DownloadDataResult ddr, PreferredNonConvertibleSeriesData preferredNonConvertibleSeries)
        {
            ddr.PreferredNonConvertibleSeriesData.Add(preferredNonConvertibleSeries);
        }

        public static void AddPreferredOwnershipList(this DownloadDataResult ddr, List<PreferredOwnershipData> preferredOwnershipList)
        {
            ddr.PreferredOwnershipData.AddRange(preferredOwnershipList);
        }

        public static void AddPreferredOwnershipSeries(this DownloadDataResult ddr, PreferredOwnershipData preferredOwnership)
        {
            ddr.PreferredOwnershipData.Add(preferredOwnership);
        }

        public static void AddOptionPlanSeriesList(this DownloadDataResult ddr, List<OptionPlanSeriesData> optionPlanSeriesList)
        {
            ddr.OptionPlanSeriesData.AddRange(optionPlanSeriesList);
        }

        public static void AddOptionPlanSeries(this DownloadDataResult ddr, OptionPlanSeriesData optionPlanSeries)
        {
            ddr.OptionPlanSeriesData.Add(optionPlanSeries);
        }

        public static void AddOptionPlanOwnershipList(this DownloadDataResult ddr, List<OptionPlanOwnershipData> optionPlanOwnershipList)
        {
            ddr.OptionPlanOwnershipData.AddRange(optionPlanOwnershipList);
        }

        public static void AddOptionPlanOwnership(this DownloadDataResult ddr, OptionPlanOwnershipData optionPlanOwnership)
        {
            ddr.OptionPlanOwnershipData.Add(optionPlanOwnership);
        }

        public static void AddOptionPlanExerciseList(this DownloadDataResult ddr, List<OptionPlanExerciseData> optionPlanExerciseList)
        {
            ddr.OptionPlanExerciseData.AddRange(optionPlanExerciseList);
        }

        public static void AddOptionPlanExercise(this DownloadDataResult ddr, OptionPlanExerciseData optionPlanExercise)
        {
            ddr.OptionPlanExerciseData.Add(optionPlanExercise);
        }

        public static void AddWarrantPlanSeriesList(this DownloadDataResult ddr, List<WarrantPlanSeriesData> warrantPlanSeriesList)
        {
            ddr.WarrantPlanSeriesData.AddRange(warrantPlanSeriesList);
        }

        public static void AddWarrantPlanSeries(this DownloadDataResult ddr, WarrantPlanSeriesData warrantPlanSeries)
        {
            ddr.WarrantPlanSeriesData.Add(warrantPlanSeries);
        }

        public static void AddWarrantPlanOwnershipList(this DownloadDataResult ddr, List<WarrantPlanOwnershipData> warrantPlanOwnershipList)
        {
            ddr.WarrantPlanOwnershipData.AddRange(warrantPlanOwnershipList);
        }

        public static void AddWarrantPlanOwnership(this DownloadDataResult ddr, WarrantPlanOwnershipData warrantPlanOwnership)
        {
            ddr.WarrantPlanOwnershipData.Add(warrantPlanOwnership);
        }

        public static void AddWarrantPlanExerciseList(this DownloadDataResult ddr, List<WarrantPlanExerciseData> warrantPlanExerciseList)
        {
            ddr.WarrantPlanExerciseData.AddRange(warrantPlanExerciseList);
        }

        public static void AddWarrantPlanExercise(this DownloadDataResult ddr, WarrantPlanExerciseData warrantPlanExercise)
        {
            ddr.WarrantPlanExerciseData.Add(warrantPlanExercise);
        }

        public static void AddvestingScheduleList(this DownloadDataResult ddr, List<VestingScheduleObjectData> vestingScheduleList)
        {
            ddr.VestingScheduleObjectData.AddRange(vestingScheduleList);
        }

        public static void AddVestingSchedule(this DownloadDataResult ddr, VestingScheduleObjectData vestingSchedule)
        {
            ddr.VestingScheduleObjectData.Add(vestingSchedule);
        }
    }
}
