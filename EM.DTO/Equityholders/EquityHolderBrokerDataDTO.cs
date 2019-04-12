using System.Collections.Generic;

namespace EM.DTO.Equityholders
{
    public class EquityHolderBrokerDataDTO
    {
        public EquityHolderBrokerDataDTO()
        {
            UserCodes = new List<UserCodesDTO>();
        }
        public List<UserCodesDTO> UserCodes { get; set; }
    }
}