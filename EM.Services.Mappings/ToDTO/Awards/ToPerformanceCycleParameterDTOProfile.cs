using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// performanceCycleParameter to performanceCycleParameterPTO
    /// </summary>
    public class ToPerformanceCycleParameterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleParameter, PerformanceCycleParameterDTO>().IgnoreAllNonExisting();
        }
    }
}