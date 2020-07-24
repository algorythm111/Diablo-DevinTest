using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class RestrictedAwardRepurchaseDTO
    {
        public decimal Id { get; set; }
        public decimal RsAwardId { get; set; }
        public DateTime? AsOfDate { get; set; }
        public DateTime? RepurchaseDate { get; set; }
        public decimal? SharesRepurchased { get; set; }
        public DateTime? VestDate { get; set; }
        public decimal? RepurchasePrice { get; set; }
    }
}
