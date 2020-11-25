using System;
using EM.BusinessLogic.Plans.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class FMVBasisTranslator
    {
        [Transaction]
        public static FMVBasis TranslateFMVBasis(string fmvBasis, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (fmvBasis.ToUpper().Trim() == "C") return FMVBasis.Close;
                if (fmvBasis.ToUpper().Trim() == "A") return FMVBasis.Average;
                if (fmvBasis.ToUpper().Trim() == "S") return FMVBasis.Special;
                throw new ArgumentException("Cannot translate " + fmvBasis + " to a FMVBasis enum");
            }
            else
            {
                if (fmvBasis.Trim() == "Close") return FMVBasis.Close;
                if (fmvBasis.Trim() == "Average") return FMVBasis.Average;
                if (fmvBasis.Trim() == "Special") return FMVBasis.Special;
                throw new ArgumentException("Cannot translate " + fmvBasis + " to a FMVBasis enum");    
            }
        }

        [Transaction]
        public static string TranslateFMVBasis(FMVBasis? fmvBasis, bool useOracleCode = true)
        {
            if (useOracleCode)
            {
                if (fmvBasis == FMVBasis.Close) return "C";
                if (fmvBasis == FMVBasis.Average) return "A";
                if (fmvBasis == FMVBasis.Special) return "S";
                throw new ArgumentException("Cannot translate " + fmvBasis + " to a FMVBasis string");
            }
            else
            {
                if (fmvBasis == FMVBasis.Close) return "Close";
                if (fmvBasis == FMVBasis.Average) return "Average";
                if (fmvBasis == FMVBasis.Special) return "Special";
                throw new ArgumentException("Cannot translate " + fmvBasis + " to a FMVBasis string");
            }
        }
    }
}
