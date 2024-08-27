using AutoMapper;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.DTO.Accounting.LockDowns;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// LockDownDto to LockDown
    /// </summary>
    public class FromLockDownDtoProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LockDownDto, LockDown>().IgnoreAllNonExisting();
        }
    }
}