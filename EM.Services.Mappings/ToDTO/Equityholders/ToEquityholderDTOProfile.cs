using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// Equityholder to EquityholderDTO
    /// </summary>
    public class ToEquityholderDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolder, EquityHolderDTO>().IgnoreAllNonExisting();
        }
    }
}