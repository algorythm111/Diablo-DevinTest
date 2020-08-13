using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderGroupMember : BaseEntity
    {
        public int EquityHolderGroupId { get; set; }
        public int EquityHolderId { get; set; }
        public EquityHolder EquityHolder { get; set; }
        public EquityHolderGroup EquityHolderGroup { get; set; }
    }
}