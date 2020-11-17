using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

namespace EM.Services.Mappings.FromDTO.Companies
{
    public class FromDecimalizationSettingsDTOProfile : Profile
    {
        public FromDecimalizationSettingsDTOProfile()
        {
            Mapper.CreateMap<DecimalizationSettingsDTO, DecimalizationSettings>();
        }
    }
}
