using EM.DTO.Securities;

namespace EM.DTO.Documents
{
    public class SecurityDetailLinkDTO
    {
        public int EntityId { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
        public SecurityDTO Security { get; set; }
    }
}
