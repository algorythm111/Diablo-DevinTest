using System;

namespace EM.DTO.TransactionAttribute
{
    public class TransactionAttributeGetDto : TransactionAttributeCreateDto
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public decimal DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
        public bool? AttributeValueExist { get; set; }
    }
}
