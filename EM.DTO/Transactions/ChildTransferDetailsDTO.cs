using EM.DTO.Awards;
using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Transactions
{
    public class ChildTransferDetailsDTO
    {
        public int Id { get; set; }
        public string AwardNumber { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public int CompanyId { get; set; }
        public List<VestingScheduleDTO> SharesVestingSchedules { get; set; }
        public List<VestingScheduleDTO> DEUVestingSchedules { get; set; }
    }
}
