using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// <see cref="CompanyContactList"/> to <see cref="CompanyContactListDTO"/>
    /// </summary>
    public class ToCompanyContactListDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyContactList, CompanyContactListDTO>();
        }
    }
}