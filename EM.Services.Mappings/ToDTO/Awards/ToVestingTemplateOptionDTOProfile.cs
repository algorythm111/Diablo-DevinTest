using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// VestingTemplateOption to VestingTemplateOptionDTO
    /// </summary>
    public class ToVestingTemplateOptionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingTemplateOption, VestingTemplateOptionDTO>();
        }
    }
}