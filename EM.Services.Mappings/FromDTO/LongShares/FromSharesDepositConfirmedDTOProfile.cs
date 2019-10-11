using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// SharesDepositConfirmedDTO to SharesDepositConfirmed
    /// </summary>
    public class FromSharesDepositConfirmedDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SharesDepositConfirmedDTO, SharesDepositConfirmed>();
        }
    }
}

