using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Companies
{
    public class FixSettingsDTO
    {
        public string FixTickerSymbol { get; set; }
        public string ParticipantTaxLocation { get; set; }
        public bool AutomaticDBIApprovalFlag { get; set; }
    }
}
