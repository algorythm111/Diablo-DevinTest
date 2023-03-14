using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents.Envelopes
{
    public class EnvelopeDetailDTO
    {
        public string EnvelopeCode { get; set; }
        public string EnvelopeStatus { get; set; }
        public DateTimeOffset StatusDate { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string LinkType { get; set; }
        public DateTimeOffset? ReleaseDate { get; set; }
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int? EntityId { get; set; }
        public string LinkToCode { get; set; }
        public string AwardType { get; set; }
        public Uri VendorAccessURL { get; set; }
    }

    public class EnvelopeDocumentDTO
    {
        public int Id { get; set; }
        public int DocId { get; set; }
        public string Name { get; set; }
        public string DocumentCode { get; set; }
        public string Category { get; set; }
    }

    public class EnvelopeRecipientDTO
    {
        public int RecipientIndex { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string EquityHolderCode { get; set; }
        public string SignerRole { get; set; }
        public string Status { get; set; }
        public DateTimeOffset? StatusDate { get; set; }
    }
}
