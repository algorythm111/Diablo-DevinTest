(function () {
    "use strict";

    newIssuanceService.$inject = ["newIssuanceGateway", "newIssuanceValidationService", "$q"];
    angular.module("admin.transactions.seedcapital").service("newIssuanceService", newIssuanceService);

    /** Default and constant values used by the New Issuance Service */
    var constants = {
        /** New issuance model default values */
        model: {
            conversionSecurity: {},
            grantActionSetupCode: 0,
            grantPackageCode: null,
            /** Array of objects containing issuance details per participant; used in the confirm step of the wizard */
            participantIssuanceDetails: [],
            /** Will contain the seed capital security object when selected in the details step. */
            securityIssued: {},
            /** Will be the seed capital ID selected by the user in the details step. */
            seedCapitalId: -1,
            /** Will contain the participants selected on the list page in the "participants" step of the new issuance wizard */
            selectedParticipants: [],
            /** Default special instructions value */
            specialInstructionsCode: 0
        },
        /** Static data used for populating view select elements, lists, and other options for a user to select from. */
        options: {
            conversionSecurities: [],
            grantActionSetup: [],
            grantPackageCodes: [],
            seedCapitalList: [],
            specialInstructions: []
        },
        /**
         * Seed Capital security type to issuance type mappings where the keys are the security types and the values
         * are the associated issuance type.
         */
        securityTypeToIssueTypeMappings: {
            "Convertible Debt": "Convertible Debt Issuance",
            "SAFE": "SAFE Issuance"
        }
    };

    /**
     * Initalizes a new instance of the newIssuanceService service.
     * @constructor
     * @param {Object} newIssuanceGateway The gateway service providing access to new Seed Capital issuance resources; Injected by AngularJS
     * @param {Object} newIssuanceValidationService The service that provides client-side validation; Injected by AngularJS
     * @param {Object} $q Service that provides promise functionality; Injected by AngularJS
     */
    function newIssuanceService(newIssuanceGateway, newIssuanceValidationService, $q) {
        this.$q = $q;
        /** Cache of participants displayed on the current page of the participants list page */
        this.displayedParticipants = [];
        this.gateway = newIssuanceGateway;
        this.isGridLoading = { active: true };
        this.isLoadingData = true;
        /**
         * The view model used by participants, details and confirm controllers.
         * This object (in part or whole) will be sent to the server for creating/updated new issuances.
         */
        this.model = constants.model;
        /** Whether or not a participant was selected from the participants list page */
        this.participantsListTouched = false;
        /** Total participants available; Used by the participants list page */
        this.totalAvailableParticipants = 0;
        /** Validation service/context */
        this.validator = newIssuanceValidationService;

        //#region private functions

        var svc = this;
        initializeAwardAndSecurityOptions(newIssuanceGateway, $q)
            .then(function(result) {
                svc.options = result;
            })
            .finally(function() {
                svc.isLoadingData = false;
            });

        //#endregion
    }

    newIssuanceService.prototype.createSeedCapitalTransactions = function() {
        var deferred = this.$q.defer(),
            self = this,
            transactions = createSeedCapitalTransactionData(this.model);

        self.isLoadingData = true;

        this.gateway.createSeedCapitalTransactionsPromise(transactions)
            .then(function(result) {
                deferred.resolve(result);
            })
            .catch(function(error) {
                deferred.reject(error);
            })
            .finally(function() {
                self.isLoadingData = false;
            });

        return deferred.promise;
    };

    newIssuanceService.prototype.getParticipantsList = function(pageSize, pageNumber, asOfDate, filters, sort) {
        return this.gateway.getParticipantsListPromise(pageSize, pageNumber, asOfDate, filters, sort);
    };

    newIssuanceService.prototype.getParticipantsListFilters = function() {
        var deferred = this.$q.defer(), formatFunction = this.gateway.convertToArray;

        this.getParticipantsListOptions()
            .then(function(result) {
                var filters = [
                    {
                        id: "equityHolderInfo.securityHolderCategory",
                        value: formatParticipantFilterValue(result.securityHolderCategories, formatFunction)
                    },
                    {
                        id: "equityHolderInfo.compensationSource",
                        value: formatParticipantFilterValue(result.compensationSources, formatFunction)
                    },
                    {
                        id: "equityHolderInfo.exerciseTaxTreatment", 
                        value: formatParticipantFilterValue(result.exerciseTaxTreatments, formatFunction)
                    },
                    {
                        id: "equityHolderInfo.expatriateTaxStatus", 
                        value: formatParticipantFilterValue(result.expatriateTaxStatuses, formatFunction)
                    },
                    {
                        id: "equityHolderInfo.homeCountry", 
                        value: formatParticipantFilterValue(result.homeCountries, formatFunction)
                    },
                    {
                        id: "equityHolderInfo.hostCountry",
                        value: formatParticipantFilterValue(result.hostCountries, formatFunction)
                    },
                    { id: "equityHolderCompanyInfo.relationship", value: ["Employee", "Non-Employee"] },
                    { id: "equityHolderCompanyInfo.status", value: ["Active", "Terminated"] },
                    {
                        id: "equityHolderCompanyInfo.branch", 
                        value: formatParticipantFilterValue(result.branches, formatFunction)
                    },
                    {
                        id: "equityHolderCompanyInfo.section",
                        value: formatParticipantFilterValue(result.sections, formatFunction)
                    },
                    {
                        id: "equityHolderCompanyInfo.subsidiary", 
                        value: formatParticipantFilterValue(result.subsidiaries, formatFunction)
                    },
                    { 
                        id: "equityHolderCompanyInfo.taxEntityCode", 
                        value: formatParticipantFilterValue(result.taxEntities, formatFunction)
                    },
                    {
                        id: "equityHolderCompanyInfo.experienceGroup", 
                        value: formatParticipantFilterValue(result.experienceGroups, formatFunction)
                    },
                    { 
                        id: "equityHolderCompanyInfo.terminationType", 
                        value: formatParticipantFilterValue(result.terminationTypes, formatFunction)
                    },
                    { id: "equityHolderCompanyInfo.isBlackoutInsider", value: ["Yes", "No"] },
                    { id: "equityHolderCompanyInfo.isSection16Insider", value: ["Yes", "No"] },
                    { id: "equityHolderCompanyInfo.isOfficer", value: ["Yes", "No"] },
                    { id: "equityHolderCompanyInfo.isNamedExecutive", value: ["Yes", "No"] },
                    { id: "equityHolderCompanyInfo.isOver10PercentOwner", value: ["Yes", "No"] },
                    { id: "equityHolderCompanyInfo.isDirector", value: ["Yes", "No"] }
                ];

                deferred.resolve(filters);
            });

        return deferred.promise;
    };

    newIssuanceService.prototype.getParticipantsListOptions = function() {
        return this.gateway.getParticipantsListOptionsPromise();
    };

    //#region private utility functions

    function createSeedCapitalTransactionData(model) {
        var isSecurityTypeSafe = model.securityIssued.securityType.toLowerCase().trim() === "safe",
            transactions = [];

        model.participantIssuanceDetails.forEach(function(participant) {
            if (participant.isSelected) {
                transactions.push({
                    additionalConversionCost: model.securityIssued.additionalConversionCost,
                    boardApprovalDate: new Date(model.securityIssued.boardApprovalDate),
                    conversionPrice: model.securityIssued.conversionPrice,
                    conversionSecurityId: model.conversionSecurity.id,
                    dateIssued: participant.issueDate,
                    debtMaturityDate: isSecurityTypeSafe ? null : new Date(model.securityIssued.debtMaturityDate),
                    discountPercentage: participant.discountPercentage,
                    equityHolderId: participant.id,
                    errorInfo: null,
                    grantActionSetupCode: model.grantActionSetupCode,
                    grantPackageCode: model.grantPackageCode,
                    interestPaymentMethod: isSecurityTypeSafe ? null : model.securityIssued.interestPaymentMethod,
                    interestRate: isSecurityTypeSafe ? null : participant.interestRate,
                    interestRateVariesOverTime: isSecurityTypeSafe
                                                    ? false
                                                    : model.securityIssued.interestRateVariesOverTime,
                    interestStartDate: isSecurityTypeSafe ? null : model.interestStartDate,
                    issuanceType: getIssuanceTypeFromSecurityType(model),
                    principalIssued: participant.debtIssued,
                    registeredName: participant.name.trim(),
                    seedCapitalId: model.securityIssued.id,
                    specialInstructionsCode: model.specialInstructionsCode,
                    valuationCap: model.valuationCap
                });
            }
        });

        return transactions;
    }

    /**
     * Gets the issuance type based on the associated Seed Capital security type
     * @param {any} model The view model containing new issuance data.
     */
    function getIssuanceTypeFromSecurityType(model) {
        var key, securityType = model.securityIssued.securityType.trim();
        
        for (key in constants.securityTypeToIssueTypeMappings) {
            if (constants.securityTypeToIssueTypeMappings.hasOwnProperty(key)) {
                if (securityType === key) {
                    return constants.securityTypeToIssueTypeMappings[key];
                }
            }
        }

        return securityType;
    }

    /**
     * Formats the specified option object for use in a list page column filter.
     * @param {Object} option The object containing key/value pairs whose values will be the filter values
     * for the associated column.
     * @param {Funcion} formatFunction A function that pre-processes the option object so that each value is
     * in the expected 'id' and 'value' property format.
     * @returns {Array<string>} An array of strings representing the values that can be filtered on for the
     * associated column.
     */
    function formatParticipantFilterValue(option, formatFunction) {
        var filterValues = [];
        formatFunction(option).forEach(function(item) {
            filterValues.push(item.value);
        });
        return filterValues;
    }

    function initializeAwardAndSecurityOptions(gateway, $q) {
        var deferred = $q.defer(), options = constants.options;

        gateway.getSeedCapitalOptionsPromise()
            .then(function(result) {
                options = angular.extend(options,
                    {
                        conversionSecurities: gateway.convertToArray(result.conversionSecurities),
                        grantActionSetup: gateway.convertToArray(result.grantActionSetup),
                        grantPackageCodes: gateway.convertToArray(result.grantPackageCodes),
                        seedCapitalList: result.seedCapitalSecurities,
                        specialInstructions: gateway.convertToArray(result.specialInstructions)
                    });

                deferred.resolve(options);
            })
            .catch(function(data) {
                deferred.reject(data);
            });

        return deferred.promise;
    }

    //#endregion
})();
