using AutoMapper;
using EM.BusinessLogic.Preclearance;
using EM.DTO.Preclearance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Preclearance
{
    /// <summary>
    /// PreclearanceRequest to PreclearanceRequestDTO
    /// </summary>
    public class ToPreclearanceRequestDTO : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PreclearanceRequestCompany, PreclearanceRequestCompanyDTO>();
        }
    }
}
