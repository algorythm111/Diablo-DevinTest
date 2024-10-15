using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.EquityHolderAttribute
{
    public class ToEquityHolderAttributeMappingHistoryDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderAttributeHistoryResult, EquityHolderAttributeHistoryDto>()
                .ForMember(dest => dest.ValueType, src => src.MapFrom(opt => opt.ValueType));
        }
    }
}
