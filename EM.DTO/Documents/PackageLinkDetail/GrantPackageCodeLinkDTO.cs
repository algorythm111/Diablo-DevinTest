using EM.DTO.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class GrantPackageCodeLinkDTO
    {
        public int EntityId { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
        public LookupValueDTO GrantPackageCode { get; set; }
    }
}
