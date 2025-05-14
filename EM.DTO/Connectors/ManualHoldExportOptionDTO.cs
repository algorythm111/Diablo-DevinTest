using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.Connectors
{
    public class ManualHoldExportOptionDTO
    {
        public bool HoldIndefinitely { get; set; }
        public bool HoldUntilTime { get; set; }
    }
}
