using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// <see cref="SecurityTransactionSlice"/> to <see cref="SecurityTransactionSliceDTO"/>
    /// </summary>
    public class ToSecurityTransactionSliceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityTransactionSlice, SecurityTransactionSliceDTO>();
        }
    }
}
