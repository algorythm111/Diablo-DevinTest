using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    public class FromESPPUploadStatusDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPUploadStatusDTO, ESPPUploadStatus>();
        }
    }
}