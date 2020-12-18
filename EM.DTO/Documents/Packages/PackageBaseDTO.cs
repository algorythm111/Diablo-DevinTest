using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public abstract class PackageBaseDTO
    {
        public decimal? Id { get; set; }
        public decimal? CompanyId { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public PackageType PackageType { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public DateTimeOffset? EffectiveDate { get; set; }
        public PackageStatus Status { get; set; }
        public bool? PublicToParticipantPortal { get; set; }
    }
}
