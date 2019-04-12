using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Securities
{
    public class BlackoutAssignmentDTO
    {
        public bool AllEquityHolders { get; set; }
        public bool NamedExecutives { get; set; }
        public bool Officers { get; set; }
        public bool Insiders { get; set; }
        public bool Section16Insiders { get; set; }
        public bool Directors { get; set; }
        public bool TenPercentShareholders { get; set; }
    }
}
