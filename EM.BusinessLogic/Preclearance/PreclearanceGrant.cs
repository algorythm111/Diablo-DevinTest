using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PreclearanceGrant
    {
        public int GrantId { get; set; }
        public DateTime GrantDate { get; set; }
        public string GrantNumber { get; set; }
        public string OptionCode { get; set; }
        public double GrantPrice { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal ExerciseableShares { get; set; }
        public bool PreClearanceGrantExist { get; set; }
    }
}
