using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// UserMessage to UserMessageDTO
    /// </summary>
    public class ToUserMessageDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserMessage, UserMessageDTO>().IgnoreAllNonExisting();
        }
    }
}