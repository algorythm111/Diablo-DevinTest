using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISeedCapitalRepository
    {
        List<SeedCapital> GetSeedCapital(int companyId);
        Task<List<SeedCapital>> GetSeedCapitalAsync(int companyId, CancellationToken token);
        Task<List<SeedCapital>> GetProposedSeedCapitalAsync(int companyId, CancellationToken token);
        SeedCapital GetSeedCapital(int securityId, int companyId);
        Task<SeedCapital> GetSeedCapitalAsync(int securityId, int companyId, CancellationToken token);
        Task<SeedCapital> GetProposedSeedCapitalAsync(int securityId, int companyId, CancellationToken token);
        SeedCapitalConversion GetSeedCapitalConversion(int id, int companyId);
        Task<SeedCapitalConversion> GetSeedCapitalConversionAsync(int id, int companyId, CancellationToken token);
        SeedCapitalOptions GetSeedCapitalOptions(int companyId);
        Task<SeedCapitalOptions> GetSeedCapitalOptionsAsync(int companyId, CancellationToken token);
        Task<ISaveResult> ReverseSeedCapitalConversionAsync(int seedCapitalIssuanceId, int companyId, CancellationToken token);
        ISaveResult SaveSeedCapital(SeedCapital seedCapital, int userId, int roleId, int equityHolderId);
        Task<ISaveResult> SaveSeedCapitalAsync(SeedCapital seedCapital, int userId, int roleId,
            int equityHolderId, CancellationToken token);
        Task<ISaveResult> SaveSeedCapitalConversionAsync(SeedCapitalConversion conversion, int userId,
            int roleId, int companyId, CancellationToken token);
        ISaveResult ResetSeedCapitalStatus(int companyId, int userId, int seedCapitalId);
        ISaveResult DeleteProposedSeedCapital(int companyId, int seedCapitalId);
        Task<ISaveResult> DeleteProposedSeedCapitalAsync(int companyID, int seedCapitalId);
        ISaveResult ConvertProposedSeedCapital(int companyId, int securityId, int userId, int roleId, int equityHolderId, CancellationToken token = default);
        Task<ISaveResult> ConvertProposedSeedCapitalAsync(int companyId, int securityId, int userId, int roleId, int equityHolderId, CancellationToken token = default);
    }
}