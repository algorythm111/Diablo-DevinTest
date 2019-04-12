using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// Automapper interactive data
    /// </summary>
    public class ToInteractiveDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<InteractiveData, InteractiveDataDTO>().IgnoreAllNonExisting();
        }
    }
}