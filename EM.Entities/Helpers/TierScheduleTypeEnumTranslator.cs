using System;
using EM.BusinessLogic.Brokers.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class TierScheduleTypeEnumTranslator
    {
        [Transaction]
        public TierScheduleType TranslateTierScheduleType(string type)
        {
            string trimmedScheduleType = type.ToUpper().Trim();
            if (trimmedScheduleType == "COMMISSION") return TierScheduleType.Commission;
            if (trimmedScheduleType == "MARGININTEREST") return TierScheduleType.MarginInterest;
            throw new ArgumentException("Cannot translate " + type + " to a TierScheduleType enum");
        }

        [Transaction]
        public string TranslateTierScheduleType(TierScheduleType code)
        {
            if (code == TierScheduleType.Commission) return "COMMISSION";
            if (code == TierScheduleType.MarginInterest) return "MARGININTEREST";
            throw new ArgumentException("Cannot translate TierScheduleType enum to code.");
        }
    }
}
