using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToSubmitBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        ///  automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SubmitBatchOptions, SubmitBatchOptionsDTO>();
        }
    }
}


