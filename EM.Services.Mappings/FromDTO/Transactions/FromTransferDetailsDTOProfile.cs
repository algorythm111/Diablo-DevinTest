using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// TransferDetailsDTO to TransferDetails
    /// </summary>
    public class FromTransferDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferDetailsDTO, TransferDetails>();
        }
    }
}
