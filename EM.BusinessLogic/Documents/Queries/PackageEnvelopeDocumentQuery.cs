using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageEnvelopeDocumentQuery
    {
        public int Id { get; set; }
        public PackageEnvelopeQuery PackageEnvelopeQuery { get; set; }
        public DocumentQuery SignedDoc { get; set; }
    }
}
