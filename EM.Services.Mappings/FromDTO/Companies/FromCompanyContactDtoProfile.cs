using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Companies
{
    class FromCompanyContactDtoProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyContactDTO, CompanyContact>()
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
                            LastModifiedDate = dto.LastModifiedDate
                        };
                    }
                    else if (dto.ContactInfoId.HasValue && dto.ContactInfoId.Value > 0)
                    {
                        return new ContactInfoCompanyContact()
                        {
                            CompanyId = dto.CompanyId,
                            CompanyName = dto.CompanyName,
                            IsActive = dto.Active,
                            ContactInfoId = dto.ContactInfoId.Value,
                            DistributionGroupIds = dto.DistributionGroupIds,
                            Id = dto.Id,
                            JobTitleId = dto.JobTitleId,
                            LastModifiedDate = dto.LastModifiedDate
                        };
                    }

                    throw new Exception("Company Contact Map Not Configured.");
                });
        }
    }
}
