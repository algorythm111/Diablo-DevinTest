(function() {
    "use strict";

    angular.module("admin.transactions.seedcapital").factory("issuanceDetails",
        function() {
            return IssuanceDetails;
        });

    var constants = {
        convertibleDebtSecurityType: "Convertible Debt",
        safeSecurityType: "SAFE"
    };

    /**
     * Creates a new IssuanceDetails object.
     * @param {Object} issuance Seed Capital issuance object containing the data used to create the detailed
     * conversion issuance object.
     * @constructor
     */
    function IssuanceDetails(issuance) {
        var now = new Date();
        var interestAccruedToDate = typeof issuance.interestAccruedToDate === "undefined" ||
                                        issuance.interestAccruedToDate === null
                                        ? 0
                                        : Number(issuance.interestAccruedToDate);
        // set securityType property first as its value is used to compute other properties
        this.securityType = issuance.seedCapital.securityType;

        this.additionalConversionCost = angular.isNumber(issuance.additionalConversionCost)
                                        ? Number(issuance.additionalConversionCost)
                                        : angular.isNumber(issuance.seedCapital.additionalConversionCostPerShare)
                                          ? Number(issuance.seedCapital.additionalConversionCostPerShare)
                                          : 0;
        this.approvalDate = issuance.approvalDate;
        this.companyId = issuance.companyId;
        this.conversionDate = angular.isDate(issuance.conversionDate)
                              ? new Date(issuance.conversionDate.setHours(0, 0, 0))
                              : new Date(now.setHours(0, 0, 0));
        this.conversionInterest = this.isSafeSecurityType() ? null : Number(interestAccruedToDate.toFixed(2));
        this.conversionSecurityId = issuance.conversionSecurityId;
        this.conversionSecurityName = issuance.conversionSecurityName;
        this.debtIdNumber = issuance.debtIdNumber;
        this.debtMaturityDate = angular.isDate(issuance.debtMaturityDate)
                                ? issuance.debtMaturityDate
                                : this.isSafeSecurityType()
                                  ? new Date(1000000000000000)
                                  : new Date(issuance.debtMaturityDate);
        this.discountPercentage = angular.isNumber(issuance.discountPercentage)
                                  ? issuance.discountPercentage / 100
                                  : 0;
        this.equityHolderName = issuance.equityHolder.displayName;
        this.equityHolderId = issuance.equityHolderId > 0 ? issuance.equityHolderId : issuance.equityHolder.id;
        this.id = issuance.id;
        this.interestAccruedToDate = this.isSafeSecurityType() ? null : interestAccruedToDate;
        this.interestRate = this.isSafeSecurityType() ? null : issuance.interestRate;
        this.interestStartDate = angular.isDate(issuance.interestStartDate)
                                 ? issuance.interestStartDate
                                 : this.isSafeSecurityType()
                                   ? new Date(-1000000000000000)
                                   : new Date(issuance.interestStartDate);
        this.isSelected = typeof issuance.isSelected === "boolean" ? issuance.isSelected : true;
        this.pricePerShare = angular.isNumber(issuance.conversionPrice)
                             ? issuance.conversionPrice
                             : issuance.seedCapital.conversionPrice;
        this.principal = issuance.debtIssued;
        this.seedCapitalId = issuance.seedCapitalId;

        this.totalInterestAccrued = interestAccruedToDate;
    }

    /**
     * Computes the dollar amount that couldn't be converted into whole shares.
     * @returns {number} The residual dollar amount that will be left over following a conversion.
     */
    IssuanceDetails.prototype.conversionResidual = function() {
        var computedTotal = (this.totalConversionAmount() / this.discountPurchasePrice()),
            residualShares = computedTotal - this.conversionShares(),
            computedResidualDollars = residualShares > 0
                                          ? residualShares * this.discountPurchasePrice()
                                          : 0;
        return computedResidualDollars;
    };

    /**
     * Determines whether or not the issuance conversion date is valid.
     * @returns {boolean} true is the conversion date is valid; otherwise false.
     */
    IssuanceDetails.prototype.conversionDateIsValid = function() {
        return angular.isDate(this.conversionDate) && (this.isSafeSecurityType() ||
            (this.conversionDate >= this.interestStartDate &&
             this.conversionDate <= this.debtMaturityDate));
    };

    /**
     * Computes the total number of shares that will be converted.
     * @returns {number} The nearest whole number of shares that will be converted to long shares.
     */
    IssuanceDetails.prototype.conversionShares = function() {
        var computedValue = this.totalConversionAmount() / this.discountPurchasePrice();
        return computedValue > 0 ? Math.floor(computedValue) : 0;
    };

    /**
     * Computes the discounted purchase price value without rounding or truncation.
     * @returns {number} The discounted purchase price value without truncating any decimal places.
     */
    IssuanceDetails.prototype.discountPurchasePrice = function() {
        var computedValue = this.pricePerShare - (this.pricePerShare * this.discountPercentage);
        return computedValue > 0 ? computedValue : 0;
    };

    /**
     * Returns a value indicating whether or not the security type of this issuance is 'SAFE' or not.
     * @returns {boolean} true if the security type of the current issuance is 'SAFE'; otherwise, false.
     */
    IssuanceDetails.prototype.isSafeSecurityType = function() {
        return typeof this.securityType === "string" && this.securityType.trim() === constants.safeSecurityType;
    };

    /**
     * Comutes the total conversion amount value without rounding or truncation.
     * @returns {number} The total conversion amount value without truncating any decimal places.
     */
    IssuanceDetails.prototype.totalConversionAmount = function() {
        var interest = this.conversionInterest > this.totalInterestAccrued
                           ? this.conversionInterest
                           : this.totalInterestAccrued,
            computedValue = this.principal + interest - this.additionalConversionCost;
        return computedValue > this.principal ? computedValue : this.principal;
    };
})();
