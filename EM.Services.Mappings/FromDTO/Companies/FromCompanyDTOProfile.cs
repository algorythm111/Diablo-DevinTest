using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// CompanyDTO to Company
    /// </summary>
    public class FromCompanyDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyDTO, Company>()
                .ForMember(dest => dest.DateFormat, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapDateFormatEnum(x.DateFormat)))
                .IgnoreAllNonExisting();
            //.Ignore(src => src.TransferAuthorityUser);
        }
    }
}