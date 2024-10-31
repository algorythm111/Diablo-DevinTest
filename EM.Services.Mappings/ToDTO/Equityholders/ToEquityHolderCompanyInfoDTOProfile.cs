using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// EquityHolderCompanyInfo to EquityHolderCompanyInfoDTO
    /// </summary>
    public class ToEquityHolderCompanyInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderCompanyInfo, EquityHolderCompanyInfoDTO>();
        }
    }
}