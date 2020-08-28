using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Preclearance.Enums;

namespace EM.Entities.Helpers
{
    public class PreclearanceEnumTranslator
    {
        public string TranslatePreclearanceRequestStatus(PreclearanceRequestStatus code)
        {
            switch (code)
            {
                case PreclearanceRequestStatus.Pending: return "P";
                case PreclearanceRequestStatus.Approved: return "A";
                case PreclearanceRequestStatus.Denied: return "D";
                case PreclearanceRequestStatus.Canceled: return "C";
                default:
                    throw new ArgumentException("Unsupported value for " + code);
            }
        }

        public PreclearanceRequestStatus TranslatePreclearanceRequestStatus(string code)
        {
            switch (code.Trim().ToUpper())
            {
                case "P": return PreclearanceRequestStatus.Pending;
                case "A": return PreclearanceRequestStatus.Approved;
                case "D": return PreclearanceRequestStatus.Denied;
                case "C": return PreclearanceRequestStatus.Canceled;
                default:
                    throw new ArgumentException("Cannot translate " + code + " to a PreclearanceRequestStatus enum");
            }
        }
    }
}
