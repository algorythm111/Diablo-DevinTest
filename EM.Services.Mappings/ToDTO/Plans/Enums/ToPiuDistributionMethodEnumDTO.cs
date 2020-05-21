using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    public class ToPiuDistributionMethodEnumDTO : Profile
    {
        public ToPiuDistributionMethodEnumDTO()
        {
            Mapper.CreateMap<PiuDistributionMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}
