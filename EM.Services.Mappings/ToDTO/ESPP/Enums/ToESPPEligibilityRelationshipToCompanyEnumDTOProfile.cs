using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToESPPEligibilityRelationshipToCompanyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEligibilityRelationshiptoCompany, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}