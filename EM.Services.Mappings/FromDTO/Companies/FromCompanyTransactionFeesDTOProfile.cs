using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class FromCompanyTransactionFeesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerFeesDTO, CompanyBrokerFees>()
                .ForMember(dest => dest.Description, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapFeeDescription(x.Description)));
        }
    }
}