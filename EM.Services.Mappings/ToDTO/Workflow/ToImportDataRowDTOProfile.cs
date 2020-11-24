using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// ImportDataRow to ImportDataRowDTO
    /// </summary>
    public class ToImportDataRowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ImportDataRow, ImportDataRowDTO>();
        }
    }
}