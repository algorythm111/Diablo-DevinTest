using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

namespace EM.Services.Mappings.ToDTO.Companies
{
    public class ToDecimalizationSettingsDTOProfile : Profile
    {
        public ToDecimalizationSettingsDTOProfile()
        {
            Mapper.CreateMap<DecimalizationSettings, DecimalizationSettingsDTO>();
        }
    }
}
