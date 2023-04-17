using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class FromCompanyContactDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyContactDTO, CompanyContact>();
        }
    }
}