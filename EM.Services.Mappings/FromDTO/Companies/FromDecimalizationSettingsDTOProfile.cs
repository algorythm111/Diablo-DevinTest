using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Companies
{
    public class FromDecimalizationSettingsDTOProfile : Profile
    {
        public FromDecimalizationSettingsDTOProfile()
        {
            Mapper.CreateMap<DecimalizationSettingsDTO, DecimalizationSettings>();
            Mapper.CreateMap<DecimalizationSettingsDTO.RoundingTreatmentValues, DecimalizationSettings.RoundingTreatmentValues>();
        }
    }
}
