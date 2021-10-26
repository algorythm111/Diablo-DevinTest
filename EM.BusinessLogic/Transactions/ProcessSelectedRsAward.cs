using System;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessSelectedRsAward : BaseEntity
    {
        public DateTime EventDate { get; set; }
        public List<int> DivEquivalentsIds { get; set; }
    }
}