using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO
{
    /// <summary>
    /// EquityHolderLongShare to EquityHolderLongShareDTO
    /// </summary>
    public class ToEquityHolderLongShareDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<LongShare, LongShareDTO>();
        }
    }
}
