using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="CarveOutAllocationDTO"/> to <see cref="CarveOutAllocation"/> 
    /// </summary>
    class FromCarveOutAllocationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CarveOutAllocationDTO, CarveOutAllocation>();
        }
    }
}
