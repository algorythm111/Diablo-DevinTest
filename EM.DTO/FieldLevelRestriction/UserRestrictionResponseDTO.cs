namespace EM.DTO.FieldLevelRestriction
{
    public class UserRestrictionResponseDTO
    {
        public decimal UserId { get; set; }
        public string LoginId { get; set; }
        public string Name { get; set; }
        public decimal? MaskId { get; set; }
        public decimal? FilterId { get; set; }
        public decimal? ReportRestrictionId { get; set; }
    }
}
