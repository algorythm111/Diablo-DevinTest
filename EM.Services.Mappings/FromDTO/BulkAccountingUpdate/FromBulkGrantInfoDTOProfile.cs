using AutoMapper;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    /// <summary>
    /// BulkGrantInfo to BulkGrantInfoDTO
    /// </summary>
    public class FromBulkGrantInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkGrantInfoDTO, BulkGrantInfo>();
        }
    }
}
