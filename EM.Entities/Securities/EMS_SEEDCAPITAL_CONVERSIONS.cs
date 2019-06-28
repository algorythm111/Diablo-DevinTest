using System;
using EM.Entities.Companies;
using EM.Entities.Equityholders;

namespace EM.Entities.Securities
{
    /// <summary>
    /// Represents a Seed Capital conversion entity.
    /// </summary>
    public class EMS_SEEDCAPITAL_CONVERSIONS
    {
        public decimal AdditionalConversionCost { get; set; }
        public DateTime? ApprovalDate { get; set; }
        /// <summary>
        /// The original, system-computed total converted shares value. This value will equal the
        /// <see cref="TotalSharesConverted"/> if the user doesn't override this value during the
        /// conversion process.
        /// </summary>
        public decimal CalculatedConversionShares { get; set; }
        /// <summary>
        /// The associated <see cref="BS__EMS_COMPANY"/> entity.
        /// </summary>
        public virtual BS__EMS_COMPANY Company { get; set; }
        /// <summary>
        /// The primary key of the associated <see cref="BS__EMS_COMPANY"/> entity.
        /// </summary>
        /// <see cref="Company"/>
        public decimal CompanyId { get; set; }
        /// <summary>
        /// The date that the conversion happened or will happen.
        /// This is the date that we use to calculate interest.
        /// </summary>
        public DateTime ConversionDate { get; set; }
        public decimal ConversionInterest { get; set; }
        public decimal ConversionResidual { get; set; }
        /// <summary>
        /// The associated <see cref="BS__EMS_SECURITIES"/> entity.
        /// </summary>
        public virtual BS__EMS_SECURITIES ConversionSecurity { get; set; }
        /// <summary>
        /// The primary key of the associated <see cref="BS__EMS_SECURITIES"/> entity.
        /// </summary>
        /// <see cref="ConversionSecurity"/>
        public decimal ConversionSecurityId { get; set; }
        public virtual BS__EMS_SECURITY_ISSUE ConversionTransaction { get; set; }
        public decimal ConversionTransactionId { get; set; }
        /// <summary>
        /// The date this conversion record was created.
        /// This value should never change.
        /// </summary>
        public DateTime CreatedDate { get; private set; }
        public string DebtIdNumber { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal DiscountPurchasePrice { get; set; }
        /// <summary>
        /// The associated <see cref="EMS_EQUITYHOLDER"/> entity.
        /// </summary>
        public virtual EMS_EQUITYHOLDER EquityHolder { get; set; }
        /// <summary>
        /// The primary key of the associated <see cref="EMS_EQUITYHOLDER"/> entity.
        /// </summary>
        /// <see cref="EquityHolder"/>
        public decimal EquityHolderId { get; set; }
        public int Id { get; set; }
        public decimal LastModifiedByRoleId { get; set; }
        public decimal LastModifiedByUserId { get; set; }
        
        public decimal PricePerShare { get; set; }
        public decimal Principal { get; set; }
        /// <summary>
        /// The associated <see cref="EmsSeedCapital"/> entity.
        /// </summary>
        public virtual EmsSeedCapital SeedCapital { get; set; }
        /// <summary>
        /// The primary key of the associated <see cref="EmsSeedCapital"/> entity.
        /// </summary>
        /// <see cref="SeedCapital"/>
        public decimal SeedCapitalId { get; set; }
        /// <summary>
        /// The associated <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity.
        /// </summary>
        public virtual EMS_SEEDCAPITAL_SECURITY_ISSUE SeedCapitalIssuance { get; set; }
        /// <summary>
        /// The primary key of the associated <see cref="EMS_SEEDCAPITAL_SECURITY_ISSUE"/> entity.
        /// </summary>
        /// <see cref="SeedCapitalIssuance"/>
        public decimal SeedCapitalIssuanceId { get; set; }
        public decimal TotalConversionAmount { get; set; }
        public int TotalSharesConverted { get; set; }
        public string ConversionInterestOverridden { get; set; }
        /// <summary>
        /// Indicates if this record was created via FTP/import
        /// </summary>
        public string RecordImported { get; set; } = "n";
    }
}