using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromScheduleBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        /// automapper configure
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ScheduleBatchOptionsDTO, ScheduleBatchOptions> ();
        }
    }
}