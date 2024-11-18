using EM.DTO.Companies;
using EM.DTO.Lookup;

namespace EM.DTO.Equityholders
{
    public class EquityHolderBeneficiaryDTO
    {
        public LookupValueDTO Lookup { get; set; } = new LookupValueDTO();
        [MaskAttribute(PropertyName = MaskableProperty.EmailAddress)]
        public CompanyContactDTO Contact { get; set; } = new CompanyContactDTO();
    }
}
