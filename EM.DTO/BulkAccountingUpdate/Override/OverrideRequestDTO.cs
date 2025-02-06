using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.BulkAccountingUpdate.Override
{
    public class OverrideRequest
    {
        public List<long> AwardIds { get; set; } = new List<long>();
        public List<long> OptionIds { get; set; } = new List<long>();
    }
}
