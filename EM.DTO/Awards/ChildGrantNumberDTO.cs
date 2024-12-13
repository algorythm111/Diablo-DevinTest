using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Awards
{
    public class ChildGrantNumberDTO
    {
        public decimal?[] OptionIds { get; set; }
        public decimal?[] AwardIds { get; set; }
    }

    public class ChildGrantResponseDTO
    {
        public decimal? TransactionId { get; set; }
        public List<string> Grantnumber { get; set; }
    }
}
