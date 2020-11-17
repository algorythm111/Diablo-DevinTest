using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// SharesDepositConfirmedResponse to SharesDepositConfirmedResponseDTO
    /// </summary
    public class ToSharesDepositConfirmedResponseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SharesDepositConfirmedResponse, SharesDepositConfirmedResponseDTO>();
        }
    }
}
