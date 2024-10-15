using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToSubmitBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        ///  automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SubmitBatchOptions, SubmitBatchOptionsDTO>();
        }
    }
}


