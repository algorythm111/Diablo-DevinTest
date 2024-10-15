using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// EquityholderDTO to Equityholder
    /// </summary>
    public class FromEquityholderDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderDTO, EquityHolder>()
                .Ignore(src => src.CompanyId)
                .IgnoreAllNonExisting();
        }
    }
}