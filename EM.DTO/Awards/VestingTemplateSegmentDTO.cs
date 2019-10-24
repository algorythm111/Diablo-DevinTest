namespace EM.DTO.Awards
{
    public class VestingTemplateSegmentDTO
    {
        public int SegmentNumber { get; set; }
        public string VestFrequency { get; set; } // enum
        public decimal PeriodicUnits { get; set; }
        public string PeriodicUnitType { get; set; } // enum
        public decimal VestingPercent { get; set; }
    }
}
