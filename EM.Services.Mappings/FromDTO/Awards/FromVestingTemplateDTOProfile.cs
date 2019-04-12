using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// VestingTemplateDTO to VestingTemplate
    /// </summary>
    public class FromVestingTemplateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<VestingTemplateDTO, VestingTemplate>()
                .IgnoreAllNonExisting();
        }
    }
}