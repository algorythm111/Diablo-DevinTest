using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToScheduleBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        /// automapper configure
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ScheduleBatchOptions, ScheduleBatchOptionsDTO>();
        }
    }
}