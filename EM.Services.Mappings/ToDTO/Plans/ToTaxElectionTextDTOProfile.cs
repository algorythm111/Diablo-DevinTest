using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// TaxElectionText to TaxElectionTextDTO
    /// </summary>
    public class ToTaxElectionTextDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxElectionText, TaxElectionTextDTO>();
        }
    }
}