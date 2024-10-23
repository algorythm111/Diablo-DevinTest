using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// CompanyExtendedShallow to CompanyExtendedShallowDTO
    /// </summary>
    public class ToCompanyExtendedShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyExtendedShallow, CompanyExtendedShallowDTO>().IgnoreAllNonExisting();
        }
    }
}