using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// ImportRunLog to ImportRunLogDTO
    /// </summary>
    public class ToImportRunLogDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ImportRunLog, ImportRunLogDTO>();
        }
    }
}