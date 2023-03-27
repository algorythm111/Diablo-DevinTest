using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Companies
{
    public class FromCompanyContactDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyContactDTO, ContactInfoCompanyContact>()
                .ForMember(x => x.IsActive, cfg => cfg.MapFrom(z => z.Active));

            Mapper.CreateMap<CompanyContactDTO, EquityHolderCompanyContact>()
                .ForMember(x => x.IsActive, cfg => cfg.MapFrom(x => x.Active));

            Mapper.CreateMap<CompanyContactDTO, ICompanyContact>()
                .ConstructUsing(dto =>
                {
                    if (dto.EquityHolderId.HasValue && dto.EquityHolderId.Value > 0)
                    {
                        return Mapper.Map<EquityHolderCompanyContact>(dto);
                    }

                    return Mapper.Map<ContactInfoCompanyContact>(dto);
                });
        }
    }
}
