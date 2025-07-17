using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions
{
    public class CustomAttributeFilter
    {
        public string Attributeid { get; set; }
        public List<String> AttributeValues { get; set; }

        public CustomAttributeFilter()
        {
            AttributeValues = new List<string>();
        }
    }
}
