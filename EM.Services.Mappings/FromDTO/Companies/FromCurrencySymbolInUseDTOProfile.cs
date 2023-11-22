using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// <see cref="InUseCurrencySymbolDTO"/> to <see cref="InUseCurrencySymbolDTO"/>
    /// </summary>
    public class FromCurrencySymbolInUseDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InUseCurrencySymbolDTO, InUseCurrencySymbolDTO>();
        }
    }
}
