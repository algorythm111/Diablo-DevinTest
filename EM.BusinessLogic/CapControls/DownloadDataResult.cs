using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class DownloadDataResult
    {
        public List<InvestorDataObject> InvestorDataObjects;
        public List<CommonSeriesData> CommonSeriesData;
        public List<CommonOwnershipData> CommonOwnershipData;
        public List<PreferredConvertibleSeriesData> PreferredConvertibleSeriesData;
        public List<PreferredNonConvertibleSeriesData> PreferredNonConvertibleSeriesData;
        public List<PreferredOwnershipData> PreferredOwnershipData;
        public List<OptionPlanSeriesData> OptionPlanSeriesData;
        public List<OptionPlanOwnershipData> OptionPlanOwnershipData;
        public List<OptionPlanExerciseData> OptionPlanExerciseData;
        public List<WarrantPlanSeriesData> WarrantPlanSeriesData;
        public List<WarrantPlanOwnershipData> WarrantPlanOwnershipData;
        public List<WarrantPlanExerciseData> WarrantPlanExerciseData;
        public List<VestingScheduleObjectData> VestingScheduleObjectData;

        public DownloadDataResult()
        {
            InvestorDataObjects = new List<InvestorDataObject>();
            CommonSeriesData = new List<CommonSeriesData>();
            CommonOwnershipData = new List<CommonOwnershipData>();
            PreferredConvertibleSeriesData = new List<PreferredConvertibleSeriesData>();
            PreferredNonConvertibleSeriesData = new List<PreferredNonConvertibleSeriesData>();
            PreferredOwnershipData = new List<PreferredOwnershipData>();
            OptionPlanSeriesData = new List<OptionPlanSeriesData>();
            OptionPlanOwnershipData = new List<OptionPlanOwnershipData>();
            OptionPlanExerciseData = new List<OptionPlanExerciseData>();
            WarrantPlanSeriesData = new List<WarrantPlanSeriesData>();
            WarrantPlanOwnershipData = new List<WarrantPlanOwnershipData>();
            WarrantPlanExerciseData = new List<WarrantPlanExerciseData>();
            VestingScheduleObjectData = new List<VestingScheduleObjectData>();
        }
    }
}
