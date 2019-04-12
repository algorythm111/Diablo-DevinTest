using System;
using EM.DTO.Securities;
using System.Collections.Generic;
using EM.DTO.Companies;

namespace EM.DTO.ESPP
{
    public class ESPPForfeitureExpPercentDTO
    {
        public int Id { get; set; }
        public int ForfeitureExpPctId { get; set; }
        public DateTime Asofdate { get; set; }
        public int CompanyId { get; set; }
        public CompanyDTO Company { get; set; }
        public int ExperienceGroupId { get; set; }
        public decimal Ppmonths { get; set; }
        public decimal StatisticalForfeiturePct { get; set; }
        public decimal ForfeiturePct { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public string AllExperienceGroups { get; set; }
        public string AllPpMonths { get; set; }
        public DateTime Begindate { get; set; }
        public decimal SampleYears { get; set; }
        public decimal AwardId { get; set; }
        public string AwardType { get; set; }
        public string ExperienceGroup { get; set; }
        public string StrCombine { get; set; }
    }
}
