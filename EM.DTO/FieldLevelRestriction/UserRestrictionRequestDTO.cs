using EM.DTO.FieldLevelRestriction.Enums;
using System.Collections.Generic;

namespace EM.DTO.FieldLevelRestriction
{
    public class UserRestrictionRequestDTO
    {
        public List<int> UserIds { get; set; }
        public List<RestrictionRequestDTO> Restrictions { get; set; }
    }

    public class RestrictionRequestDTO
    {
        public RestrictionType Type { get; set; }
        public int? Id { get; set; }
    }
}
