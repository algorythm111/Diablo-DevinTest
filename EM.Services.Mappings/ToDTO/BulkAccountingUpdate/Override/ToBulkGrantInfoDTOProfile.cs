using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// BulkGrantInfo to BulkGrantInfoDTO
    /// </summary>
    public class ToBulkGrantInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkGrantInfo, BulkGrantInfoDTO>();
        }
    }
}