using AutoMapper;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.DTO.Accounting.LockDowns;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// LockDown to LockDownDto
    /// </summary>
    public class ToLockDownDtoProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LockDown, LockDownDto>();
        }
    }
}