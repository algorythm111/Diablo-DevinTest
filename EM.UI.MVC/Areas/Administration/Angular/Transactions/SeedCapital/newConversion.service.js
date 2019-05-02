(function() {
    "use strict";

    newConversionService.$inject = ["newConversionGateway", "$q", "uiAlertsService"];
    angular.module("admin.transactions.seedcapital").service("newConversionService", newConversionService);

    /** Default and constant values used by the New Issuance Service */
    var constants = {
        /** New issuance model default values */
        model: {
            /** Array of objects containing issuance details. Populated by the details controller */
            issuanceDetails: [],
            /** Will contain the issuances selected on the "Issuances" step of the new conversion wizard */
            selectedIssuances: []
        },
        options: {
            conversionSecurities: [],
            seedCapitalSecurities: []
        }
    };

    /**
     * Initalizes a new instance of the newConversionService service.
     * @constructor
     * @param {Object} newConversionGateway The gateway service providing access to seed capital issuance & conversion resources
     * @param {Object} $q Service that provides promise functionality
     */
    function newConversionService(newConversionGateway, $q, uiAlertsService) {
        this.$q = $q;
        /** Cache of participants displayed on the current page of the participants list page */
        this.displayedIssuances = [];
        this.gateway = newConversionGateway;
        this.isGridLoading = { active: true };
        this.isLoadingData = true;
        /** The view model used by issuance, details and confirm controllers. */
        this.model = constants.model;
        /** Whether or not an issuance was selected from the issuance list page */
        this.issuancesListTouched = false;
        /** Total issuances available; Used by the issuance list page */
        this.totalAvailableIssuances = 0;

        this.uiAlertsService = uiAlertsService;
        this.validator = {
            context: {
                confirmTabIsValid: true,
                conversionDetailsFormIsValid: true,
                detailsTabIsValid: true,
                issuanceTabIsValid: true,
                isValid: isValidationContextValid,
                persistTabErrors: false
            }
        };

        var svc = this;

        /**
         * Determines if the service model content is valid or not.
         * @returns {boolean} true if the model state is valid; otherwise false.
         */
        function isValidationContextValid() {
            return svc.validator.context.confirmTabIsValid &&
                svc.validator.context.detailsTabIsValid &&
                svc.validator.context.issuanceTabIsValid;
        }

        initializeSecurityOptions(svc, newConversionGateway);
    }

    /**
     * Calculates interest accrued to the specified date for a specific Seed Capital issuance.
     * @param {number} id The ID of the issuance to calculate interest for.
     * @param {Date} asOfDate Represents the date to calculate interest accrued to.
     */
    newConversionService.prototype.calculateInterestAccruedToDate = function(id, asOfDate) {
        var deferred = this.$q.defer(), svc = this;

        this.isLoadingData = true;
        this.gateway.calculateInterestAccruedToDatePromise(id, asOfDate)
            .then(function(result) {
                deferred.resolve(result);
            })
            .catch(function(error) {
                deferred.reject(error);
            })
            .finally(function() {
                svc.isLoadingData = false;
            });

        return deferred.promise;
    };

    /**
     * Gets a list of Seed Capital issuances for the current company optionally filtered by the specified
     * paramters.
     */
    newConversionService.prototype.getSeedCapitalIssuances = function(pageSize, pageNumber, asOfDate, filters, sort) {
        return this.gateway.getSeedCapitalIssuancesPromise(pageSize, pageNumber, asOfDate, filters, sort);
    };

    /**
     * Converts the currently selected issuances.
     * @returns A promise representing the eventual result of the operation.
     */
    newConversionService.prototype.convertSelectedIssuances = function() {
        var conversions = createSeedCapitalConversionData(this.model.issuanceDetails),
            deferred = this.$q.defer(),
            svc = this;

        this.isLoadingData = true;

        this.gateway.createSeedCapitalConversionsPromise(conversions)
            .then(function(result) {
                deferred.resolve(result);
            })
            .catch(function(error) {
                deferred.reject(error);
            })
            .finally(function() {
                svc.isLoadingData = false;
            });

        return deferred.promise;
    };

    /**
     * Utility function used to massage model data prior to sending the create/post request to web API.
     * @param {any} issuances An array of issuance model data to transform.
     */
    function createSeedCapitalConversionData(issuances) {
        var selectedIssuances = typeof issuances === "undefined" || issuances === null || issuances.length === 0
                                    ? []
                                    : issuances.filter(function(issuance) {
                                        return typeof issuance !== "undefined" &&
                                            issuance !== null &&
                                            typeof issuance.isSelected === "boolean" &&
                                            issuance.isSelected;
                                    });

        return selectedIssuances.map(function(issuance) {
            return {
                additionalConversionCost: issuance.additionalConversionCost,
                approvalDate: issuance.approvalDate,
                companyId: issuance.companyId,
                conversionDate: issuance.conversionDate,
                conversionInterest: issuance.conversionInterest,
                conversionInterestOverridden: issuance.conversionInterest !== issuance.calculatedConversionInterest,
                conversionResidual: issuance.conversionResidual(),
                conversionSecurityId: issuance.conversionSecurityId,
                debtIdNumber: issuance.debtIdNumber,
                discountPercentage: issuance.discountPercentage,
                discountPurchasePrice: issuance.discountPurchasePrice(),
                equityHolderId: issuance.equityHolderId,
                isSelected: issuance.isSelected,
                pricePerShare: issuance.pricePerShare,
                principal: issuance.principal,
                registeredOwnerName: issuance.equityHolderName,
                seedCapitalId: issuance.seedCapitalId,
                seedCapitalIssuanceId: issuance.id,
                totalConversionAmount: issuance.totalConversionAmount(),
                totalSharesConverted: issuance.conversionShares()
            };
        });
    }

    /**
     * Initializes the newConversionService options property using data obtained from a web service.
     */
    function initializeSecurityOptions(service, gateway) {
        gateway.getSeedCapitalOptionsPromise()
            .then(function(result) {
                service.options = angular.extend(constants.options,
                    {
                        conversionSecurities: gateway.convertToArray(result.conversionSecurities),
                        seedCapitalSecurities: gateway.convertToArray(result.seedCapitalSecurities)
                    });
            })
            .catch(function(error) {
                service.uiAlertsService.clearAlerts();
                service.uiAlertsService.createErrorAlert(error);
            })
            .finally(function() {
                service.isLoadingData = false;
            });
    }
})();
