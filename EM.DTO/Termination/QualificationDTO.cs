namespace EM.DTO.Termination
{
    public class QualificationDTO
    {
        public long Id { get; set; }

        public string Expression { get; set; }

        public TerminationRuleActionDTO Action { get; set; }

        public int SortOrder { get; set; }
    }
}
