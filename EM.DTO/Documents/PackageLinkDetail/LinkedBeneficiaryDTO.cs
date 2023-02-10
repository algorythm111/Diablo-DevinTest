using EM.DTO.Lookup;

namespace EM.DTO.Documents
{
    public class LinkedBeneficiaryDTO
    {
        public int Id { get; set; }
        public int RecipientId { get; set; }
        public string Type { get; set; }
        public LookupValueDTO LookupValue { get; set; }
    }
}
