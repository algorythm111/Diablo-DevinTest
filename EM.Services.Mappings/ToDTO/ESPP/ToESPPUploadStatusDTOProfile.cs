using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    public class ToESPPUploadStatusDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPUploadStatus, ESPPUploadStatusDTO>();
        }
    }
}