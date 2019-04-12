using System.Collections.Generic;
using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// LegalEntity to LegalEntityDTO
    /// </summary>
    public class ToLegalEntityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<LegalEntity, LegalEntityDTO>();
        }
    }
}