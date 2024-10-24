using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// ForfeiturePercentage to ForfeiturePercentageDTO
    /// </summary>
    public class ToForfeiturePercentageDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeiturePercentage, ForfeiturePercentageDTO>();
        }
    }
}