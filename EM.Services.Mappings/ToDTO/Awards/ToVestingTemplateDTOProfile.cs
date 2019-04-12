using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// VestingTemplate to VestingTemplateDTO
    /// </summary>
    public class ToVestingTemplateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<VestingTemplate, VestingTemplateDTO>();
        }
    }
}