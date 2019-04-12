"use strict";
(function() {
    angular.module("settings.securities").factory("variableInterestRate", function() {
        return VariableInterestRate;
    });

    //#region VarriableInterestRate 'class'

    /**
     * Initializes a new VariableInterestRate object.
     * @constructor
     * @param {Date | string} from A date, string containing a date or any other date-like 
     * object representing the start date of the variable interest rate period. A Moment
     * object is created using this parameter's value.
     * @param {Date | string} to A date, string containing a date or any other date-like
     * object representing the start date of the variable interest rate period. A Moment
     * object is created using this parameter's value.
     * @param {number} rate The interest rate.
     * @param {number} securityId Optional parameter; The unique ID of the associated security.
     */ // ReSharper disable once InconsistentNaming
    function VariableInterestRate(from, to, rate, securityId) {
        this.from = moment(from);
        this.rate = rate;
        this.to = moment(to);

        if (angular.isDefined(securityId)) {
            this.securityId = securityId;
        } else {
            this.securityId = -1;
        }
    }

    //#region public instance functions

    /**
     * Gets the total number of days in the current variable interest rate's period.
     * @returns {number} The total number of days represented by the current variable
     * interest rate's period.
     */
    VariableInterestRate.prototype.days = function() {
        return this.to.diff(this.from, "days") + 1;
    };

    /**
     * Determines whether or not the specified variable interest rate object is
     * equal to the current variable interest rate object.
     * @param {VariableInterestRate} rate The rate object to compare with the current instance.
     * @returns {boolean} true if the two rates are equal; otherwise false.
     */
    VariableInterestRate.prototype.equals = function(rate) {
        if (typeof this !== typeof rate || typeof rate === "undefined" || rate === null) {
            return false;
        }
        return this.from.isSame(rate.from) && this.to.isSame(rate.to);
    };

    /**
     * Determines if the current variable interest rate object's effective date/period is valid.
     * @returns {boolean} true if the current variable interest rate object's period is valid;
     * otherwise, false.
     */
    VariableInterestRate.prototype.isValidPeriod = function() {
        return this.from.isBefore(this.to);
        //return this.from.isBefore(this.to) && !this.from.isSame(this.to);
    };

    /**
     * Determines whether or not the specified variable interest rate's from or to date overlaps
     * with the specified variable interest rate's period.
     * @param {VariableInterestRate} rate
     */
    VariableInterestRate.prototype.overlaps = function(rate) {
        if (typeof this !== typeof rate || typeof rate === "undefined" || rate === null) {
            return false;
        }

        var newPeriodComesAfter = rate.from.isAfter(this.to) && rate.to.isAfter(this.to),
            newPeriodComesBefore = rate.from.isBefore(this.from) && rate.to.isBefore(this.from);

        return !newPeriodComesAfter && !newPeriodComesBefore;
    };

    //#endregion

    //#region static functions

    /**
     * Determines whether or not the specified array of variable interest rates contain
     * gaps of one day or more in their from/to dates.
     * @param {Array<VariableInterestRate>} rates The array of variable interest rates to check.
     * @returns {boolean} true if the specified rates array contains gaps; otherwise false.
     */
    VariableInterestRate.containGaps = function(rates) {
        return VariableInterestRate.minMaxDays(rates) !== VariableInterestRate.totalDays(rates);
    };

    /**
     * Gets the latest 'to' date given the specified array of variable interest rates.
     * @param {Array<VariableInterestRate>} rates The array of variable interest rates to get
     * the latest 'to' date from.
     * @returns {Moment | null} The latest date as a Moment object out of all 'to' properties
     * in the specified variable interest rates array. Null if rates is empty or undefined.
     */
    VariableInterestRate.maxTo = function(rates) {
        if (typeof rates === "undefined" || rates === null || rates.length === 0) {
            return null;
        }

        var toMoments = rates.map(function(rate) {
            return rate.to;
        });

        return moment.max(toMoments);
    };

    /**
     * Gets the earliest 'from' date given the specified array of variable interest rates.
     * @param {Array<VariableInterestRate>} rates The array of variable interest rates to get
     * the earliest 'from' date from.
     * @returns {Moment | null} The earliest date as a Moment object out of all 'from' properties
     * in the specified variable interest rates array. Null if rates is empty or undefined.
     */
    VariableInterestRate.minFrom = function(rates) {
        if (typeof rates === "undefined" || rates === null || rates.length === 0) {
            return null;
        }

        var fromMoments = rates.map(function(rate) {
            return rate.from;
        });

        return moment.min(fromMoments);
    };

    /**
     * Gets the total number of days between the earliest 'from' value and the latest 'to' value
     * in the specified array of variable interest rates.
     * @param {Array<VariableInterestRate>} rates The array of variable interest rates to get
     * the total number of days between the earliest 'from' and latest 'to' properties from.
     * @returns {number} The total number of days between the earliest 'from' value and the latest
     * 'to' value in the specified array of variable interest rates.
     */
    VariableInterestRate.minMaxDays = function(rates) {
        if (typeof rates === "undefined" || rates === null || rates.length === 0) {
            return 0;
        }

        return VariableInterestRate.maxTo(rates)
            .diff(VariableInterestRate.minFrom(rates), "days") +
            1;
    };

    /**
     * Utility function used to sort variable interest rate objects.
     * @param {VariableInterestRate} rateOne The 'left' variable interest rate object to compare.
     * @param {VariableInterestRate} rateTwo The 'right' variable interest rate object to compare.
     * @returns {number} -1 if rateOne comes before rateTwo; 1 if rateOne comes after rateTwo; 0
     * if rateOne equals rateTwo.
     */
    VariableInterestRate.sorter = function(rateOne, rateTwo) {
        if (rateOne.from.isBefore(rateTwo.from)) {
            return -1;
        }

        if (rateOne.from.isAfter(rateTwo.from)) {
            return 1;
        }

        return 0;
    };

    /**
     * Gets the combined total number of days in each period (from/to dates) given the specified
     * array of variable interest rates.
     * @param {Array<VariableInterestRate>} rates The array of variable interest rates to get
     * the total number of days from.
     * @returns {number} The total number of days in each period of the specified array of
     * variable interest rates.
     */
    VariableInterestRate.totalDays = function(rates) {
        var index, result = 0;

        if (typeof rates === "undefined" || rates === null || rates.length === 0) {
            return result;
        }

        for (index = 0; index < rates.length; index++) {
            result += rates[index].days();
        }
        return result;
    };

    //#endregion

    //#endregion
})();
