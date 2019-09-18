using AutoMapper;
using EM.BusinessLogic.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLotSaleSubmittedResponse : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LotSaleSubmittedResult, LotSaleSubmittedResponse>();
        }
    }
}
