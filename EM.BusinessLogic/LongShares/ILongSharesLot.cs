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
        decimal availableshares { get; set; }
        decimal sharesPending { get; set; }
        decimal sharessold { get; set; }
        decimal sharesSoldOrTransfered { get; set; }
        decimal numberofshares { get; set; }
    }
}
