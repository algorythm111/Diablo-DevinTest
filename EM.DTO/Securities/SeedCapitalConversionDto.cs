using System;

namespace EM.DTO.Securities
{
    /// <summary>
    /// Represents a Seed Capital issuance conversion entity.
    /// </summary>
    public class SeedCapitalConversionDto
    {
        /// <summary>
        /// A dollar amount representing the cost applied to or required to perform the conversion. This
        /// value is subtracted from the conversion amount (principal + interest) to get the
        /// <see cref="TotalConversionAmount"/> value. 
        /// </summary>
        public decimal AdditionalConversionCost { get; set; }

        /// <summary>
        /// Optional <see cref="DateTime"/> value representing the date that the conversion was approved
        /// by the company's board or other governing body.
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// A value representing the system-calculated interest amount.
        /// </summary>
        /// <remarks>This will be different from <see cref="ConversionInterest"/> if the user changed the amount
        /// of interest at the time of conversion.</remarks>
        public decimal CalculatedConversionInterest { get; set; }

        /// <summary>
        /// A value representing the system-calculated amount of shares that were converted.
        /// </summary>
        /// <remarks>This will be different from <see cref="ConversionShares"/> if the user changed the amount
        /// of interest at the time of conversion.</remarks>
        public decimal CalculatedConversionShares { get; set; }

        /// <summary>
        /// The unique ID of the associated Company record.
        /// </summary>
        public decimal CompanyId { get; set; }

        /// <summary>
        /// The date that the conversion happened or will happen.
        /// </summary>
        /// <remarks>This is the date that we use to calculate interest.</remarks>
        public DateTime ConversionDate { get; set; }

        /// <summary>
        /// The amount of interest associated with the conversion in terms of dollars rounded to the
        /// nearest cent.
        /// </summary>
        public decimal ConversionInterest { get; set; }

        /// <summary>
        /// A <see cref="bool"/> value that indicates whether or not the system-calculated conversion interest
        /// amount was overridden by the user prior to the conversion.
        /// </summary>
        /// <remarks>This value should be <c>true</c> if the <see cref="CalculatedConversionInterest"/> (rounded
        /// to the 100th decimal place) does not equal <see cref="TotalConversionInterest"/> (rounded to the 100th
        /// decimal place).</remarks>
        public bool ConversionInterestOverridden { get; set; }

        /// <summary>
        /// The amount in terms of dollars left over following the conversion that couldn't be used to
        /// purchase a whole share.
        /// </summary>
        /// <remarks>If principal + interest = $12 and price per share is $5, the residual amount will be $2;
        /// <c>12 % 5 = 2</c>.</remarks>
        public decimal ConversionResidual { get; set; }

        /// <summary>
        /// The unique ID of the security (Common Stock, Preferred Stock, etc.) record type representing the
        /// type of stock that the Seed Capital issuance will convert into.
        /// </summary>
        public decimal ConversionSecurityId { get; set; }

        /// <summary>
        /// The amount of shares that were converted.
        /// </summary>
        /// <remarks><c>decimal.Floor(<see cref="TotalConversionShares"/>)</c></remarks>
        public int ConversionShares { get; set; }

        /// <summary>
        /// A <see cref="bool"/> value that indicates whether or not the system-calculated total number of
        /// shares was overridden by the user prior to the conversion.
        /// </summary>
        /// <remarks>This value should be <c>true</c> if the truncated value of <see cref="CalculatedConversionShares"/>
        /// does not equal <see cref="ConversionShares"/>.</remarks>
        public bool ConversionSharesOverridden { get; set; }

        /// <summary>
        /// The unique ID of the security transaction that records the sale of stock to the investor/particiant
        /// once converted.
        /// </summary>
        public decimal ConversionTransactionId { get; set; }

        /// <summary>
        /// The date this conversion record was created. This value should never change.
        /// </summary>
        public DateTime CreatedDate { get; internal set; }

        /// <summary>
        /// The Seed Capital ID assigned to the associated issuance.
        /// </summary>
        public string DebtIdNumber { get; set; }

        /// <summary>
        /// A decimal representation of the discount percentage applied to the per-share purchase price,
        /// if applicable.
        /// </summary>
        public decimal DiscountPercentage { get; set; }

        /// <summary>
        /// The non-rounded price per share factoring in any discount if applicable.
        /// </summary>
        /// <remarks>This value should equal <see cref="PricePerShare"/> - (<see cref="PricePerShare"/> *
        /// <see cref="DiscountPercentage"/>).</remarks>
        public decimal DiscountPurchasePrice { get; set; }

        /// <summary>
        /// The unique ID of the equity holder (investory/participant).
        /// </summary>
        public decimal EquityHolderId { get; set; }

        /// <summary>
        /// The unique ID of the conversion record.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The price of a single share of stock.
        /// </summary>
        public decimal PricePerShare { get; set; }

        /// <summary>
        /// The amount of the initial loan provided to the company by the investor/participant.
        /// </summary>
        public decimal Principal { get; set; }

        /// <summary>
        /// The name of the investor/participant who will own the shares once converted.
        /// </summary>
        public string RegisteredOwnerName { get; set; }

        /// <summary>
        /// Unique ID of the associated Seed Capital security record.
        /// </summary>
        public decimal SeedCapitalId { get; set; }

        /// <summary>
        /// Unique ID of the associated Seed Capital transaction/issuance record.
        /// </summary>
        public decimal SeedCapitalIssuanceId { get; set; }

        /// <summary>
        /// A non-rounded value representing the dollar amount used to convert to shares.
        /// </summary>
        /// <remarks>This value should equal <see cref="Principal"/> + <see cref="TotalConversionInterest"/>.</remarks>
        public decimal TotalConversionAmount { get; set; }

        /// <summary>
        /// A non-rounded value representing the total amount of interest.
        /// </summary>
        /// <remarks>Used for validation and record-keeping purposes, this value, when rounded to the 100th decimal
        /// place, should match the <see cref="ConversionInterest"/> value.</remarks>
        public decimal? TotalConversionInterest { get; set; }

        /// <summary>
        /// A non-rounded value representing the amount of converted shares.
        /// </summary>
        /// <remarks>Used for validation and record-keeping purposes, this value, when rounded to the 100th decimal
        /// place, should match the result of:
        /// (<see cref="Principal"/> + <see cref="TotalConversionInterest"/> - <see cref="AdditionalConversionCost"/>)
        /// / Math.Round(<see cref="DiscountPurchasePrice"/>, 2).</remarks>
        public decimal? TotalConversionShares { get; set; }

        /// <summary>
        /// A flag indicating whether this conversion record was created via FTP/import.
        /// </summary>
        public bool RecordImported { get; set; }
    }
}