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
        public int UserId { get; set; }
        public RestrictionType restrictionType { get; set; }
        public int? restrictionId { get; set; }
    }
}
