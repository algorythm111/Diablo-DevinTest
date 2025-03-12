using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate;
using EM.Entities.Helpers;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.GrantInfoOverride;
using EM.DTO.BulkAccountingUpdate.Override.GrantInfoOverride;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// BulkGrantInfo to BulkGrantInfoDTO
    /// </summary>
    public class ToBulkGrantInfoDTOProfile : Profile
    {
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkGrantInfo, BulkGrantInfoDTO>();
        }
    }
}