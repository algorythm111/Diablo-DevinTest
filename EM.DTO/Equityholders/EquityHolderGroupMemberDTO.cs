namespace EM.DTO.Equityholders
{
    public class EquityHolderGroupMemberDTO
    {
        public int EquityHolderGroupId { get; set; }
        public int EquityHolderId { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
    }
}