using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="CarveOutAllocation"/> to <see cref="CarveOutAllocationDTO"/> 
    /// </summary>
    public class ToCarveOutAllocationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CarveOutAllocation, CarveOutAllocationDTO>();
        }
    }
}
