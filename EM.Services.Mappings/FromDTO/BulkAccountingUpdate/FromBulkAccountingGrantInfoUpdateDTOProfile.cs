using AutoMapper;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate;
using EM.DTO.GrantAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    public class FromBulkGrantInfoUpdateTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkGrantInfoUpdateDTO, BulkGrantInfoToUpdate>();
        }
    }
}
