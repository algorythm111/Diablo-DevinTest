using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromTransferDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferDataDTO, TransferData>();
        }
    }
}
