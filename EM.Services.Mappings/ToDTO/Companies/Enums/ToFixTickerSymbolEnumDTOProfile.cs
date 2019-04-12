using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Companies.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Companies.Enums
{
    /// <summary>
    /// FixTickerSymbol to string
    /// </summary>
    public class ToFixTickerSymbolEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FixTickerSymbol, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}