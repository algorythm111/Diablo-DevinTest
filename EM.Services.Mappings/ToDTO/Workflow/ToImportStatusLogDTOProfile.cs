using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// ImportRunLog to ImportRunLogDTO
    /// </summary>
    public class ToImportStatusDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ImportStatusQueryLog, ImportStatusLogDTO>();
                //.ForMember(dest => dest.ErrorTypes, opt => opt.MapFrom(src => src.IsConnectorFile ? string.Join(", ", src.ErrorTypeList) : src.ErrorTypes));
        }
    }
}