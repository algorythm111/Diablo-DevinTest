using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class ToStandAlonePackageProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<PackageDetailDTO, DistributionPackage>().IgnoreAllNonExisting();
        }
    }
}
