using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class RestrictedAwardRepurchaseDTO
    {
        public decimal ID { get; set; }
        public decimal RSAWARDID { get; set; }
        public DateTime? ASOFDATE { get; set; }
        public DateTime? REPURCHASEDATE { get; set; }
        public decimal? SHARESREPURCHASED { get; set; }
    }
}
