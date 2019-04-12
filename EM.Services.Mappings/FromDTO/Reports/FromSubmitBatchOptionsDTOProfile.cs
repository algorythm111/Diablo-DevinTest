using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromSubmitBatchOptionsDTOProfile : Profile
    {
        /// <summary>
        ///  automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SubmitBatchOptionsDTO, SubmitBatchOptions>();
        }
    }
}