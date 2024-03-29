using EM.DTO.Equityholders;
using System;
using System.Collections.Generic;
using System.Data;

namespace EM.DTO.Reports
{
    public class ReportPoolingResultDTO
    {
        public bool IsJobCompleted { get; set; }
       // public Document ReportResultFile { get; set; }
        public string Type { get; set; }
        public int CompanyId { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string DocumentDescription { get; set; }
        public byte[] DocumentData { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public int FileSize { get; set; }
        public string LinkedTo { get; set; }
        public bool PublicFlag { get; set; }
        public bool AcceptanceRequired { get; set; }
        public bool MergeTypeDocument { get; set; }
        public bool RestrictDocument { get; set; }
        public bool IsSecurityCertificate { get; set; }
        public bool IsSecurityIssueCertificate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? LastModified { get; set; }
        public string JobStatus { get; set; }
        public System.DateTime RunTime { get; set; }
        // Added as part of CEM-28833 - View on Run time and Number of Records (1020).
        public string UserName { get; set; }
        public string TotalRunTimestr { get; set; }
        public int RecordsCount { get; set; }
    }

}
