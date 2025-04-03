namespace EM.DTO.Termination
{
    public class QualificationDTO
    {
        public long Id { get; set; }

        public string Expression { get; set; }

        public string TerminationAction { get; set; }

        public int SortOrder { get; set; }

        public ProrationSettingsDTO ProrationSettings { get; set; }
    }
}
