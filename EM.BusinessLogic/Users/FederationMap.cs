using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Users.Enums;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Users
{
    public class FederationMap : BaseEntity
    {
        public string FederationId { get; set; }
        public int ProviderId { get; set; }
        public int? CompanyId { get; set; }
        public SSOFederationMapFieldType MapFieldType { get; set; }
        public string FieldValue { get; set; }

        public string TableName
        {
            get
            {
                switch (MapFieldType)
                {
                    case SSOFederationMapFieldType.EquityholderCode:
                        return "EMS_EQUITYHOLDER";
                    case SSOFederationMapFieldType.ParticipantsBrokerAccountNumber:
                        return "EMS_PARTICIPANT_ADVISOR";
                    case SSOFederationMapFieldType.LoginID:
                        return "BS__EMS_USER";
                    default:
                        return string.Empty;
                }
            }
        }

        public string FieldName
        {
            get
            {
                switch (MapFieldType)
                {
                    case SSOFederationMapFieldType.EquityholderCode:
                        return "EQUITYHOLDERCODE";
                    case SSOFederationMapFieldType.ParticipantsBrokerAccountNumber:
                        return "ACCOUNTNUMBER";
                    case SSOFederationMapFieldType.LoginID:
                        return "LOGINID";
                    default:
                        return string.Empty;
                }
            }
        }

        #region overrides

        [Transaction]
        public override string ToString()
        {
#if DEBUG
            return $"FederationId : {FederationId}, ProviderId : {ProviderId}, CompanyId : {CompanyId}, FieldName : {FieldName}, FieldValue - {FieldValue}";
#else
            return base.ToString();
#endif
        }

        [Trace]
        protected bool Equals(FederationMap other)
        {
            return FederationId == other.FederationId && CompanyId == other.CompanyId && FieldName == other.FieldName &&
                   FieldValue == other.FieldValue;
        }

        [Transaction]
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((FederationMap)obj);
        }

        [Transaction]
        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = Id.GetHashCode();
                if (FederationId != null) hashCode = (hashCode * 397) ^ FederationId.GetHashCode();
                if (CompanyId != null) hashCode = (hashCode * 397) ^ CompanyId.GetHashCode();
                if (FieldName != null) hashCode = (hashCode * 397) ^ FieldName.GetHashCode();
                if (FieldValue != null) hashCode = (hashCode * 397) ^ FieldValue.GetHashCode();
                return hashCode;
            }
        }

        #endregion overrides
    }
}