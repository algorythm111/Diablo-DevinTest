using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class BrokerDataDTO
    {
        public BrokerDataDTO()
        {
            BrokerCodes = new List<GeneralCodesDTO>();
        }
        public List<GeneralCodesDTO> BrokerCodes { get; set; }
    }
}