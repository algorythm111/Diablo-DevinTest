using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkDetailDTO<T>: LinkDTO
    {
        public string EnvelopeStatus { get; set; }
        public T Entity { get; set; }
    }
}
