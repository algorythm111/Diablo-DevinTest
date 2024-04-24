using EM.DTO.FieldLevelRestriction.Enums;

namespace EM.DTO.FieldLevelRestriction
{
    public class UserRestrictionRequestDTO
    {
        public int UserId { get; set; }
        public RestrictionType restrictionType { get; set; }
        public int restrictionId { get; set; }
    }
}
