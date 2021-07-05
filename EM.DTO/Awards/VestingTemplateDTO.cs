using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class VestingTemplateDTO
    {
        public int Id { get; set; }
        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
        public bool IsAwardDepend { get; set; }
        public int NumberOfSegments { get; set; }
        public List<VestingTemplateSegmentDTO> VestingTemplateSegments { get; set; }

        public VestingTemplateDTO()
        {
            VestingTemplateSegments = new List<VestingTemplateSegmentDTO>();
        }
    }
}
