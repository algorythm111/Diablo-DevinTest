using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ExpenseOverrideDTO to ExpenseOverride
    /// </summary>
    public class FromExpenseOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExpenseOverrideDTO, ExpenseOverride>();
        }
    }
}