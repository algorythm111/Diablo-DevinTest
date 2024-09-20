using EM.DTO.Logi;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Composer.Interfaces
{
    public interface ILogiAPIComposerService
    {
        Task<LogiAPIResponseDTO<ComposerByName>> GetLogiComposerByName(string name, string adminToken);
    }
}
