using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Automapper Configuration
    /// </summary>
    public class SecurityPriorDateFmvDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityPriorDateFmv, SecurityPriorDateFmvDTO>();
        }
    }
}
