using System;

namespace EM.DTO.GrantAttribute
{
    public class GrantAttributeGetDto : GrantAttributeCreateDto
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public decimal DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
