using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// EquityHolderInfo to EquityHolderInfoDTO
    /// </summary>
    public class ToEquityHolderInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderInfo, EquityHolderInfoDTO>();
        }
    }

    /// <summary>
    /// UserCodes to UserCodesDTO
    /// </summary>
    public class ToUserCodesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserCodes, UserCodesDTO>();
        }
    }

    /// <summary>
    /// EquityHolderBrokerData to EquityHolderBrokerDataDTO
    /// </summary>
    public class ToEquityHolderBrokerDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderBrokerData, EquityHolderBrokerDataDTO>();
        }
    }
}