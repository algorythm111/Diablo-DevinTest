using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Users;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// EquityHolder to ProxyEquityHolderDTO
    /// </summary>
    public class ToProxyEquityHolderDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolder, ProxyEquityHolderDTO>();
        }
    }
}