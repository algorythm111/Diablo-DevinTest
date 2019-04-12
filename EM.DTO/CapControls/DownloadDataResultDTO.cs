using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.CapControls
{
    public class DownloadDataResultDTO
    {
        public List<InvestorDataObjectDTO> InvestorDataObjects;
        public List<CommonSeriesDataDTO> CommonSeriesData;
        public List<CommonOwnershipDataDTO> CommonOwnershipData;
        public List<PreferredConvertibleSeriesDataDTO> PreferredConvertibleSeriesData;
        public List<PreferredNonConvertibleSeriesDataDTO> PreferredNonConvertibleSeriesData;
        public List<PreferredOwnershipDataDTO> PreferredOwnershipData;
        public List<OptionPlanSeriesDataDTO> OptionPlanSeriesData;
        public List<OptionPlanOwnershipDataDTO> OptionPlanOwnershipData;
        public List<OptionPlanExerciseDataDTO> OptionPlanExerciseData;
        public List<WarrantPlanSeriesDataDTO> WarrantPlanSeriesData;
        public List<WarrantPlanOwnershipDataDTO> WarrantPlanOwnershipData;
        public List<WarrantPlanExerciseDataDTO> WarrantPlanExerciseData;
        public List<VestingScheduleObjectDataDTO> VestingScheduleObjectData;
    }
}
