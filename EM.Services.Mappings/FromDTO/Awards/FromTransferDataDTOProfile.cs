using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromTransferDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferDataDTO, TransferData>();
        }
    }
}
