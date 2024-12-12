using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ChildTransferDetailsDTO to ChildTransferDetails
    /// </summary>
    public class FromChildTransferDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ChildTransferDetailsDTO, ChildTransferDetails>();
        }
    }
}

