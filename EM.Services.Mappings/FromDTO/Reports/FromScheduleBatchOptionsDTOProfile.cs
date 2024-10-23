using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromScheduleBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        /// automapper configure
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ScheduleBatchOptionsDTO, ScheduleBatchOptions> ();
        }
    }
}