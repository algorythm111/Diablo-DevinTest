using System;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Plans.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class EquityHolderEnumTranslator : IEquityHolderEnumTranslator
    {
        [Transaction]
        public EquityHolderStatus TranslateEquityHolderStatus(string code)
        {
            if (string.IsNullOrEmpty(code) || code.ToUpper().Trim() == "A") return EquityHolderStatus.Active;
            if (code.ToUpper().Trim() == "R") return EquityHolderStatus.Transferred;
            if (code.ToUpper().Trim() == "T") return EquityHolderStatus.Terminated;
            if (code.ToUpper().Trim() == "L") return EquityHolderStatus.LeaveOfAbsence;
            throw new ArgumentException("Cannot translate " + code + " to a EquityHolderStatus enum");
        }

        [Transaction]
        public string TranslateEquityHolderStatus(EquityHolderStatus code)
        {
            if (code == EquityHolderStatus.Transferred) return "R";
            if (code == EquityHolderStatus.Terminated) return "T";
            if (code == EquityHolderStatus.Active) return "A";
            if (code == EquityHolderStatus.LeaveOfAbsence) return "L";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public EquityHolderRelationship TranslateEquityHolderRelationship(string code)
        {
            if (code == null) return EquityHolderRelationship.Unknown;

            switch (code.ToUpper().Trim())
            {
                case "E":
                case "EMPLOYEE":
                    return EquityHolderRelationship.Employee;
                case "N":
                case "NON-EMPLOYEE":
                    return EquityHolderRelationship.NonEmployee;
                case "S":
                case "SHAREHOLDER":
                    return EquityHolderRelationship.Shareholder;
                default:
                    return EquityHolderRelationship.Unknown;
            }
        }

        [Transaction]
        public string TranslateEquityHolderRelationship(EquityHolderRelationship code)
        {
            if (code == EquityHolderRelationship.Employee) return "E";
            if (code == EquityHolderRelationship.NonEmployee) return "N";
            if (code == EquityHolderRelationship.Shareholder) return "S";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public TerminationType? TranslateTerminationType(string code)
        {
            if (string.IsNullOrEmpty(code)) return null;
            if (code.ToLower().Trim() == "termination for cause") return TerminationType.ForCause;
            if (code.ToLower().Trim() == "voluntary termination") return TerminationType.Voluntary;
            if (code.ToLower().Trim() == "involuntary") return TerminationType.Involuntary;
            if (code.ToLower().Trim() == "involuntary termination") return TerminationType.Involuntary;
            if (code.ToLower().Trim() == "termination due to death") return TerminationType.Death;
            if (code.ToLower().Trim() == "termination due to disability") return TerminationType.Disability;
            if (code.ToLower().Trim() == "termination due to retirement") return TerminationType.Retirement;
            throw new ArgumentException("Cannot translate " + code + " to a TerminationType enum");
        }
    }
}
