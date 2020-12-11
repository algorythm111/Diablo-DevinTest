using AutoMapper;
using EM.BusinessLogic.CapControls.Common;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    public class ToProposedSeriesDTOProfile :Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ProposedSeries, ProposedSeriesDTO>().IgnoreAllNonExisting();
        }
    }
}
