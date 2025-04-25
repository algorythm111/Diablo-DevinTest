using System;
using System.Collections.Generic;
using System.Text;
using EM.DTO.TransactionAttribute.Enums;

namespace EM.DTO.TransactionAttribute
{
    public class TransactionAttributeUpdateDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Disable { get; set; }
        public TransactionAttributeDataType DataTypeId { get; set; }
        public bool ListValue { get; set; }
        public List<TransactionAttributeListValueDto> ListOfValues { get; set; }
        public List<TransactionAttributeListValueDto> DeletedListOfValues { get; set; }
    }
}
