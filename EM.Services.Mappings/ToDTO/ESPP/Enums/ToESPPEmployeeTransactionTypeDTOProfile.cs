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
    /// ESPPEmployeeTransactionType to string
    /// </summary>
    public class ToESPPEmployeeTransactionTypeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEmployeeTransactionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}