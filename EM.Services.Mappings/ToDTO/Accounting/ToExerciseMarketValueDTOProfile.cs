using System.Collections.Generic;
using AutoMapper;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.DTO.Accounting.RechargeDetails;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// ExerciseMarketValue to ExerciseMarketValuesDTO
    /// </summary>
    public class ToExerciseMarketValueDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExerciseMarketValue, ExerciseMarketValueDTO>();
        }
    }
}