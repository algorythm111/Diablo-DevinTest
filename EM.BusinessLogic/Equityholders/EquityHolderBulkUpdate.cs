using System;
using System.Collections.Generic;
using EM.BusinessLogic.Equityholders.Enums;

namespace EM.BusinessLogic.Equityholders
{
    /// <summary>
    /// For each ID passed in, the data in values will be processed (field, it's value) as of a certain date
    /// </summary>
    public class EquityHolderBulkUpdate
    {
        public List<int> Ids { get; set; }
        public DateTime AsOfDate { get; set; }
        public Dictionary<BulkUpdateField, string> Map { get; set; }

        public EquityHolderBulkUpdate()
        {
            Ids = new List<int>();
            Map = new Dictionary<BulkUpdateField, string>();
        }
    }
}
