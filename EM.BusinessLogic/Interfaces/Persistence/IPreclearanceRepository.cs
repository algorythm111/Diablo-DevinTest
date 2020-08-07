using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IPreclearanceRepository
    {
        IGetPreclearanceSharesForSaleResult GetPreclearanceSharesForSale(int companyId, int roleId, int equityHolderId);
        IGetPreclearanceStockOptionsForSaleResult GetPreclearanceStockOptionsForSale(int companyId, int equityHolderId);
    }
}
