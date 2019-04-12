using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// Mapping for EquityHolderBulkUpdate to EquityHolderBulkUpdateDTO
    /// </summary>
    public class ToEquityHolderBulkUpdateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderBulkUpdate, EquityHolderBulkUpdateDTO>();
        }
    }
}