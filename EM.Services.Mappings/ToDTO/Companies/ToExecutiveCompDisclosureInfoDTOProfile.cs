using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class ToExecutiveCompDisclosureInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExecutiveCompDisclosureInfo, ExecutiveCompDisclosureInfoDTO>();
        }
    }
}