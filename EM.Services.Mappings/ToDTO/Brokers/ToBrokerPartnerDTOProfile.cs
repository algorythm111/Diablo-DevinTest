using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    internal class ToBrokerPartnerDTOProfile : Profile
    {

        protected override void Configure()
        {
            Mapper.CreateMap<BrokerPartner, BrokerPartnerDTO>().IgnoreAllNonExisting();
        }
    }
}
