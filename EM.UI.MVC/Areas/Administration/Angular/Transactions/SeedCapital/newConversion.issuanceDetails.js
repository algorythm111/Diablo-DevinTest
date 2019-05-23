(function() {
    "use strict";

    /** @constant */
    var constants = {
        convertibleDebtSecurityType: "Convertible Debt",
        safeSecurityType: "SAFE"
    };

    /**
     * A model object containing information related to a Seed Capital issuance conversion.

     * @typedef {Object} IssuanceDetails
     *
     * @property {boolean} conversionDateIsValid Gets a boolean value indicating whether or not the issuance conversion date is valid.
     * @property {number}  conversionInterestOverridden Indicates whether or not the system-calculated conversion interest {@link calculatedConversionInterest} was overridden by the user.
     * @property {boolean} conversionSharesOverridden Indicates whether or not the system-calculated total conversion shares was overridden by the user.
     * @property {boolean} isSafeSecurityType Indicates whether or not the security type of this issuance is 'SAFE'.
     * @property {number}  pricePerShare Gets the price per share of stock that this issuance would convert into.
     *
     * @function calculateTotalConversionShares Calculates the total number of conversion shares for the issuance.
     * @function conversionInterest Gets the amount of interest in terms of dollars rounded to the nearest cent that will be factored into the conversion.
     * @function conversionResidual Computes the dollar amount that couldn't be converted into whole shares.
     * @function conversionShares Gets or sets the total number of shares that will be converted.
     * @function discountPurchasePrice Computes a value representing the discounted price per share without rounding or truncation.
     * @function discountPurchasePriceFixed Computes the discounted purchase price per share in terms of dollars rounded to the nearest cent.
     * @function totalConversionAmount Computes the total dollar amount (principal + {@link conversionInterest}) of the conversion without rounding or truncation.
     * @function totalConversionAmountFixed Computes the total conversion amount in terms of dollars rounded to the nearest cent.
     */

    /**
     * Creates a new IssuanceDetails object.
     * @param {Object} issuance Seed Capital issuance object containing the data used to create the detailed
     * conversion issuance object.
     * @constructor
     */
    function IssuanceDetails(issuance) {
        var now = new Date();

        // set securityType property first as its value is used to compute other properties
        this.securityType = issuance.seedCapital.securityType;

        // Psuedo-property (functions as getter/setter) backing fields
        this.totalConversionInterest = typeof issuance.interestAccruedToDate === "number" ? issuance.interestAccruedToDate : 0;
        this.totalConversionShares = typeof issuance.estimatedConversionSharesToDate === "number"
            ? issuance.estimatedConversionSharesToDate
            : 0;

        // Following two properties store system-calculated interest and conversion shares values. It's
        // important to prevent any changes to them other than system-calculated (as opposed to user made
        // changes) as they're used to flag a conversion for interest and/or share amount overrides
        this.calculatedConversionInterest = this.totalConversionInterest;
        this.calculatedConversionShares = this.totalConversionShares;

        this.additionalConversionCost = typeof issuance.additionalConversionCost === "number"
            ? issuance.additionalConversionCost
            : typeof issuance.seedCapital.additionalConversionCostPerShare === "number"
                ? issuance.seedCapital.additionalConversionCostPerShare
                : 0;
        this.approvalDate = issuance.approvalDate;
        this.companyId = issuance.companyId;
        this.conversionDate = typeof issuance.conversionDate !== "undefined" && typeof issuance.conversionDate.setHours === "function"
            ? new Date(issuance.conversionDate.setHours(0, 0, 0))
            : new Date(now.setHours(0, 0, 0));
        this.conversionSecurityId = issuance.conversionSecurityId;
        this.conversionSecurityName = issuance.conversionSecurityName;
        this.debtIdNumber = issuance.debtIdNumber;
        this.debtMaturityDate = typeof issuance.debtMaturityDate !== "undefined" && typeof issuance.debtMaturityDate.setHours === "function"
            ? issuance.debtMaturityDate
            : this.isSafeSecurityType
                ? new Date(1000000000000000)
                : new Date(issuance.debtMaturityDate);
        this.discountPercentage = typeof issuance.discountPercentage === "number"
            ? issuance.discountPercentage >= 1
                ? issuance.discountPercentage / 100
                : issuance.discountPercentage
            : 0;
        this.equityHolderName = issuance.equityHolder.displayName;
        this.equityHolderId = issuance.equityHolderId > 0 ? issuance.equityHolderId : issuance.equityHolder.id;
        this.interestRate = this.isSafeSecurityType ? null : issuance.interestRate;
        this.interestStartDate = typeof issuance.interestStartDate !== "undefined" && typeof issuance.interestStartDate.setHours === "function"
            ? issuance.interestStartDate
            : this.isSafeSecurityType
                ? new Date(-1000000000000000)
                : new Date(issuance.interestStartDate);
        this.isSelected = typeof issuance.isSelected === "boolean" ? issuance.isSelected : true;
        this.pricePerShare = typeof issuance.conversionPrice === "number"
            ? issuance.conversionPrice
            : issuance.seedCapital.conversionPrice;
        this.principal = issuance.debtIssued;
        this.seedCapitalId = issuance.seedCapitalId;
        this.seedCapitalIssuanceId = issuance.id;
    }

    Object.defineProperties(IssuanceDetails.prototype, {
        conversionDateIsValid: {
            enumerable: true,
            get: function() {
                return (typeof this.conversionDate !== "undefined" && typeof this.conversionDate.setHours === "function") ||
                    (this.conversionDate >= this.interestStartDate && this.conversionDate <= this.debtMaturityDate);
            }
        },
        conversionInterestOverridden: {
            enumerable: true,
            get: function() {
                return !this.isSafeSecurityType && Number(this.calculatedConversionInterest.toFixed(2)) !== this.conversionInterest();
            }
        },
        conversionSharesOverridden: {
            enumberable: true,
            get: function() {
                return this.conversionShares() !== Math.floor(this.calculatedConversionShares);
            }
        },
        isSafeSecurityType: {
            enumerable: true,
            get: function() {
                return typeof this.securityType === "string" && this.securityType.trim() === constants.safeSecurityType;
            }
        }
    });

    /**
     * Calculates the total number of conversion shares for the issuance.
     * @returns {number | null} A whole number representing the total number of shares that will be
     * converted; if the total shares to convert can't be calculated, null is returned.
     */
    IssuanceDetails.prototype.calculateTotalConversionShares = function() {
        var computedTotalConversionShares, computedTotalConversionSharesRaw;
        try {
            computedTotalConversionSharesRaw = this.totalConversionAmountFixed() / this.discountPurchasePriceFixed();
            computedTotalConversionShares = isNaN(computedTotalConversionSharesRaw) ? null : computedTotalConversionSharesRaw > 0
                ? computedTotalConversionSharesRaw
                : 0;
        } catch (error) {
            computedTotalConversionShares = null;
        }

        return computedTotalConversionShares;
    };

    /**
     * Gets or sets the amount of interest in terms of dollars rounded to the nearest cent that will be
     * factored in to the conversion.
     * @param {number} interest An optional parameter used to set the conversion interest value. If
     * not specified the function simply returns the current conversion interest value.
     * @returns {number} A value representing the interest accrued for the associated issuance.
     */
    IssuanceDetails.prototype.conversionInterest = function(interest) {
        if (this.isSafeSecurityType) {
            return null;
        }

        if (typeof interest === "undefined" || interest === null) {
            return Number(this.totalConversionInterest.toFixed(2));
        }

        var interestAsRawNumber = typeof interest === "number" ? interest : Number(interest);

        if (this.totalConversionInterest !== interestAsRawNumber) {
            this.totalConversionInterest = interestAsRawNumber;

            var calculatedConversionShares = this.calculateTotalConversionShares();
            this.calculatedConversionShares = calculatedConversionShares;
            this.conversionShares(calculatedConversionShares);
        }

        return Number(this.totalConversionInterest.toFixed(2));
    };

    /**
     * Computes the dollar amount that couldn't be converted into whole shares.
     * @returns {number} The residual dollar amount that will be left over following a conversion.
     */
    IssuanceDetails.prototype.conversionResidual = function() {
        var discountPurchasePrice = this.discountPurchasePriceFixed(),
            residualFractionalShare = (this.totalConversionAmountFixed() / discountPurchasePrice) - this.conversionShares(),
            computedResidualDollars = residualFractionalShare > 0
                ? residualFractionalShare * discountPurchasePrice
                : 0;
        return computedResidualDollars;
    };

    /**
     * Gets or sets the total number of shares that will be converted.
     * @param {number} shares An optional value representing the total number of shares to that will be converted.
     * @returns {number} The total whole number of shares that will be converted.
     */
    IssuanceDetails.prototype.conversionShares = function(shares) {
        if (typeof shares === "undefined" || shares === null) {
            return Math.floor(this.totalConversionShares);
        }

        var sharesAsRawNumber = typeof shares === "number" ? shares : Number(shares);

        if (!isNaN(sharesAsRawNumber) && this.totalConversionShares !== sharesAsRawNumber) {
            this.totalConversionShares = sharesAsRawNumber;
        }

        return Math.floor(this.totalConversionShares);
    };

    /**
     * Computes the discounted purchase price per share without rounding or truncation.
     * @returns {number} The discounted purchase price value without truncating any decimal places.
     */
    IssuanceDetails.prototype.discountPurchasePrice = function() {
        var computedPurchasePrice = this.pricePerShare - (this.pricePerShare * this.discountPercentage);
        return computedPurchasePrice > 0 ? computedPurchasePrice : 0;
    };

    /**
     * Computes the discounted purchase price per share and rounds it to the nearest cent.
     * @returns {number} The discounted purchase price rounded to the nearest cent.
     */
    IssuanceDetails.prototype.discountPurchasePriceFixed = function() {
        return Number(this.discountPurchasePrice().toFixed(2));
    };

    /**
     * Computes the total conversion amount in terms of dollars without rounding or truncation.
     * @returns {number} The total conversion amount value without truncating any decimal places.
     */
    IssuanceDetails.prototype.totalConversionAmount = function() {
        var conversionInterest = this.conversionInterest(),
            interest = this.isSafeSecurityType ? 0 : conversionInterest > this.totalConversionInterest
                ? conversionInterest
                : this.totalConversionInterest,
            interestPlusPrincipalAndCosts = this.principal + interest - this.additionalConversionCost;

        return interestPlusPrincipalAndCosts > this.principal ? interestPlusPrincipalAndCosts : this.principal;
    };

    /**
     * Computes the total conversion amount in terms of dollars rounded to the nearest cent.
     * @returns {number} The total conversion amount in dollars rounded to the nearest cent.
     */
    IssuanceDetails.prototype.totalConversionAmountFixed = function() {
        var totalConversionAmount = this.totalConversionAmount();
        return totalConversionAmount > this.principal ? Number(totalConversionAmount.toFixed(2)) : this.principal;
    };

    angular.module("admin.transactions.seedcapital").factory("issuanceDetails", function() { return IssuanceDetails; });
})();
