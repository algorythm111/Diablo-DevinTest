using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class PerformanceAwardTempDataDTO
    {
        public PerformanceAwardTempDataDTO()
        {
            GrantTempOptionNums = new List<GrantTempOptionNumDTO>();
            GrantTempPerformanceOptions = new List<GrantTempPerformanceOptionDTO>();
        }

        public List<GrantTempOptionNumDTO> GrantTempOptionNums { get; set; }
        public List<GrantTempPerformanceOptionDTO> GrantTempPerformanceOptions { get; set; }
    }
}