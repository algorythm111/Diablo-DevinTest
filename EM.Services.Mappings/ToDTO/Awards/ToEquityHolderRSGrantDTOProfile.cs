using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// EquityHolderRSGrant to EquityHolderRSGrantDTO
    /// </summary>
    public class ToEquityHolderRSGrantDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderRSGrant, EquityHolderRSGrantDTO>();
        }
    }
}
