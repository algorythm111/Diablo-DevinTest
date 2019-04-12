using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// AwardTempTaxableEventDTO to AwardTempTaxableEvent
    /// </summary>
    public class FromAwardTempTaxableEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempTaxableEventDTO, AwardTempTaxableEvent>();
        }
    }
}