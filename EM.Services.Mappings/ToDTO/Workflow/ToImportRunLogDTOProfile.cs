using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ImportRunLog, ImportRunLogDTO>();
        }
    }
}