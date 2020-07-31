using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPSaleRestrictionDTO to ESPPSaleRestriction
    /// </summary>
    public class FromESPPSaleRestrictionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPSaleRestrictionDTO, ESPPSaleRestriction>();
        }
    }
}
