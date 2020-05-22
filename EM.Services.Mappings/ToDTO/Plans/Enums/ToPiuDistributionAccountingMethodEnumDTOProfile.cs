using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    public class ToPiuDistributionAccountingMethodEnumDTOProfile : Profile
    {
        public ToPiuDistributionAccountingMethodEnumDTOProfile()
        {
            Mapper.CreateMap<PiuDistributionAccountingMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}
