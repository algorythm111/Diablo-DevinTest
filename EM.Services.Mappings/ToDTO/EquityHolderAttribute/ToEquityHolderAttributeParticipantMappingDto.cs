using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    public class ToEquityHolderAttributeParticipantMappingDto : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderAttributeEquityHolderMappingResult, EquityHolderAttributeParticipantMappingGetDto>();
        }
    }
}