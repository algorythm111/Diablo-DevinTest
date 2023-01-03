using EM.DTO.Documents.Enums;
using System;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class ReleaseSubmissionItem : IEquatable<ReleaseSubmissionItem>
    {
        public RecipientLinkType? LinkType { get; set; }
        public int EntityId { get; set; }

        public bool Equals(ReleaseSubmissionItem other)
        {
            return LinkType == other.LinkType && EntityId == other.EntityId;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = EntityId.GetHashCode();
                hashCode = (hashCode * 397) ^ (LinkType != null ? LinkType.GetHashCode() : 0);
                return hashCode;
            }
        }
    }
}
