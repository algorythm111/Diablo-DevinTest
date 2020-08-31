using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Preclearance;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IPreclearanceRepository
    {
        IGetPreclearanceSharesForSaleResult GetPreclearanceSharesForSale(int companyId, int roleId, int equityHolderId);

        IGetPreclearanceStockOptionsForSaleResult GetPreclearanceStockOptionsForSale(int companyId, int equityHolderId);

        Task<ISaveResult> UpdatePreclearanceRequestStatusAsync(UpdatePreclearanceRequestStatus model
            , decimal equityHolderId, decimal companyId);

        Task<ISaveResult> CreatePreclearanceRequestsAsync(CreatePreclearanceRequests model
            , decimal equityHolderId, decimal companyId);

        List<PreclearanceRequest> GetCompanyPreclearanceRequests(int companyId);
        List<PptStockOptionsPreclearanceRequest> GetEquityHolderPreclearanceRequestsForStockOptions(int companyId, int equityHolderId);
        List<PptSharesPreclearanceRequest> GetEquityHolderPreclearanceRequestsForShares(int companyId, int equityHolderId);
        Task<ISaveResult> ProcessPreclearanceRequestAsync(int preclearanceId, ProcessPreclearanceRequestModel model, int companyId);
        PreclearanceRequestAttestationMessage GetPreclearanceRequestAttestationMessage(int companyId);
    }
}
