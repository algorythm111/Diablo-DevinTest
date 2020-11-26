using EM.BusinessLogic.Companies.Enums;
using System;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class CompanyTypeEnumTranslator
    {
        [Transaction]
        public CompanyType TranslateCompanyType(int companyType)
        {
            if (Enum.IsDefined(typeof(CompanyType), companyType))
            {
                return (CompanyType)companyType;
            }
            throw new ArgumentOutOfRangeException($"Cannot translate {companyType} to a CompanyType enumeration", nameof(companyType));
        }

        [Transaction]
        public CompanyType TranslateCompanyType(string companyType)
        {
            if (!string.IsNullOrWhiteSpace(companyType))
            {
                string trimmed = companyType.Trim();
                if (trimmed.Equals("Channel Partner", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.ChannelPartner;
                if (trimmed.Equals("Demo Broker", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.DemoBroker;
                if (trimmed.Equals("Demo Company", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.DemoCompany;
                if (trimmed.Equals("Direct Licensee", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.DirectLicensee;
                if (trimmed.Equals("Indirect Licensee", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.IndirectLicensee;
                if (trimmed.Equals("Internal/Training", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.InternalTraining;
                if (trimmed.Equals("Off Platform Licensee", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.OffPlatformLicensee;
                if (trimmed.Equals("Prof. Svcs. Only", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.ProfessionalServicesOnly;
                if (trimmed.Equals("Test Drive", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.TestDrive;
                if (trimmed.Equals("Transfer Agent", StringComparison.InvariantCultureIgnoreCase)) return CompanyType.TransferAgent;
                var type = typeof(CompanyType);
                foreach (var typeValue in Enum.GetValues(type).OfType<CompanyType>())
                {
                    if (trimmed.Equals(Enum.GetName(type, typeValue), StringComparison.InvariantCultureIgnoreCase)) return typeValue;
                }
            }
            throw new ArgumentException($"Cannot translate {companyType ?? null} to a CompanyType enumeration", nameof(companyType));
        }

        [Transaction]
        public string TranslateCompanyType(CompanyType companyType)
        {
            if (companyType == CompanyType.ChannelPartner) return "Channel Partner";
            if (companyType == CompanyType.DemoBroker) return "Demo Broker";
            if (companyType == CompanyType.DemoCompany) return "Demo Company";
            if (companyType == CompanyType.DirectLicensee) return "Direct Licensee";
            if (companyType == CompanyType.IndirectLicensee) return "Indirect Licensee";
            if (companyType == CompanyType.InternalTraining) return "Internal/Training";
            if (companyType == CompanyType.OffPlatformLicensee) return "Off Platform Licensee";
            if (companyType == CompanyType.ProfessionalServicesOnly) return "Prof. Svcs. Only";
            if (companyType == CompanyType.TestDrive) return "Test Drive";
            if (companyType == CompanyType.TransferAgent) return "Transfer Agent";
            var type = typeof(CompanyType);
            if (Enum.IsDefined(type, companyType))
            {
                return Enum.GetName(type, companyType);
            }
            throw new ArgumentOutOfRangeException($"Cannot translate enumeration to string (Enumeration Type: {type.Name}, Integer Value: {(int)companyType})",
                nameof(companyType));
        }
    }
}
