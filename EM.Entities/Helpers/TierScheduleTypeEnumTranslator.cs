using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Brokers.Enums;

namespace EM.Entities.Helpers
{
    public class TierScheduleTypeEnumTranslator
    {
        public TierScheduleType TranslateTierScheduleType(string type)
        {
            string trimmedScheduleType = type.ToUpper().Trim();
            if (trimmedScheduleType == "COMMISSION") return TierScheduleType.Commission;
            if (trimmedScheduleType == "MARGININTEREST") return TierScheduleType.MarginInterest;
            throw new ArgumentException("Cannot translate " + type + " to a TierScheduleType enum");
        }

        public string TranslateTierScheduleType(TierScheduleType code)
        {
            if (code == TierScheduleType.Commission) return "COMMISSION";
            if (code == TierScheduleType.MarginInterest) return "MARGININTEREST";
            throw new ArgumentException("Cannot translate TierScheduleType enum to code.");
        }
    }
}
