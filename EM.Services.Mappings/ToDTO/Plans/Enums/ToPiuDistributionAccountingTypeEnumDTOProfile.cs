using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    public class ToPiuDistributionAccountingTypeEnumDTOProfile : Profile
    {
        public ToPiuDistributionAccountingTypeEnumDTOProfile()
        {
            Mapper.CreateMap<PiuDistributionAccountingType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}
