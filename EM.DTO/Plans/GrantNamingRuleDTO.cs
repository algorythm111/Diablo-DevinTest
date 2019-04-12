namespace EM.DTO.Plans
{
    public class GrantNamingRuleDTO
    {
        public string AwardType { get; set; } // enum
        public int? NextNumber { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
    }
}
