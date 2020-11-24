using System;
using EM.BusinessLogic.Users.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class UserManagementTranslator
    {
        [Transaction]
        public string TranslateSsoFederationMapFieldType(SSOFederationMapFieldType code)
        {
            if (code == SSOFederationMapFieldType.EquityholderCode) return "E";
            if (code == SSOFederationMapFieldType.ParticipantsBrokerAccountNumber) return "A";
            if (code == SSOFederationMapFieldType.LoginID) return "U";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Transaction]
        public SSOFederationMapFieldType TranslateSsoFederationMapFieldType(string code)
        {
            if (code.ToUpper().Trim() == "E") return SSOFederationMapFieldType.EquityholderCode;
            if (code.ToUpper().Trim() == "P") return SSOFederationMapFieldType.ParticipantsBrokerAccountNumber;
            if (code.ToUpper().Trim() == "U") return SSOFederationMapFieldType.LoginID;
            throw new ArgumentException("Unsupported value for " + code);
        }
    }
}