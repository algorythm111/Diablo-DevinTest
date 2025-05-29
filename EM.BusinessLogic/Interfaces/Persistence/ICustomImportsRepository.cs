using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.CustomImport;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICustomImportsRepository
    {
        Task<List<MappingField>> GetMappingFieldsAsync(int companyId, decimal fileTypeId);
        Task<List<FileType>> GetFileTypes();
        Task<ISaveResult> SaveLayout(CustomImportLayout customImportLayout, int companyId, int userId, bool overwrite);
        Task<ISaveResult> Import(int companyId, int userId, ConnectorCompanyProfile connector, CustomImportFile customImportFile);
        Task<List<CustomImportLayoutDescriptor>> GetCustomImportLayoutsAsync(int companyId);
        Task<CustomImportLayout> GetCustomImportLayoutAsync(int cImpLayoutId);
        Task<ISaveResult> DeleteCustomImportLayoutAsync(int cImpLayoutId, int companyId);
        Task<ValidateCustomImportLayoutResult> ValidateCustomImportLayoutAsync(CustomImportLayout customImportLayout);
        Task<ISaveResult> UpdateConnectorCompanyFileNameAsync(int companyId, int userId, int connectorCompanyFileId, string fileNameTemplate);
        Task<List<CustomImportLayoutHistoryDTO>> GetCustomImportLayoutHistory(int connectorCompanyFileId, int companyId);
        Task<decimal?> GetConnectorIdByConnectorCompanyFileId(int connectorCompanyFileId);
    }
}
