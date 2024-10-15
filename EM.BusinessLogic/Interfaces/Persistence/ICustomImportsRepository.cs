using EM.BusinessLogic.CustomImport;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICustomImportsRepository
    {
        Task<List<MappingField>> GetMappingFieldsAsync(decimal fileTypeId);
        Task<List<FileType>> GetFileTypes();
    }
}
