using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    /// <summary>
    /// FairValueOverrideDeleteDTO to FairValueOverrideDelete
    /// </summary>
    public class FromFairValueOverrideDeleteDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairValueOverrideDeleteDTO, FairValueOverrideDelete>();
        }
    }
}
