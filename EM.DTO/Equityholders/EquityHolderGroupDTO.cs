using EM.DTO.Users;
using System;
using System.Collections.Generic;

namespace EM.DTO.Equityholders
{
    public class EquityHolderGroupDTO
    {
        public int Id { get; set; }
        public int HeadEquityHolderId { get; set; }
        public DateTime CreationDateTime { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int? LastModUserId { get; set; }
        public bool GroupMemberManagementEnabled { get; set; }
        public EquityHolderDTO HeadEquityHolder { get; set; }
        public UserDTO CreatedBy { get; set; }
        public UserDTO LastModifiedBy { get; set; }
        public List<EquityHolderGroupMemberDTO> GroupMembers { get; set; }
    }
}
