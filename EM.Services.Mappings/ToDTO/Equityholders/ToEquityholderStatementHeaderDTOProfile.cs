using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// automapper for equityholder statement header
    /// </summary>
    public class ToEquityholderStatementHeaderDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityholderStatementHeader, EquityholderStatementHeaderDTO>();
        }
    }
}