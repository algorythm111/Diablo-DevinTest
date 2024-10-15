using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Services.Mappings.FromDTO.Transactions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ISODisqualifyingDispositionDTO to ISODisqualifyingDisposition
    /// </summary>
    public class FromISODisqualifyingDispositionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ISODisqualifyingDispositionDTO, ISODisqualifyingDisposition>()
                .ForMember(dest => dest.Source, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapDispositionSource(x.Source)))
                .IgnoreAllNonExisting();
        }
    }
}