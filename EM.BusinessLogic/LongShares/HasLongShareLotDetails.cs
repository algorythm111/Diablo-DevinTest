using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class HasLongShareLotDetails
    {
        public decimal LOTID { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? RSTAXABLEEVENTID { get; set; }
        public decimal? EXERCISEID { get; set; }
        public decimal? COMPANYID { get; set; }
        public string ACQUISITIONSOURCE { get; set; }
        public decimal? EMPLOYEETRANSACTIONID { get; set; }

        public bool HasLongSharesLots { get; set; }
        public bool HasCreatedLongSharesLots { get; set; }
    }
}
