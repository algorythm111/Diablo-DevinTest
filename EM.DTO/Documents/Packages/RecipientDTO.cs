using System.Collections.Generic;

namespace EM.DTO.Documents
{
    public class RecipientDTO
    {
        public string Authentication { get; set; }
        public string DynamicType { get; set; }
        public string Email { get; set; }
        public decimal? EntityId { get; set; }
        public string FirstName { get; set; }
        public decimal? Id { get; set; }
        public string LastName { get; set; }
        public List<LinkDTO> Links { get; set; }
        public ushort RecipientIndex { get; set; }
        public string Role { get; set; }
        public ushort SignOrder { get; set; }
        public string Phone { get; set; }
        public string Type { get; set; }
        public bool IsEquityHolder { get; set; }
        public bool IsOptional { get; set; }

        public RecipientDTO()
        {
            Links = new List<LinkDTO>();
        }
    }
}
