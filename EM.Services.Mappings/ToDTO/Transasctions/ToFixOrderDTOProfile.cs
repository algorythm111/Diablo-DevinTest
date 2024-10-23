using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// 
    /// </summary>
    /// <summary>
    /// FixOrder to FixOrderDTO
    /// </summary>
    public class ToFixOrderDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FixOrder, FixOrderDTO>();
        }
    }
}