using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToUtxLotTransactionDtoProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<UtxLotTransaction, UtxLotTransactionDto>();
        }
    }
}
