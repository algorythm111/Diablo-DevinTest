using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.DTO.Dividend;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToDividendTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Dividend Transaction to Dividend Transaction DTO
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Dividends.DividendTransaction, DividendTransactionDTO>();
        }
    }
}