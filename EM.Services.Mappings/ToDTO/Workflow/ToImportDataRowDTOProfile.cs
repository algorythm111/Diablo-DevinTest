using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ImportDataRow, ImportDataRowDTO>();
        }
    }
}