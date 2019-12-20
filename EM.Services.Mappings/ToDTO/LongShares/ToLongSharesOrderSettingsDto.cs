using AutoMapper;
using EM.BusinessLogic.Orders;
using EM.DTO.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongSharesOrderSettingsDto : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBroker, LongSharesOrderSettingsDto>();
        }
    }
}
