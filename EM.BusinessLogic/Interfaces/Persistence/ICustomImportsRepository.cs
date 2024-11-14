using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.Interfaces.Results;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICustomImportsRepository
    {
        Task<List<MappingField>> GetMappingFieldsAsync(decimal fileTypeId);
        Task<List<FileType>> GetFileTypes();
        Task<ISaveResult> SaveLayout(CustomImportLayout customImportLayout, int companyId, int userId);
        Task<int> GetConnectorCompanyFileId(int layoutId);
    }
}
