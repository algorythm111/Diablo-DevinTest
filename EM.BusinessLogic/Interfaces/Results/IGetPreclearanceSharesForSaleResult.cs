using EM.BusinessLogic.Preclearance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface IGetPreclearanceSharesForSaleResult
    {
        IEnumerable<PreclearanceLot> Shares { get; set; }
        string ErrorMessage { get; set; }
    }
}
