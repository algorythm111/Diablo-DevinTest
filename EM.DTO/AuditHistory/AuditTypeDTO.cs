using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.AuditTable
{
    public class AuditTypeDTO
    {
        public decimal typeId { get; set; }
        public decimal typeOrder { get; set; }
        public string typeName { get; set; }
        public string isVisible { get; set; }
    }
}
