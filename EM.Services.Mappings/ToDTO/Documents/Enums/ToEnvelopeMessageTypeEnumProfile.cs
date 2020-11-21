using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Documents.Enums
{
    /// <summary>
    /// /// EnvelopeMessageType to string
    /// /// </summary>
    public class ToEnvelopeMessageTypeEnumProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EnvelopeMessageType, string>().ConvertUsing(x => Enum.GetName(typeof(EnvelopeMessageType), (EnvelopeMessageType)x));
        }
    }
}
