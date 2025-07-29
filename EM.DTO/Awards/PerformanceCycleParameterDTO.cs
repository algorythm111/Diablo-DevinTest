using System;
using System.Collections.Generic;


namespace EM.DTO.Awards
{
    public class PerformanceCycleParameterDTO
    {
        public int Id { get; set; }
        public string CycleScheduleName { get; set; }
        public int ScheduleNumber { get; set; }
        public string PerformanceAwardType { get; set; } // enum
        public DateTime? CycleStartDate { get; set; }
        public string UseGrantDateForCycleStartFlag { get; set; }
        public List<string> AppliesToPlans { get; set; }
        public List<PerformanceCycleSegmentDTO> PerformanceCycleSegments { get; set; }
        public Dictionary<int, string> StockOptionPlans { get; set; }
        public bool IsAssignedToGrant { get; set; } 
        public bool ApplyToHybridModel { get; set; } 

        public bool TerminationAndAccelaration { get; set; }

        public decimal ParentPerformanceSchedule { get; set; }
        public PerformanceCycleParameterDTO()
        {
            PerformanceCycleSegments = new List<PerformanceCycleSegmentDTO>();
            AppliesToPlans = new List<string>();
            StockOptionPlans = new Dictionary<int, string>();
        }
    }
}
