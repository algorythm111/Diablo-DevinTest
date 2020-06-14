using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class EnvelopeSourceLinkQuery
    {
        public int Id { get; set; }
        public RecipientType RecipientType { get; set; }
        public int EntityId { get; set; }
        public int EnvelopeId { get; set; }
    }
}
