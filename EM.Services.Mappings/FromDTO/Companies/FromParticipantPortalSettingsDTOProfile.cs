using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Companies
{
    public class FromParticipantPortalSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantPortalSettingsDTO, ParticipantPortalSettings>();
        }
    }
}
