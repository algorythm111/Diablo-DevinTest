using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Connectors
{
    public class ConnectorCompanyProfile : ConnectorCompanyProfileBase
    {
        public bool AutomaticApproval { get; set; }
        public bool OneTimeApproval { get; set; }
        public int? ReleaseLookbackDays { get; set; }
        public int? ReleaseLookForwardDays { get; set; }
        public string ConnectorClientId { get; set; }
        public string FileNamePrefix { get; set; }
        public string FileNameCompanyIdentifier { get; set; }
        public bool EnableRsReleaseLookbackAheadConfiguration { get; set; }
        public bool EnableRsReleaseLookbackAheadExport { get; set; }
        public bool EnableIncludeSentRecords { get; set; }
        public bool UseBankedSharesModel { get; set; }
        public bool ExportEmptyFile { get; set; }
        public bool EnableExportLookbackAhead { get; set; }
        public bool EnableExportLookbackAheadDuration { get; set; }
        public bool ShowExportEmptyFileField { get; set; }
        public bool ShowUseBankSharesModelField { get; set; }
        public bool ShowExportFileNamePrefixField { get; set; }

        // Start BAML & Schwab fields
        public string UDBIDescription { get; set; }
        public string ReleaseStartDate { get; set; }
        public string ReleaseEndDate { get; set; }
        public string FileDestination { get; set; }
        public string ApprovalDateTime { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedFlag { get; set; }
        public string LastRunDate { get; set; }
        public string BofALEPNumber { get; set; }
        // End BAML & Schwab fields

        public ConnectorCompanyProfile() : base()
        {
        }
    }
}
