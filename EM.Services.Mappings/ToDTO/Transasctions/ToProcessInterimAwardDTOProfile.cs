using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// ProcessInterimAward to ProcessInterimAwardDTO
    /// </summary>
    public class ToProcessInterimAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessInterimAward, ProcessInterimAwardDTO>();
        }
    }
}