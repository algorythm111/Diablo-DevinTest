using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// SharesDepositConfirmedDTO to SharesDepositConfirmed
    /// </summary>
    public class FromDepositDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DepositDTO, Deposit>();
        }
    }
}
