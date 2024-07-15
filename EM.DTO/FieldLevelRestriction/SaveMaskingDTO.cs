using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.FieldLevelRestriction
{
    public class SaveMaskingDTO
    {
        public decimal MaskId { get; set; }
        public IList<MaskMemberDTO> MaskMembers { get; set; }
    }
}
