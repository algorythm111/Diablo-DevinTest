using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Users;
using System;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderGroup : BaseEntity
    {
        public int HeadEquityHolderId { get; set; }
        public DateTime CreationDateTime { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public EquityHolder HeadEquityHolder { get; set; }
        public User CreatedBy { get; set; }
        public User LastModifiedBy { get; set; }
    }
}
