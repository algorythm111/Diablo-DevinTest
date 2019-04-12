using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// 
    /// </summary>
    public class FromGrantPackageResponseDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageResponseDTO, GrantPackageResponse>();
        }
    }
}