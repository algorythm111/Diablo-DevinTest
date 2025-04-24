using EM.DTO.TransactionAttribute.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.TransactionAttribute
{
    public class TransactionAttributeMappingDto
    {
        public long Id { get; set; }
        public TransactionAttributeDataType DataTypeId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }
        public long CompanyId { get; set; }
        public long? TransactionId { get; set; }
        public decimal DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
        public string Value { get; set; }
    }
}
