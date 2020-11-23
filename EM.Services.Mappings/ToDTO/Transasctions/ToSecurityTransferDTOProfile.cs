using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// SecurityTransfer to SecurityTransferDTO
    /// </summary>
    public class ToSecurityTransferDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityTransfer, SecurityTransferDTO>();
        }
    }
}