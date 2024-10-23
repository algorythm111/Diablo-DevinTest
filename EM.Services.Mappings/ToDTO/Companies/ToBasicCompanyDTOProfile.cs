using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// Company to SimpleCompanyDTO
    /// </summary>
    public class ToBasicCompanyDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Company, BasicCompanyDTO>().IgnoreAllNonExisting();
        }
    }
}