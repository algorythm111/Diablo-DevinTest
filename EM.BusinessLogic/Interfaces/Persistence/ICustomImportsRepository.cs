using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.CustomImport.Enums;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICustomImportsRepository
    {
        Task<List<MappingField>> GetMappingFieldsAsync(decimal fileTypeId);
        Task<List<FileType>> GetFileTypes();
        Task<ISaveResult> SaveLayout(CustomImportLayout customImportLayout, int companyId, int userId, bool overwrite);
        Task<int> GetConnectorCompanyFileId(int layoutId);
        Task<ISaveResult> Import(int companyId, int userId, ConnectorCompanyProfile connector, int fileTypeId, int layoutId, byte[] file, ActionType actionType);
        Task<List<CustomImportLayoutDescriptor>> GetCustomImportLayoutsAsync(int companyId);
        Task<CustomImportLayout> GetCustomImportLayoutAsync(int cImpLayoutId);
        Task<ISaveResult> DeleteCustomImportLayoutAsync(int cImpLayoutId,int companyId);
        Task<ValidateCustomImportLayoutResult> ValidateCustomImportLayoutAsync(CustomImportLayout customImportLayout);
    }
}
