using AutoMapper;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromProrationSettingsDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<ProrationSettingsDTO, ProrationSettings>();
        }
    }
}