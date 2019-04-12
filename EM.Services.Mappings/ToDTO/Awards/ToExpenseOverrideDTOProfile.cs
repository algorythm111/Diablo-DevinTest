using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ExpenseOverride to ExpenseOverrideDTO
    /// </summary>
    public class ToExpenseOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExpenseOverride, ExpenseOverrideDTO>();
        }
    }
}