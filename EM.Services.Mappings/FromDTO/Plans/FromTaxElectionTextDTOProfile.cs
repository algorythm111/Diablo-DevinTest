using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// TaxElectionTextDTO to TaxElectionText
    /// </summary>
    public class FromTaxElectionTextDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxElectionTextDTO, TaxElectionText>();
        }
    }
}