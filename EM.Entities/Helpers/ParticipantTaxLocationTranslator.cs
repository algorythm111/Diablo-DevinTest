using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Enums;

namespace EM.Entities.Helpers
{
    public static class ParticipantTaxLocationTranslator
    {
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
