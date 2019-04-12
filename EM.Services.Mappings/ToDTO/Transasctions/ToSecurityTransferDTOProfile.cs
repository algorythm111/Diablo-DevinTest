using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// SecurityTransfer to SecurityTransferDTO
    /// </summary>
    public class ToSecurityTransferDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityTransfer, SecurityTransferDTO>();
        }
    }
}