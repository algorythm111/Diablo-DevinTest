using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// EmployeeAwardAccountingMethod to string
    /// </summary>
    public class ToEmployeeAwardAccountingMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EmployeeAwardAccountingMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}