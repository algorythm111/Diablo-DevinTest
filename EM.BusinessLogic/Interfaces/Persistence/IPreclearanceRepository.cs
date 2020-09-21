using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Preclearance;
using EM.BusinessLogic.Communications;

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

        List<PreclearanceRequestCompany> GetCompanyPreclearanceRequests(int companyId);
        List<PptStockOptionsPreclearanceRequest> GetEquityHolderPreclearanceRequestsForStockOptions(int companyId, int equityHolderId);
        List<PptSharesPreclearanceRequest> GetEquityHolderPreclearanceRequestsForShares(int companyId, int equityHolderId);
        Task<ISaveResult> ProcessPreclearanceRequestAsync(int preclearanceId, ProcessPreclearanceRequestModel model, int companyId);
        Task<ISaveResult> ProcessPreclearanceAttestationRequestAsync(PreclearanceAttestionRequest model, decimal companyId);
        PreclearanceRequestAttestationMessage GetPreclearanceRequestAttestationMessage(int companyId);
        Task<List<PreclearanceRequest>> GetPreclearanceRequestsByGrantIdAsync(int grantId, int equityholderId, int companyId);
        Task<ISaveResult> PreclearanceRequestsCalculateRemaining(PreclearanceRequestsCalculateRemaining model, int equityholderId, int companyId);
        bool PreclearanceFeatureEnabledForParticipant(decimal companyId, decimal? equityholderId = null);
        List<Document> GetPreclearanceAttestationDocumentList(int companyId, string type = "LTIP", string linkedTo = null, string linkDescription = null, string documentName = null, bool notDeleted = true, int? sourceId = null);
    }
}
