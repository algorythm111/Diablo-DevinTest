using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// EquityHolderBeneficiary to EquityHolderBeneficiaryDTO
    /// </summary>
    public class ToEquityHolderBeneficiaryDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderBeneficiary, EquityHolderBeneficiaryDTO>();
        }
    }
}