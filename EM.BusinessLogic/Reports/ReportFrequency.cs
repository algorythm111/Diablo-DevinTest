namespace EM.BusinessLogic.Reports
{
    /// <summary>
    /// Frequency label for informational purposes only
    /// </summary>
    public class ReportFrequency
    {
        public long Id { get; set; }
        public string Frequency { get; set; }

        public ReportFrequency()
        {
            Id = 0;
            Frequency = "";
        }
    }
}
