using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Brokers
{
    /// <summary>
    /// 
    /// </summary>
    public class FromCompanyBrokerSettingsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerSettingsDTO, CompanyBrokerSettings>().IgnoreAllNonExisting();
        }
    }
}