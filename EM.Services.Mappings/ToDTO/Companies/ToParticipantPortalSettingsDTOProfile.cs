using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Companies
{
    public class ToParticipantPortalSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantPortalSettings, ParticipantPortalSettingsDTO>();
        }
    }
}
