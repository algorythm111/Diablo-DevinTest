using EM.BusinessLogic.Interfaces;
using EM.DTO.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class ReleaseQueueItem : BaseEntity
    {
        public DateTime CreateDateTime { get; set; }
        public DateTime StatusDateTime { get; set; }
        public int CompanyId { get; set; }
        public int EntityId { get; set; }
        public int PackageId { get; set; }
        public int Rank { get; set; }
        public int RoleId { get; set; }
        public int UserId { get; set; }
        public PackageType PackageType { get; set; }
        public QueueStatus Status { get; set; }
        public RecipientDynamicType RecipientDynamicType { get; set; }
        public RecipientLinkType? LinkType { get; set; }
        public string PackageName { get; set; }
        public string CompanyName { get; set; }
    }
}
