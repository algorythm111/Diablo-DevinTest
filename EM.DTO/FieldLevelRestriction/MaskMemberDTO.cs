using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLevelRestriction
{
    public class MaskMemberDTO
    {
        public decimal MemberId { get; set; }
        public string DisplayName { get; set; }
        public string MemberType { get; set; } //P - Participant Attribute, S - Section(Tab/Group), F - Field
        public bool IsSelected { get; set; }
        public decimal? ParentMemberId { get; set; }
        public bool IsChildrenSelectable { get; set; }
        public string RestrictionDefined {  get; set; }
        public string RestrictionValue { get; set; }
        public string LogiGuid { get; set; }
    }
}
