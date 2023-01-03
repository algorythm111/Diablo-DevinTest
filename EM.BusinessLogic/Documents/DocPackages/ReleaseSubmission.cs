using EM.BusinessLogic.Interfaces;
using EM.DTO.Documents.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class ReleaseSubmission : BaseEntity
    {
        public int CompanyId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int PackageId { get; set; }
        public RecipientDynamicType RecipientDynamicType { get; set; }
        public string Url { get; set; }
        public List<ReleaseSubmissionItem> Items { get; set; } = new List<ReleaseSubmissionItem>();
    }
}
