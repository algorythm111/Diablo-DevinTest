using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Transactions
{
    public class CustomAttributeFilterDTO
    {
        public string Attributeid { get; set; }
        public List<string> AttributeValues { get; set; }

        public CustomAttributeFilterDTO()
        {
            AttributeValues = new List<string>();
        }
    }
}
