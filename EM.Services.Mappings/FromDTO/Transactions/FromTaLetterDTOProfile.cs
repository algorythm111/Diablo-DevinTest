using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    public class FromTaLetterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaLetterDTO, TaLetter>();
        }
    }
}