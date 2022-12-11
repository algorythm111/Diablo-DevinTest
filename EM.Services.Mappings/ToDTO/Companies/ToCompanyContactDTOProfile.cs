using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// ContactInfoCompanyContact to CompanyContactDTO
    /// </summary>
    public class ToCompanyContactDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ContactInfoCompanyContact, CompanyContactDTO>()
                .IgnoreAllNonExisting()
                .ForMember(x => x.Active, x => x.MapFrom(s => s.IsActive));

            Mapper.CreateMap<EquityHolderCompanyContact, CompanyContactDTO>()
                .IgnoreAllNonExisting()
                .ForMember(x => x.Active, x => x.MapFrom(s => s.IsActive));
        }
    }
}