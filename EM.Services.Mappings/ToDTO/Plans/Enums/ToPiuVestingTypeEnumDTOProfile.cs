using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    public class ToPiuVestingTypeEnumDTOProfile : Profile
    {
        public ToPiuVestingTypeEnumDTOProfile()
        {
            Mapper.CreateMap<PiuVestingType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}
