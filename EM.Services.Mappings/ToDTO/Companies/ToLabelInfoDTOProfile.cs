using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Companies
{
    public class ToLabelInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<LabelInfo, LabelInfoDTO>().IgnoreAllNonExisting();
        }
    }
}