using AutoMapper;
using EM.BusinessLogic.CompanyContacts;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// <see cref="EquityHolderSlice"/> to <see cref="EquityHolderSliceDTO"/>
    /// </summary>
    public class ToEquityHolderSliceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderSlice, EquityHolderSliceDTO>().IgnoreAllNonExisting();
        }
    }
}