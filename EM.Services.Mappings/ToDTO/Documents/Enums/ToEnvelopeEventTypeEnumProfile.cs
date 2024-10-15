using AutoMapper;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;
using System;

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
