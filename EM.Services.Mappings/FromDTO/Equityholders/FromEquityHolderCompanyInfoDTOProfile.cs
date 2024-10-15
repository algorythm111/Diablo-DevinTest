using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// EquityHolderCompanyInfoDTO to EquityHolderCompanyInfo
    /// </summary>
    public class FromEquityHolderCompanyInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderCompanyInfoDTO, EquityHolderCompanyInfo>()
                .ForMember(dest => dest.Status, src => src.ResolveUsing(x => ReverseEquityHolderEnumMapping.MapEquityHolderStatus(x.Status)))
                .ForMember(dest => dest.Relationship, src => src.ResolveUsing(x => ReverseEquityHolderEnumMapping.MapEquityHolderRelationship(x.Relationship)))
                .IgnoreAllNonExisting();
        }
    }
}