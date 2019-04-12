using System;
using System.Collections.Generic;

namespace EM.DTO.Equityholders
{
    /// <summary>
    /// For each ID passed in, the data in values will be processed (field, it's value) as of a certain date
    /// </summary>
    public class EquityHolderBulkUpdateDTO
    {
        public List<int> Ids { get; set; }
        public DateTime AsOfDate { get; set; }
        public Dictionary<string,string> Map { get; set; }

        public EquityHolderBulkUpdateDTO()
        {
            Ids = new List<int>();
            Map = new Dictionary<string, string>();
        }
    }
}
