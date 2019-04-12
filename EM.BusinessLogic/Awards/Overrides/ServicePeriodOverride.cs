using System;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class ServicePeriodOverride : BaseOverride
    {
        public int Id { get; set; }
        public DateTime? ServicePeriodBeginDate { get; set; }
        public DateTime ServicePeriodEndDate { get; set; }
        public bool RecognizeUnamortizedExpenseStraightline { get; set; }
    }
}
