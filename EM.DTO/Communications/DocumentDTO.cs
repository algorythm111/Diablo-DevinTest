using System;
using System.Collections.Generic;

namespace EM.DTO.Communications
{
    public class DocumentDTO : BaseDto
    {
        public DocumentDTO()
        {
            Links = new List<DocumentLinkDTO>();
        }
        public int Id { get; set; }
        public string Type { get; set; }
        public int CompanyId { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string DocumentDescription { get; set; }
        public byte[] DocumentData { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string LinkedTo { get; set; }
        public bool PublicFlag { get; set; }
        public bool AcceptanceRequired { get; set; }
        public bool MergeTypeDocument { get; set; }
        public bool IsSecurityCertificate { get; set; }
        public bool IsSecurityIssueCertificate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? LastModified { get; set; }
        public DocumentCategoryDTO Category { get; set; }
        public List<DocumentLinkDTO> Links { get; set; }
        public bool GrantPackageDocument { get; set; }
        public byte[] File { get; set; }
    }
}
