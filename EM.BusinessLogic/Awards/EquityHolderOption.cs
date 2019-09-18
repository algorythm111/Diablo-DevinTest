using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards
{
    public class EquityHolderOption
    {
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public string Type { get; set; }
        public decimal? GrantDateFMV { get; set; }
        public decimal? Price { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal? SharesVested { get; set; }
        public decimal? SharesUnvested { get; set; }
        public decimal? SharesExercised { get; set; }
        public decimal? SharesExercisable { get; set; }
        public decimal? SharesCancelled { get; set; }
        public decimal? SharesOutStanding { get; set; }
    }
}
