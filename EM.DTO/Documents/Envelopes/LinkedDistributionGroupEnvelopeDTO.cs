using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class LinkedDistributionGroupEnvelopeDTO : LinkedRecipientEnvelopeDTO
    {
        public string CompanyName { get; set; }
        public string Title { get; set; }
    }
}
