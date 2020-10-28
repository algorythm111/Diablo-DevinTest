"use strict";
(function () {
    angular.module("settings.securities").service("securitySvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["securityGatewaySvc", "gatewaySvc", "$q", "uiAlertsService", "seedCapitalGateway", "variableInterestRate", "$localStorage"];

    // Contants used for populating select/option elements that are candidates for
    // moving to /em/api/securities/securityoptions response
    var constants = {
        accrualDaysTypes: [
            { id: "0", value: "" },
            { id: "1", value: "360" },
            { id: "2", value: "365" }
        ],
        // these should get moved to db in bs__lookup_value with a bs__lookup_category
        // legacy would need to be changed and existing data changed to the lookup category for all databases
        dividendsAccrualFrequencyTypes: [
            { id: "Annually", value: "Annually" },
            { id: "Semiannually", value: "Semiannually" },
            { id: "Quarterly", value: "Quarterly" },
            { id: "Monthly", value: "Monthly" },
            { id: "Daily", value: "Daily" },
            { id: "N/A", value: "NA" }
        ],
        // these should get moved to db in bs__lookup_value with a bs__lookup_category
        // legacy would need to be changed and existing data changed to the lookup category for all databases
        dividendsPaidUponTypes: [
            { id: "Neither", value: "Neither" },
            { id: "Liquidation", value: "Liquidation" },
            { id: "Conversion", value: "Conversion" },
            { id: "Both", value: "Both" }
        ],
        fractionalSharePayoutMethods: [
            { id: "1", value: "Cash Payout" }
        ],
        interestCalculationFrequencies: [
            { id: "0", value: "" },
            { id: "4", value: "Annually" },
            { id: "1", value: "Monthly" },
            { id: "2", value: "Quarterly" },
            { id: "3", value: "Semi-Annually" }
        ],
        interestPaymentMethods: [
            { id: "0", value: "" },
            { id: "1", value: "Accrued" },
            { id: "2", value: "Paid in Cash" }
        ]
    };

    function svcFn(securityGatewaySvc, gatewaySvc, $q, uiAlertsService, seedCapitalGateway, variableInterestRate, $localStorage) {
        var svc = this;

        // data structures of the whole security
        svc.isInitialized = { initialized: false };
        svc.securityList = [];
        svc.securityDetail = {};
        // we track which security ID we are on
        svc.securityId = 0;
        svc.securityOptions = {};
        // seedCapital is the object containing the model values related to SAFE/Convertible Debt
        svc.seedCapital = {};
        svc.isCreatingNewSecurity = false;

        svc.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        svc.formatShareNumber = function () {
            return 'formatNumberLocale:' + svc.sharePrecision;
        }

        svc.validationContext = {
            activeForm: "General",      // which form are we looking at?
            authsharesForm: true,
            blackoutPeriodsForm: true,
            generalForm: true,
            isValid: function () {
                return svc.validationContext.activeForm === "SeedCapital"
                    ? svc.validationContext.seedCapitalForm
                    : svc.validationContext.generalForm
                    && svc.validationContext.authsharesForm
                    && svc.validationContext.splitsForm
                    && svc.validationContext.blackoutPeriodsForm
                    && svc.validationContext.rightsForm;
            },
            newVariableInterestRateForm: true,
            persistTabErrors: false,    // should the tabs stay an ugly red due to errors?
            seedCapitalForm: true,
            splitsForm: true,
            rightsForm: true,
        };

        svc.securitiesTypes =
            [
                { value: "Common Stock", type: "standard" },
                { value: "Preferred Stock - Convertible", type: "standard" },
                { value: "Preferred Stock - Nonconvertible", type: "standard" },
                { value: "Convertible Debt", type: "seedCapital" },
                { value: "SAFE", type: "seedCapital" }
            ];

        // VariableInterestRate constructor exposed on service object
        svc.VariableInterestRate = variableInterestRate;

        // #region exposed/public functions
        svc.changeSecurityType = function (newTypeSelected, oldTypeSelected) {
            // standard securities are saved in a different table from seed capital
            // do not allow changing an existing standard security to a seed capital or vice versa
            if (angular.isDefined(svc.securityDetail.id)) {
                uiAlertsService.clearAlerts();
                var newType = "";
                var oldType = "";
                svc.securitiesTypes.forEach(function (item) {
                    if (newTypeSelected.toLowerCase() === item.value.toLowerCase()) {
                        newType = item.type;
                        console.log("new type: " + newType);
                    }
                    if (oldTypeSelected.toLowerCase() === item.value.toLowerCase()) {
                        oldType = item.type;
                        console.log("old type: " + oldType);
                    }
                });
                if (newType !== oldType) {
                    uiAlertsService.addNewAlert({
                        message: "These security types are not interchangeable",
                        type: "danger"
                    });
                    svc.securityDetail.securityType = oldTypeSelected;
                }
            }
        };

        svc.createBlackoutPeriod = function (blackout, securityId) {
            return securityGatewaySvc.createBlackoutPeriod(blackout, securityId);
        };

        svc.createConvertibleSecurity = function (security) {
            uiAlertsService.clearAlerts();
            return seedCapitalGateway.createConvertibleSecurity(security);
        };

        svc.createSecurity = function (security) {
            uiAlertsService.clearAlerts();
            // convert JS true false values to DB YN
            security.dividendsPaidNonConvertible = security.dividendsPaidNonConvertible ? "Y" : "N";
            if (security.securityType === "Preferred Stock - Convertible") {
                security.dividendsPaidNonConvertible = "N";
            }
            if (security.securityType === "Preferred Stock - Nonconvertible") {
                security.dividendsPaidConvertible = "Neither";
            }


            return securityGatewaySvc.createSecurity(security);
        };

        svc.createSecurityMarketPrice = function (price) {
            return securityGatewaySvc.createSecurityMarketPrice(svc.securityId, price);
        };

        svc.deleteBlackoutPeriod = function (securityId, periodId) {
            return securityGatewaySvc.deleteBlackoutPeriod(securityId, periodId);
        };

        svc.deleteSecurity = function (securityId) {
            return securityGatewaySvc.deleteSecurity(securityId);
        };

        svc.deleteSecurityMarketPrice = function (securityId, priceDate) {
            return securityGatewaySvc.deleteSecurityMarketPrice(securityId, priceDate);
        };

        svc.getAllSecuritiesList = function (roleId) {
            return securityGatewaySvc.getAllSecuritiesListPromise(roleId);
        };

        svc.getBlackoutPeriods = function (securityId) {
            return securityGatewaySvc.getBlackoutPeriods(securityId);
        };

        svc.getBlackoutPeriodDetails = function (securityId, periodId) {
            return securityGatewaySvc.getBlackoutPeriodDetails(securityId, periodId);
        };

        svc.getSecurityDetail = function (securityId) {
            return securityGatewaySvc.getSecurityDetailsPromise(securityId);
        };

        svc.getSecurityList = function () {
            return securityGatewaySvc.getSecurityListPromise();
        };

        svc.getSecurityMarketPrices = function (securityId, page, pageSize, filters, sort) {
            return securityGatewaySvc.getSecurityMarketPrices(securityId, page, pageSize, filters, sort);
        };

        svc.getSecurityOptions = function () {
            return securityGatewaySvc.getSecurityOptions();
        };

        svc.getSeedCapitalList = function () {
            return seedCapitalGateway.getSeedCapitalList();
        };

        svc.getStockSplits = function (securityId) {
            return securityGatewaySvc.getStockSplits(securityId);
        };

        svc.initializeData = function (securityId) {
            if (svc.isInitialized.initialized === true) {
                return;
            }

            svc.securityId = securityId;
            svc.securityList = [];
            if (securityId === 0) {
                svc.loadDefaults();
            } else {
                initializeSecurityData();
            }
        };

        // load default data for new plans
        svc.loadDefaults = function () {
            if (svc.isInitialized.initialized === true) {
                return;
            }

            svc.securityId = -1;
            svc.securityList = [];
            svc.securityDetail = {
                authorizedShares: [],
                blackoutPeriods: [],
                marketPrices: [],
                securityType: "Common Stock",
                stockExchange: {},
                stockSplits: [],
                votingRights: false,
                participation: false,
                liquidationPreference: false,
                redemptionRights: false,
                dividendRights: false,
            } as settings.securities.ISecurity;

            // load seed capital, convertible security/debt/SAFE defaults
            loadConvertibleSecurityDefaults(svc.seedCapital);

            initializeSecurityOptions().then(function () {
                svc.isInitialized.initialized = true;
            });
        };

        svc.saveStockSplits = function (securityId, splits) {
            return securityGatewaySvc.saveStockSplits(securityId, splits);
        };

        svc.updateSecurity = function (security) {
            uiAlertsService.clearAlerts();
            // convert JS true false values to DB YN
            security.dividendsPaidNonConvertible = security.dividendsPaidNonConvertible ? "Y" : "N";
            if (security.securityType === "Preferred Stock - Convertible") {
                security.dividendsPaidNonConvertible = "N";
            }
            if (security.securityType === "Preferred Stock - Nonconvertible") {
                security.dividendsPaidConvertible = "Neither";
            }
            return securityGatewaySvc.updateSecurity(security);
        };

        svc.updateSecurityMarketPrice = function (securityId, price) {
            return securityGatewaySvc.updateSecurityMarketPrice(securityId, price);
        };

        // #endregion

        // #region private functions

        // synchronizer that will wait for all async promises to resolve
        function initializeSecurityData() {
            svc.isInitialized.initialized = false;
            var deferredValue = $q.defer(),
                initializeModelDataPromise;

            if (svc.validationContext.activeForm === "SeedCapital") {
                initializeModelDataPromise = initializeSeedCapitalDetail(Number(svc.securityId));
            } else {
                initializeModelDataPromise = initializeSecurityDetail();
            }

            $q.all([initializeModelDataPromise, initializeSecurityOptions()])
                .then(function (result) {
                    deferredValue.resolve(result);
                    svc.isInitialized.initialized = true;
                });
            return deferredValue.promise;
        }

        function initializeSecurityDetail() {
            return svc.getSecurityDetail(svc.securityId)
                .then(function (result) {
                    if (result.data.dateCreated != null) {
                        result.data.dateCreated = new Date(result.data.dateCreated);
                    }
                    if (result.data.closedDate != null) {
                        result.data.closedDate = new Date(result.data.closedDate);
                    }
                    if (result.data.liquidationPrefBeginDate != null) {
                        result.data.liquidationPrefBeginDate = new Date(result.data.liquidationPrefBeginDate);
                    }
                    if (result.data.liquidationPrefExpirationDate != null) {
                        result.data.liquidationPrefExpirationDate = new Date(result.data.liquidationPrefExpirationDate);
                    }
                    if (result.data.redemptionBeginDate != null) {
                        result.data.redemptionBeginDate = new Date(result.data.redemptionBeginDate);
                    }
                    if (result.data.redemptionExpirationDate != null) {
                        result.data.redemptionExpirationDate = new Date(result.data.redemptionExpirationDate);
                    }
                    if (result.data.dividendStartDate != null) {
                        result.data.dividendStartDate = new Date(result.data.dividendStartDate);
                    }
                    if (result.data.dividendExpirationDate != null) {
                        result.data.dividendExpirationDate = new Date(result.data.dividendExpirationDate);
                    }
                    result.data.authorizedShares.forEach(function (share) {
                        share.authorizationDate = new Date(share.authorizationDate);
                    });
                    result.data.stockSplits.forEach(function (split) {
                        split.splitRecordDate = new Date(split.splitRecordDate);
                        split.approvalDate = new Date(split.approvalDate);
                        split.declarationDate = new Date(split.declarationDate);
                        split.exDate = new Date(split.exDate);
                        split.payableDate = new Date(split.payableDate);
                        if (split.processingEndDate) {
                            split.processingEndDate = new Date(split.processingEndDate);
                        }
                        if (split.processingBeginDate) {
                            split.processingBeginDate = new Date(split.processingBeginDate);
                        }
                    });
                    result.data.liquidationRightsSchedules.forEach(function (item) {
                        item.startDate = new Date(item.startDate);
                        if (item.expirationDate) item.expirationDate = new Date(item.expirationDate);
                    });
                    result.data.redemptionRightsSchedules.forEach(function (item) {
                        item.startDate = new Date(item.startDate);
                        if (item.expirationDate) item.expirationDate = new Date(item.expirationDate);
                    });
                    result.data.dividendRightsSchedules.forEach(function (item) {
                        item.startDate = new Date(item.startDate);
                        if (item.expirationDate) item.expirationDate = new Date(item.expirationDate);
                    });
                    // convert db YN values to JS true false
                    result.data.dividendsPaidNonConvertible =
                        (result.data.dividendsPaidNonConvertible === "Y") ? true : false;
                    // UI needs first letter cap, if in db all lower, convert here. exception: NA is all caps
                    result.data.dividendsPaidConvertible = result.data.dividendsPaidConvertible.capitalize();
                    if (result.data.dividendsAccrualFrequency === "na" ||
                        result.data.dividendsAccrualFrequency === "NA") {
                        result.data.dividendsAccrualFrequency = "NA";
                    } else {
                        result.data.dividendsAccrualFrequency = result.data.dividendsAccrualFrequency.capitalize();
                    }

                    // set db values based on security type selected
                    if (svc.securityDetail.securityType === "Preferred Stock - Convertible") {
                        svc.securityDetail.dividendsPaidConvertible = svc.securityOptions.dividendsPaidUponTypes.map(function (item) {
                            return item.value;
                        });
                        // set opposite type to "N"
                        svc.securityDetail.dividendsPaidNonConvertible = "N";
                    }
                    if (svc.securityDetail.securityType === "Preferred Stock - Nonconvertible") {
                        svc.securityDetail.dividendsPaidNonConvertible =
                            (result.data.dividendsPaidNonConvertible === "Y") ? true : false;
                        // set opposite type to "N"
                        svc.securityDetail.dividendsPaidConvertible = "Neither";
                    }
                    svc.securityDetail = result.data;
                });
        }

        function initializeSecurityOptions() {
            return svc.getSecurityOptions()
                .then(function (result) {
                    svc.securityOptions.branches = gatewaySvc.propToArray(result.branches);
                    svc.securityOptions.conversionSecurities = gatewaySvc.propToArray(result.conversionSecurities);
                    svc.securityOptions.departments = gatewaySvc.propToArray(result.departments);
                    svc.securityOptions.dividendsAccrualFrequencyTypes = constants.dividendsAccrualFrequencyTypes;
                    svc.securityOptions.dividendsPaidUponTypes = constants.dividendsPaidUponTypes;
                    svc.securityOptions.experienceGroups = gatewaySvc.propToArray(result.experienceGroups);
                    svc.securityOptions.sections = gatewaySvc.propToArray(result.sections);
                    svc.securityOptions.securityTypes = customSortSecurityTypes(result.securityTypes);
                    svc.securityOptions.stockExchanges = gatewaySvc.propToArray(result.stockExchanges);
                    svc.securityOptions.titles = gatewaySvc.propToArray(result.titles);
                    svc.securityOptions.accrualDaysTypes = constants.accrualDaysTypes;
                    svc.securityOptions.fractionalSharePayoutMethods = constants.fractionalSharePayoutMethods;
                    svc.securityOptions.interestCalculationFrequencies = constants.interestCalculationFrequencies;
                    svc.securityOptions.interestPaymentMethods = constants.interestPaymentMethods;
                });
        }

        function initializeSeedCapitalDetail(securityId) {
            return seedCapitalGateway.getSeedCapitalDetails(securityId)
                .then(function (response) {
                    var model = mapResponseToSeedCapitalModelProperties(response);
                    svc.securityDetail.securityType = model.securityType;
                    svc.seedCapital = angular.copy(model, svc.seedCapital);
                });
        }

        function customSortSecurityTypes(data) {
            var retArr = [];
            // add non seed capital items to list first
            for (var prop in data) {
                if (data.hasOwnProperty(prop)) {
                    if (data[prop].toLowerCase().trim() !== "convertible debt" && data[prop].toLowerCase().trim() !== "safe")
                        retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            // add seed capital items to list last, convertible debt first
            for (var prop in data) {
                if (data.hasOwnProperty(prop)) {
                    if (data[prop].toLowerCase().trim() === "convertible debt")
                        retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            // add seed capital items to list last, safe last
            for (var prop in data) {
                if (data.hasOwnProperty(prop)) {
                    if (data[prop].toLowerCase().trim() === "safe")
                        retArr.push({ "id": prop, "value": data[prop] });
                }
            }
            return retArr;
        }

        /**
         * Utility function maps JSON data received from an HTTP request to a convertible security
         * model object for displaying in the user interface.
         * @param {Object} data An object containing seed capital data to populate the model with.
         * @returns {Object} An object representing the convertible security model.
         */
        function mapResponseToSeedCapitalModelProperties(data) {
            var model = {
                accrualDays: data.accrualDays,
                additionalConversionCost: data.additionalConversionCost || null,
                boardApprovalDate: new Date(data.boardApprovalDate),
                companyId: data.companyId || null,
                conversionPrice: data.conversionPrice || null,
                conversionSecurityId: data.conversionSecurityId,
                convertAccruedInterest: data.convertAccruedInterest,
                debtMaturityDate: new Date(data.debtMaturityDate),
                discountPercentage: data.discountPercentage || null,
                fractionalSharePayoutMethod: data.fractionalSharePayoutMethod,
                id: data.id,
                interestCalculationFrequency: data.interestCalculationFrequency,
                interestCompounding: data.interestCompounding,
                interestPaymentMethod: data.interestPaymentMethod,
                interestRate: data.interestRate || null,
                interestRates: [],
                interestRateVariesOverTime: data.interestRateVariesOverTime,
                maxAuthorizedPrincipal: data.maxAuthorizedPrincipal || null,
                postMoneyValuation: data.postMoneyValuation || null,
                preMoneyValuation: data.preMoneyValuation || null,
                securityName: data.securityName,
                securityType: data.securityType,
                seedCapitalStartingNumber: data.seedCapitalStartingNumber,
                sequenceNumber: data.sequenceNumber || null,
                valuationCap: data.valuationCap || null
            };

            for (var index = 0; index < data.interestRates.length; index++) {
                model.interestRates.unshift(new svc.VariableInterestRate(new Date(data.interestRates[index].from),
                    new Date(data.interestRates[index].to), data.interestRates[index].rate,
                    data.interestRates[index].securityId));
            }

            if (model.interestRates.length > 0) {
                model.interestRates = model.interestRates.sort(svc.VariableInterestRate.sorter);
            }

            return model;
        }

        // #endregion
    }

    /**
     * Utility function sets up model defaults for seed capital, convertible debt, SAFE, etc.
     * security types.
     * @param {Object} model An object that will be used to create the seed capital model
     * properties and defaults on.
     */
    function loadConvertibleSecurityDefaults(model) {
        model.accrualDays = constants.accrualDaysTypes[0].value;
        model.additionalConversionCostPerShare = null;
        model.boardApprovalDate = null;
        model.conversionPrice = null;
        model.conversionSecurityId = null;
        model.convertAccruedInterest = false;
        model.debtMaturityDate = null;
        model.discountPercentage = null;
        model.fractionalSharePayoutMethod = constants.fractionalSharePayoutMethods[0].value;
        model.id = -1;
        model.interestCalculationFrequency = constants.interestCalculationFrequencies[0].value;
        model.interestCompounding = false;
        model.interestPaymentMethod = constants.interestPaymentMethods[0].value;
        model.interestRates = [];
        model.interestRateVariesOverTime = false;
        model.maxAuthorizedPrincipal = null;
        model.postMoneyValuation = null;
        model.preMoneyValuation = null;
        model.securityName = "";
        model.securityType = "Convertible Debt";
        model.valuationCap = null;
    }
})();
