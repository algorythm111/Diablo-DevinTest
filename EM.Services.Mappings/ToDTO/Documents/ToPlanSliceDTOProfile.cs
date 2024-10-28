using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// <see cref="PlanSlice"/> to <see cref="PlanSliceDTO"/>
    /// </summary>
    public class ToPlanSliceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PlanSlice, PlanSliceDTO>();
        }
    }
}
