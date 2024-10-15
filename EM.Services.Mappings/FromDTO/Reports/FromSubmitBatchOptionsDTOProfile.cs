using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromSubmitBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        ///  automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SubmitBatchOptionsDTO, SubmitBatchOptions>();
        }
    }
}