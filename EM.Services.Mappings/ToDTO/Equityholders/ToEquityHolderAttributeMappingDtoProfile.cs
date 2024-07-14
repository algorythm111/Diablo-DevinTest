using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Equityholders;
using EM.DTO.EquityHolderAttribute;
using EM.DTO.Equityholders;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    public class ToEquityHolderAttributeMappingDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderAttributeEquityHolderMappingResult, EquityHolderAttributeParticipantMappingGetDto>();
        }
    }
}