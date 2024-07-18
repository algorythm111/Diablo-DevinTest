using AutoMapper;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.DTO.EquityHolderAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.EquityHolderAttribute
{
    /// <summary>
    /// This will map participant attribute create dto to participant attribute business object.
    /// </summary>
    public class FromEquityHolderAttributeMappingDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderAttributeMappingDto, EquityHolderAttributeMappingCreate>();
        }
    }
}
