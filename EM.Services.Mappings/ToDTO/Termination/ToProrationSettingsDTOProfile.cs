using AutoMapper;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToProrationSettingsDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<ProrationSettings, ProrationSettingsDTO>();
        }
    }
}