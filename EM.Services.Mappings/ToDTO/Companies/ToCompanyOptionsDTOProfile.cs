using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToCompanyOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyOptions, CompanyOptionsDTO>().IgnoreAllNonExisting();
        }
    }
}