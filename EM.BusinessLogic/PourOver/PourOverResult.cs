using System;

namespace EM.BusinessLogic.PourOver
{
    public class PourOverResult : PourOverBase
    {
        public int Id { get; set; }
        public string ActivityType { get; set; }
        public string SourcePlanName { get; set; }
        public string TargetPlanName { get; set; }
    }
}
