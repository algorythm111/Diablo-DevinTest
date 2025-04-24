using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.TransactionAttribute
{
    public class TransactionAttributeListValueDto
    {
        public long Id { get; set; }
        public string Value { get; set; }
        public bool IsValueUsed { get; set; }
    }
}
