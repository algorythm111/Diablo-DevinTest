using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// ExerciseTaxItem to ExerciseTaxItemDTO
    /// </summary>
    public class ToExerciseTaxItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExerciseTaxItem, ExerciseTaxItemDTO>();
        }
    }
}