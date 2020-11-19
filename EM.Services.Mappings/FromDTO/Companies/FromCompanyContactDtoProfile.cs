using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Documents.Enums;
using EM.DTO.Companies;
using EM.Utilities;
using System;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Companies
{
    public class FromCompanyContactDtoProfile : Profile
    {
        private LazyEnumLookup<RecipientAuth> _nameLookup = new LazyEnumLookup<RecipientAuth>();

        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyContactDTO, ICompanyContact>()
                .ConstructUsing(dto =>
                {
                    if (dto.EquityHolderId.HasValue && dto.EquityHolderId.Value > 0)
                    {
                        return new EquityHolderCompanyContact()
                        {
                            EquityHolderId = dto.EquityHolderId.Value,
                            CompanyId = dto.CompanyId,
                            DistributionGroupIds = dto.DistributionGroupIds,
                            IsActive = dto.Active,
                            Id = dto.Id,
                            LastModifiedDate = dto.LastModifiedDate,
                            AuthType = _nameLookup.Value[dto.AuthType.ToUpper()]
                        };
                    }
                    else
                    {
                        return new ContactInfoCompanyContact()
                        {
                            CompanyId = dto.CompanyId,
                            CompanyName = dto.CompanyName,
                            IsActive = dto.Active,
                            ContactInfoId = dto.ContactInfoId.GetValueOrDefault(0),
                            DistributionGroupIds = dto.DistributionGroupIds,
                            Id = dto.Id,
                            JobTitleId = dto.JobTitleId,
                            LastModifiedDate = dto.LastModifiedDate,
                            Email = dto.Email,
                            FirstName = dto.FirstName,
                            LastName = dto.LastName,
                            Phone = dto.Phone,
                            AuthType = _nameLookup.Value[dto.AuthType.ToUpper()]
                        };
                    }

                    throw new Exception("Company Contact Map Not Configured.");
                });
        }
    }
}
