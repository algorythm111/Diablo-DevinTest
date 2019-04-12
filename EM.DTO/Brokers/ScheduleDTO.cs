namespace EM.DTO.Brokers
{
    public class ScheduleDTO
    {
        public int Id { get; set; }

        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public int CompanyId { get; set; }
        public string ScheduleCode { get; set; }
        public string ScheduleSubCode { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Window { get; set; }
    }
}
