using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// Warrant DTO to Warrant
    /// </summary>
    public class FromWarrantDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<WarrantDTO, Warrant>()
                .ForMember(dest => dest.WarrantStatus, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapWarrantStatus(x.WarrantStatus)));
        }
    }
}