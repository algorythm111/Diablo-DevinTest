using System;
using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessSelectedRsAwardDTO
    {
        public int Id { get; set; }
        public DateTime EventDate { get; set; }
        public List<int?> DivEquivalentsIds { get; set; }
    }
}