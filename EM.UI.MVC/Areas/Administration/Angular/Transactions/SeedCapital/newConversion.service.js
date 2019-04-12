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
        //this.uiAlertsService = uiAlertsService;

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

        //#region public functions

        svc.calculateInterestAccruedToDate = function(id, asOfDate) {
            var deferred = svc.$q.defer();

            svc.isLoadingData = true;
            svc.gateway.calculateInterestAccruedToDatePromise(id, asOfDate)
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

        svc.convertSelectedIssuances = function() {
            var deferred = svc.$q.defer(),
                gateway = svc.gateway,
                conversionPromises = [],
                conversions = createSeedCapitalConversionData(svc.model.issuanceDetails);

            svc.isLoadingData = true;

            conversions.forEach(function(conversion) {
                conversionPromises.push(gateway.createSeedCapitalConversionPromise(conversion));
            });

            svc.$q.all(conversionPromises)
                .then(function(result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    deferred.resolve(result);
                })
                .catch(function(error) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                    deferred.reject(error);
                })
                .finally(function() {
                    svc.isLoadingData = false;
                });

            return deferred.promise;
        };

        svc.getSeedCapitalIssuances = function(pageSize, pageNumber, asOfDate, filters, sort) {
            return svc.gateway.getSeedCapitalIssuancesPromise(pageSize, pageNumber, asOfDate, filters, sort);
        };

        //#endregion

        //#region private functions

        function isValidationContextValid() {
            // TODO Requirements forthcoming for more robust conversion validation
            return svc.validator.context.confirmTabIsValid &&
                svc.validator.context.detailsTabIsValid &&
                svc.validator.context.issuanceTabIsValid;
        }

        initializeSecurityOptions(newConversionGateway, $q)
            .then(function(result) {
                svc.options = result;
            }).finally(function() {
                svc.isLoadingData = false;
            });

        //#endregion
    }

    function createSeedCapitalConversionData(issuances) {
        return issuances.map(function(issuance) {
            return {
                additionalConversionCost: issuance.additionalConversionCost,
                approvalDate: issuance.approvalDate,
                companyId: issuance.companyId,
                conversionDate: issuance.conversionDate,
                conversionInterest: issuance.conversionInterest,
                conversionResidual: issuance.conversionResidual(),
                conversionSecurityId: issuance.conversionSecurityId,
                debtIdNumber: issuance.debtIdNumber,
                discountPercentage: issuance.discountPercentage,
                discountPurchasePrice: issuance.discountPurchasePrice(),
                equityHolderId: issuance.equityHolderId,
                pricePerShare: issuance.pricePerShare,
                principal: issuance.principal,
                registeredOwnerName: issuance.equityHolderName,
                seedCapitalId: issuance.seedCapitalId,
                seedCapitalIssuanceId: issuance.id,
                totalConversionAmount: issuance.totalConversionAmount(),
                totalSharesConverted: issuance.conversionShares(),
                conversionInterestOverridden: issuance.conversionInterest !== issuance.calculatedConversionInterest
            };
        });
    }

    function initializeSecurityOptions(gateway, $q) {
        var deferred = $q.defer(), options = constants.options;

        gateway.getSeedCapitalOptionsPromise()
            .then(function(result) {
                options = angular.extend(options,
                    {
                        conversionSecurities: gateway.convertToArray(result.conversionSecurities),
                        seedCapitalSecurities: gateway.convertToArray(result.seedCapitalSecurities)
                    });

                deferred.resolve(options);
            })
            .catch(function(error) {
                deferred.reject(error);
            });

        return deferred.promise;
    }
})();
