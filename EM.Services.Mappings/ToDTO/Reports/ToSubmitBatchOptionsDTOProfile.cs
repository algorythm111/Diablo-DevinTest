using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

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
        protected override void Configure()
        {
            Mapper.CreateMap<SubmitBatchOptions, SubmitBatchOptionsDTO>();
        }
    }
}


