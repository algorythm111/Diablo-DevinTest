using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public interface ILongSharesLot
    {
        IEnumerable<LotTransaction> transactions { get; set; }
        string status { get; set; }
        public decimal availableshares { get; set; }
        public decimal sharesPending { get; set; }
        public decimal sharessold { get; set; }
        public decimal sharesSoldOrTransfered { get; set; }
        public decimal numberofshares { get; set; }
    }
}
