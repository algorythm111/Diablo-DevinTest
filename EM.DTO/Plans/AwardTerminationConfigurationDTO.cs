using System.Collections.Generic;

namespace EM.DTO.Plans
{
    public class AwardTerminationConfigurationDTO
    {
        public string AwardType { get; set; } // enum
        public List<TerminationConfigurationDTO> TerminationConfigurations { get; set; }

        public AwardTerminationConfigurationDTO()
        {
            TerminationConfigurations = new List<TerminationConfigurationDTO>();
        }
    }
}
