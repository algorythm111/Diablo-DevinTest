using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class ToCompanyTransactionFeesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerFees, CompanyBrokerFeesDTO>();
        }
    }
    
}