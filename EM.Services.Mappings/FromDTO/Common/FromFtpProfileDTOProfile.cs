using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Common;
using EM.DTO.Common;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// Automapper configuration for FtpProfile
    /// </summary>
    public class FromFtpProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FtpProfileDTO, FtpProfile>();
        }
    }
}