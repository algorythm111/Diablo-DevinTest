using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Documents.Enums
{
    /// <summary>
    /// /// EnvelopeEventType to string
    /// /// </summary>
    public class ToEnvelopeEventTypeEnumProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EnvelopeEventType, string>().ConvertUsing(x => Enum.GetName(typeof(EnvelopeEventType), (EnvelopeEventType)x));
        }
    }
}
