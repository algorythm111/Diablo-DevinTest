using System;
using EM.BusinessLogic.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class ParticipantTaxLocationTranslator
    {
        [Transaction]
        public static ParticipantTaxLocation TranslateTaxLocation(string taxLocation, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (taxLocation.ToUpper().Trim() == "R") return ParticipantTaxLocation.Residence;
                if (taxLocation.ToUpper().Trim() == "W") return ParticipantTaxLocation.Business;
                throw new ArgumentException("Cannot translate " + taxLocation + " to a taxLocation enum");
            }
            else
            {
                if (taxLocation.Trim() == "Residence Address") return ParticipantTaxLocation.Residence;
                if (taxLocation.Trim() == "Business/Work Address") return ParticipantTaxLocation.Business;
                throw new ArgumentException("Cannot translate " + taxLocation + " to a taxLocation enum");
            }
        }

        [Transaction]
        public static string TranslateTaxLocation(ParticipantTaxLocation taxLocation, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (taxLocation == ParticipantTaxLocation.Residence) return "R";
                if (taxLocation == ParticipantTaxLocation.Business) return "W";
                throw new ArgumentException("Cannot translate " + taxLocation + " to a taxLocation string");
            }
            else
            {
                if (taxLocation == ParticipantTaxLocation.Residence) return "Residence Address";
                if (taxLocation == ParticipantTaxLocation.Business) return "Business/Work Address";
                throw new ArgumentException("Cannot translate " + taxLocation + " to a taxLocation string");
            }
        }
    }
}
