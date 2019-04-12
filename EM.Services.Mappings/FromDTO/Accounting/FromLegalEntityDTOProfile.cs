using System.Collections.Generic;
using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// LegalEntityDTO to LegalEntity
    /// </summary>
    public class FromLegalEntityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<LegalEntityDTO, LegalEntity>();
        }
    }
}