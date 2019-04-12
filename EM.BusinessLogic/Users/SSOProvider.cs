using EM.BusinessLogic.Users.Enums;

namespace EM.BusinessLogic.Users
{
    public class SSOProvider
    {
        public string Issuer { get; set; }
        public bool IsSSOEnabled { get; set; }
        public bool IsPrivateProvider { get; set; }
        public SSOEncryptionMethodType EncryptionMethodType { get; set; }
        public SSOLocationType UserLocation { get; set; }
        public SSOLocationType CompanyLocation { get; set; }
        public SSOImplementationType ImplementationType { get; set; }
        public SSOFederationMapFieldType FederationMapFieldType { get; set; }
        public string CertificateString { get; set; }
        public decimal SecondsUntilTokenExpiration { get; set; }
        public int CompanyId { get; set; }
        public string AttributeNameContainingCompany { get; set; }
        public string AttributeNameContainingRole { get; set; }
        public string AttributeNameContainingUser { get; set; }
        public int PrivateCertID { get; set; }
        public string AuthFailURL { get; set; }

        public string IdentityProviderUrl { get; set; }
        public string SessionEndUrl { get; set; }
    }
}
