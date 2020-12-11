using System;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities
{
    /// <summary>
    /// Represents a Seed Capital issuance conversion entity.
    /// </summary>
    public class SeedCapitalConversion : BaseEntity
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
        /// This will be different from <see cref="ConversionInterest"/> if the user changed the amount
        /// of interest at the time of conversion.
        /// </summary>
        public decimal CalculatedConversionInterest { get; set; }

        /// <summary>
        /// The original, system-calculated total number of shares to convert.
        /// </summary>
        /// <remarks>This value will be different than <see cref="ConversionShares"/> if during the conversion
        /// process, the system-calculated total conversion shares amount is changed.</remarks>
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
        /// <remarks><c>decimal.Floor(</c><see cref="TotalConversionShares"/><c>)</c></remarks>
        public int ConversionShares { get; set; }

        /// <summary>
        /// Gets a <see cref="bool"/> value indicating whether or not the total number of conversion shares
        /// specified by <see cref="ConversionShares"/> is a user-specified value as opposed to the
        /// system-calculated value.
        /// </summary>
        public bool ConversionSharesOverridden
        {
            get { return (int)decimal.Truncate(CalculatedConversionShares) != ConversionShares; }
        }

        /// <summary>
        /// The unique ID of the security transaction that records the sale of stock to the investor/particiant
        /// once converted.
        /// </summary>
        public decimal ConversionTransactionId { get; set; }

        /// <summary>
        /// The date this conversion record was created.
        /// This value should never change.
        /// </summary>
        public DateTime CreatedDate { get; set; }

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
        public decimal TotalConversionInterest { get; set; }

        /// <summary>
        /// A non-rounded value representing the amount of converted shares.
        /// </summary>
        /// <remarks>Used for validation and record-keeping purposes, this value, when rounded to the 100th decimal
        /// place, should match the result of:
        /// (<see cref="Principal"/> + <see cref="TotalConversionInterest"/> - <see cref="AdditionalConversionCost"/>)
        /// / Math.Round(<see cref="DiscountPurchasePrice"/>, 2).</remarks>
        public decimal TotalConversionShares { get; set; }

        /// <summary>
        /// A flag indicating whether this conversion record was created via FTP/import.
        /// </summary>
        /// <remarks>There should be no need to set this value from code. It will be set to true via the stored procedure used for import.</remarks>
        public bool RecordImported { get; set; }

        #region public methods

        [Transaction]
        public ISaveResult Save(ISeedCapitalRepository seedCapitalrepository, int userId, int roleId, int companyId)
        {
            var task = SaveAsync(seedCapitalrepository, userId, roleId, companyId, CancellationToken.None);
            task.Wait();
            return task.Result;
        }

        [Transaction]
        public async Task<ISaveResult> SaveAsync(ISeedCapitalRepository seedCapitalRepository, int userId, int roleId,
            int companyId, CancellationToken token)
        {
            while (true) {
                if (IsValid) {
                    return await seedCapitalRepository.SaveSeedCapitalConversionAsync(this, userId, roleId, companyId, token);
                }

                var validationResult = Validate();
                if (IsValid) {
                    continue;
                }

                return new ResultErrorFactory().GetErrorResult(validationResult);
            }
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var result = new SeedCapitalConversionValidator().Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        #endregion
    }
}