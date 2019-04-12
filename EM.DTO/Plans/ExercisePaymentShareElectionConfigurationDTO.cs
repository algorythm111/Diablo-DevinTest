using System.Collections.Generic;

namespace EM.DTO.Plans
{
    public class ExercisePaymentShareElectionConfigurationDTO
    {
        public string AwardType { get; set; } // enum
        public List<string> AllowedGrantPaymentMethods { get; set; } // enum
        public List<string> AllowedTaxPaymentMethods { get; set; } // enum
        public List<string> AllowedShareElectionMethods { get; set; } // enum

        public ExercisePaymentShareElectionConfigurationDTO()
        {
            AllowedGrantPaymentMethods = new List<string>();
            AllowedTaxPaymentMethods = new List<string>();
            AllowedShareElectionMethods = new List<string>();
        }
    }
}
