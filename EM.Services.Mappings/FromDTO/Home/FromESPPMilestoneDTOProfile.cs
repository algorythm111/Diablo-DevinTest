using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Home;
using EM.DTO.Home;

namespace EM.Services.Mappings.FromDTO.Home
{  
    /// <summary>
   /// 
   /// </summary>
    public class FromESPPMilestoneDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPMilestoneDTO, ESPPMilestone>();
        }
}
}