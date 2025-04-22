(function () {
    'use strict';

    angular.module('settings.accounting').service('accountingSvc', accountingSvcFunction);

    accountingSvcFunction.$inject = ["accountingGatewaySvc", "$uibModal", "uiAlertsService", "deleteService", "$state", "$localStorage"];
    function accountingSvcFunction(accountingGatewaySvc, $uibModal: ng.ui.bootstrap.IModalService, uiAlertsService: uic.UiAlertsService, deleteService, $state: ng.ui.IStateService, $localStorage) {
        var me = this;
        me.isInitialized = { initialized: false };
        me.fiscalPeriodsList = [];
        me.alerts = [];
        me.accountingOptions = [];
        me.showPIU = $localStorage.userProfileLocal.showPIU;
        me.accessRestrictionConfigurations = $localStorage.userProfileLocal.accessRestrictionConfigurations;
        me.isPerformanceHybridModelEnabled = $localStorage.userProfileLocal.enabledHybridModel;
        me.perfCycles = null;
        me.hybridMetrices = null;

        me.metricsPromise = accountingGatewaySvc.getHybridMetrices();
        me.metricsPromise.then((res) => {
            me.hybridMetrices = res.data;
        });

        me.massageOptionsData = function(data) {
            Object.keys(data).forEach(function (typeOfOption) {
                var optionsArr = data[typeOfOption];
                var optionValues = [];
                optionsArr.forEach(function (option) {
                    var key = Object.keys(option)[0];
                    var value = option[key];
                    optionValues.push({
                        id: key,
                        value: value
                    });
                });
                data[typeOfOption] = optionValues;
            });
            return data;
        }

        /* *****  Recharge Details  ***** */
        me.selectedEMVRows = null;
        me.selectedCRLRows = null;

        me.reloadData = function () {
            $state.reload();
        }
        
        me.delMktValAction = function () {
            uiAlertsService.clearAlerts();

            // verify at least 1 row selected
            if (!me.selectedEMVRows || me.selectedEMVRows.length === 0) {
                uiAlertsService.createErrorAlert("No Exercise Market Values selected.");
                return;
            }

            // delete service needs a field called "id" - so we map it
            angular.forEach(me.selectedEMVRows, function (row) {
                row.id = row.exerciseMarketValueId;
            });

            deleteService.confirmAndDelete(
                "Deleting an Exercise Market Value assignment is permanent and cannot be undone. Are you sure?",
                "sm",
                me.selectedEMVRows,
                "exercise market values",
                me,
                me.isInitialized,
                uiAlertsService,
                me.deleteExerciseMarketValue,
                null,
                function () {
                    me.selectedEMVRows = [];
                }
            );
        }

        me.newMktValAction = function () {
            uiAlertsService.clearAlerts();
            var newModal = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.exercisemarketvalues.html",
                controller: 'exerciseMarketValueController',
                controllerAs: 'ctrl',
                size: 'sm',
                resolve: {
                    action: function () {
                        return 'NEW';
                    },
                    selectedData: null
                }
            });

            newModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                me.reloadData();

            });
        }

        me.editMktValAction = function (row) {
            uiAlertsService.clearAlerts();
            var editModal = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.exercisemarketvalues.html",
                controller: 'exerciseMarketValueController',
                controllerAs: 'ctrl',
                size: 'sm',
                resolve: {
                    action: function () {
                        return 'EDIT';
                    },
                    selectedData: function () {
                        return angular.copy(row);
                    }
                }
            });

            editModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                me.reloadData();
            });
        }

        me.delCountryRuleAction = function () {
            uiAlertsService.clearAlerts();

            // verify at least 1 row selected
            if (!me.selectedCRLRows || me.selectedCRLRows.length === 0) {
                uiAlertsService.createErrorAlert("No Country Rules selected.");
                return;
            }

            // delete service needs a field called "id" - so we map it
            angular.forEach(me.selectedCRLRows, function (row) {
                row.id = row.allocId;
            });

            deleteService.confirmAndDelete(
                "Deleting a Country Rule is permanent and cannot be undone. Are you sure?",
                "sm",
                me.selectedCRLRows,
                "country rules",
                me,
                me.isInitialized,
                uiAlertsService,
                me.deleteCountryRule,
                null,
                function () {
                    me.selectedCRLRows = [];
                }
            );
        }

        me.newCountryRuleAction = function () {
            uiAlertsService.clearAlerts();
            var newModal = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.countryrule.html",
                controller: 'countryRuleController',
                controllerAs: 'ctrl',
                size: 'sm',
                resolve: {
                    action: function () {
                        return 'NEW';
                    },
                    selectedData: null
                }
            });

            newModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                me.reloadData();
            });
        }

        me.editCountryRuleAction = function (row) {
            uiAlertsService.clearAlerts();
            var editModal = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modal.countryrule.html",
                controller: 'countryRuleController',
                controllerAs: 'ctrl',
                size: 'sm',
                resolve: {
                    action: function () {
                        return 'EDIT';
                    },
                    selectedData: function () {
                        return angular.copy(row);
                    }
                }
            });

            editModal.result.then(function (result) {
                uiAlertsService.addNewAlert(result);
                me.reloadData();
            });
        }


        // API calls
        
        // Fiscal Periods

        me.getFiscalPeriods = function() {
            var fiscalPeriodsPromise = accountingGatewaySvc.getFiscalPeriodsListPromise();
            return fiscalPeriodsPromise;
        }

        me.createFiscalPeriod = function (period) {
            var createPromise = accountingGatewaySvc.createFiscalPeriod(period);
            return createPromise;
        }

        me.updateFiscalPeriod = function(period) {
            var savePromise = accountingGatewaySvc.updateFiscalPeriod(period);
            return savePromise;
        }

        me.deleteFiscalPeriod = function(id) {
            var deletePromise = accountingGatewaySvc.deleteFiscalPeriod(id);
            return deletePromise;
        }


        // Tax Entities

        me.getTaxEntities = function() {
            var taxEntitiesPromise = accountingGatewaySvc.getTaxEntitiesListPromise();
            return taxEntitiesPromise;
        }
        
        me.getTaxRateDriver = function() {
            var taxRateDriverPromise = accountingGatewaySvc.getTaxRateDriverPromise();
            return taxRateDriverPromise;
        }
        
        me.saveTaxRateDriver = function(id) {
            var saveTaxRateDriverPromise = accountingGatewaySvc.saveTaxRateDriver(id);
            return saveTaxRateDriverPromise;
        }

        me.createTaxEntity = function (taxEntity) {
            var createPromise = accountingGatewaySvc.createTaxEntity(taxEntity);
            return createPromise;
        }

        me.updateTaxEntity = function (taxEntity) {
            var savePromise = accountingGatewaySvc.updateTaxEntity(taxEntity);
            return savePromise;
        }

        me.deleteTaxEntity = function(taxEntityId) {
            var deletePromise = accountingGatewaySvc.deleteTaxEntity(taxEntityId);
            return deletePromise;
        }

        // Tax Entity Rates

        me.getTaxEntityRates = function(taxEntityId) {
            var taxEntityRatesPromise = accountingGatewaySvc.getTaxEntityRatesListPromise(taxEntityId);
            return taxEntityRatesPromise;
        }

        me.createTaxEntityRate = function(taxEntityRate, taxEntityId) {
            var createTaxEntityRatePromise = accountingGatewaySvc.createTaxEntityRate(taxEntityRate, taxEntityId);
            return createTaxEntityRatePromise;
        }

        me.updateTaxEntityRate = function (taxEntityRate, taxEntityId) {
            var saveTaxEntityRatePromise = accountingGatewaySvc.updateTaxEntityRate(taxEntityRate, taxEntityId);
            return saveTaxEntityRatePromise;
        }

        me.deleteTaxEntityRate = function(taxEntityId, asOfDate) {
            var deleteTaxEntityRatePromise = accountingGatewaySvc.deleteTaxEntityRate(taxEntityId, asOfDate);
            return deleteTaxEntityRatePromise;
        }

        // Dividend Rates
        me.getDividendRatesListPromise = function () {
            var getDividendRatesListPromise = accountingGatewaySvc.getDividendRatesListPromise();
            return getDividendRatesListPromise;
        }

        me.createDividendRatePromise = function (dividendRate) {
            var createDividendRatePromise = accountingGatewaySvc.createDividendRatePromise(dividendRate);
            return createDividendRatePromise;
        }

        me.updateDividendRatePromise = function (dividendRate) {
            var updateDividendRatePromise = accountingGatewaySvc.updateDividendRatePromise(dividendRate);
            return updateDividendRatePromise;
        }

        me.deleteDividendRatePromise = function (securityId, dividendDate, accountingStandard) {
            var deleteDividendRatePromise = accountingGatewaySvc.deleteDividendRatePromise(securityId, dividendDate, accountingStandard);
            return deleteDividendRatePromise;
        }

        // Estimated Forfeiture Rates
        me.getEstimatedForfeitureRatesList = function () {
            var getEstimatedForfeitureRatesListPromise = accountingGatewaySvc.getEstimatedForfeitureRatesListPromise();
            return getEstimatedForfeitureRatesListPromise;
        }

        me.createEstimatedForfeitureRate = function (forfeitureRate) {
            var createEstimatedForfeitureRatePromise = accountingGatewaySvc.createEstimatedForfeitureRatePromise(forfeitureRate);
            return createEstimatedForfeitureRatePromise;
        }

        me.updateEstimatedForfeitureRate = function (forfeitureRate) {
            var updateEstimatedForfeitureRatePromise = accountingGatewaySvc.updateEstimatedForfeitureRatePromise(forfeitureRate);
            return updateEstimatedForfeitureRatePromise;
        }

        me.deleteEstimatedForfeitureRate = function (forfeitureRateId) {
            var deleteEstimatedForfeitureRatePromise = accountingGatewaySvc.deleteEstimatedForfeitureRatePromise(forfeitureRateId);
            return deleteEstimatedForfeitureRatePromise;
        }

        // Accounting Setup
        me.getAccountingSetup = function() {
            var getAccountingSetupPromise = accountingGatewaySvc.getAccountingSetupPromise();
            return getAccountingSetupPromise;
        }

        me.saveAccountingSetup = function(setup) {
            var saveAccountingSetupPromise = accountingGatewaySvc.saveAccountingSetupPromise(setup);
            return saveAccountingSetupPromise;
        }

        // Expected Term 
        me.getExpectedTermsListPromise = function() {
            var getExpectedTermListPromise = accountingGatewaySvc.getExpectedTermsListPromise();
            return getExpectedTermListPromise;
        }

        me.createExpectedTermPromise = function(expectedTerm) {
            var createExpectedTermPromise = accountingGatewaySvc.createExpectedTermPromise(expectedTerm);
            return createExpectedTermPromise;
        }

        me.updateExpectedTermPromise = function(expectedTerm) {
            var updateExpectedTermPromise = accountingGatewaySvc.updateExpectedTermPromise(expectedTerm);
            return updateExpectedTermPromise;
        }

        me.deleteExpectedTermPromise = function (expectedTermId) {
            var deleteExpectedTermPromise = accountingGatewaySvc.deleteExpectedTermPromise(expectedTermId);
            return deleteExpectedTermPromise;
        }

        // Analytics Performance Factor
        me.getAnalyticsPerformanceFactorsPromise = function () {
            var getAnalyticsPerformanceFactorsPromise = accountingGatewaySvc.getAnalyticsPerformanceFactorsListPromise();
            return getAnalyticsPerformanceFactorsPromise;
        }

        me.createAnalyticsPerformanceFactorPromise = function (analyticsPerformanceFactor) {
            var createAnalyticsPerformanceFactorPromise = accountingGatewaySvc.createAnalyticsPerformanceFactorPromise(analyticsPerformanceFactor);
            return createAnalyticsPerformanceFactorPromise;
        }

        me.updateAnalyticsPerformanceFactorPromise = function (analyticsPerformanceFactor) {
            var updateAnalyticsPerformanceFactorPromise = accountingGatewaySvc.updateAnalyticsPerformanceFactorPromise(analyticsPerformanceFactor);
            return updateAnalyticsPerformanceFactorPromise;
        }

        me.deleteAnalyticsPerformanceFactorPromise = function (analyticsPerformanceFactorId) {
            var deleteAnalyticsPerformanceFactorPromise = accountingGatewaySvc.deleteAnalyticsPerformanceFactorPromise(analyticsPerformanceFactorId);
            return deleteAnalyticsPerformanceFactorPromise;
        }

        // Expected Vest Factor
        me.getExpectedVestFactorsPromise = function (pageSize, pageNum, filters, sort) {
            var getExpectedVestFactorsPromise = accountingGatewaySvc.getExpectedVestFactorsListPromise(pageSize, pageNum, filters, sort);
            return getExpectedVestFactorsPromise;
        }

        me.createExpectedVestFactorPromise = function(expectedVestFactor) {
            var createExpectedVestFactorPromise = accountingGatewaySvc.createExpectedVestFactorPromise(expectedVestFactor);
            return createExpectedVestFactorPromise;
        }

        me.updateExpectedVestFactorPromise = function(expectedVestFactor) {
            var updateExpectedVestFactorPromise = accountingGatewaySvc.updateExpectedVestFactorPromise(expectedVestFactor);
            return updateExpectedVestFactorPromise;
        }

        me.deleteExpectedVestFactorPromise = function(expectedVestFactorId) {
            var deleteExpectedVestFactorPromise = accountingGatewaySvc.deleteExpectedVestFactorPromise(expectedVestFactorId);
            return deleteExpectedVestFactorPromise;
        }

        // Expected Performance Factor
        me.getExpectedPerformanceFactorsPromise = function (pageSize, pageNum, filters, sort) {
            var getExpectedPerformanceFactorsPromise = accountingGatewaySvc.getExpectedPerformanceFactorsListPromise(pageSize, pageNum, filters, sort);
            return getExpectedPerformanceFactorsPromise;
        }

        me.createExpectedPerformanceFactorPromise = function (expectedPerformanceFactor) {
            var createExpectedPerformanceFactorPromise = accountingGatewaySvc.createExpectedPerformanceFactorPromise(expectedPerformanceFactor);
            return createExpectedPerformanceFactorPromise;
        }

        me.updateExpectedPerformanceFactorPromise = function (expectedPerformanceFactor) {
            var updateExpectedPerformanceFactorPromise = accountingGatewaySvc.updateExpectedPerformanceFactorPromise(expectedPerformanceFactor);
            return updateExpectedPerformanceFactorPromise;
        }

        me.deleteExpectedPerformanceFactorPromise = function (expectedPerformanceFactorId) {
            var deleteExpectedPerformanceFactorPromise = accountingGatewaySvc.deleteExpectedPerformanceFactorPromise(expectedPerformanceFactorId);
            return deleteExpectedPerformanceFactorPromise;
        }

        // Volatility Rates
        me.getVolatilityRatesPromise = function () {
            var getVolatilityRatesPromise = accountingGatewaySvc.getVolatilityRatesListPromise();
            return getVolatilityRatesPromise;
        }

        me.createVolatilityRatesPromise = function (volatilityRate) {
            var createVolatilityRatesPromise = accountingGatewaySvc.createVolatilityRatesPromise(volatilityRate);
            return createVolatilityRatesPromise;
        }

        me.updateVolatilityRatesPromise = function (volatilityRate) {
            var updateVolatilityRatesPromise = accountingGatewaySvc.updateVolatilityRatesPromise(volatilityRate);
            return updateVolatilityRatesPromise;
        }

        me.deleteVolatilityRatesPromise = function (volatilityRateId) {
            var deleteVolatilityRatesPromise = accountingGatewaySvc.deleteVolatilityRatesPromise(volatilityRateId);
            return deleteVolatilityRatesPromise;
        }

        //ESPP Volatility Rates
        me.getEsppSecurityList = function () {
            return accountingGatewaySvc.getEsppSecurityListPromise();
        }

        me.getEsppPlanList = function (securityId) {
            return accountingGatewaySvc.getEsppPlanListPromise(securityId);
        }

        me.getEsppOfferingPeriods = function (planId) {
            return accountingGatewaySvc.getEsppOfferingPeriodsPromise(planId);
        }

        me.getEsppPurchasePeriods = function (offeringPeriodId) {
            return accountingGatewaySvc.getEsppPurchasePeriodsPromise(offeringPeriodId);
        }

        me.getEsppVolatilityRateListPromise = function () {
            return accountingGatewaySvc.getEsppVolatilityRateListPromise();
        }

        me.deleteEsppVolatilityRatesPromise = function (volatilityRateId) {
            return accountingGatewaySvc.deleteEsppVolatilityRatesPromise(volatilityRateId);
        }

        me.getEsppVolatilityRateDetail = function (volatilityRateId) {
            return accountingGatewaySvc.getEsppVolatilityRateDetailPromise(volatilityRateId);
        }

        me.createEsppVolatilityRatePromise = function (volatilityRate) {
            return accountingGatewaySvc.createEsppVolatilityRatePromise(volatilityRate);
        }

        me.updateEsppVolatilityRate = function (volatilityRate, volatilityRateId) {
            return accountingGatewaySvc.updateEsppVolatilityRatePromise(volatilityRate, volatilityRateId);
        }
        // Performance Flags
        me.getPerformanceFlagsPromise = function () {
            var getPerformanceFlagsPromise = accountingGatewaySvc.getPerformanceFlagsPromise();
            return getPerformanceFlagsPromise;
        }

        me.createPerformanceFlagsPromise = function (performanceFlag) {
            var createPerformanceFlagsPromise = accountingGatewaySvc.createPerformanceFlagsPromise(performanceFlag);
            return createPerformanceFlagsPromise;
        }

        me.updatePerformanceFlagsPromise = function (performanceFlag) {
            var updatePerformanceFlagsPromise = accountingGatewaySvc.updatePerformanceFlagsPromise(performanceFlag);
            return updatePerformanceFlagsPromise;
        }

        me.deletePerformanceFlagsPromise = function (performanceFlagId) {
            var deletePerformanceFlagsPromise = accountingGatewaySvc.deletePerformanceFlagsPromise(performanceFlagId);
            return deletePerformanceFlagsPromise;
        }

        me.calculateStatisticalVolatility = function(values) {
            var calculateStatisticalVolatilityPromise = accountingGatewaySvc.calculateStatisticalVolatility(values);
            return calculateStatisticalVolatilityPromise;
        }

        // Peer Group Volatility
        me.getPeerGroupVolatilityRates = function() {
            var getPeerGroupVolatilityRatesPromise = accountingGatewaySvc.getPeerGroupVolatilityRatesPromise();
            return getPeerGroupVolatilityRatesPromise;
        }

        me.getPeerGroupValitilityRateDetail = function(id) {
            var promise = accountingGatewaySvc.getPeerGroupVolatilityRateDetailPromise(id);
            return promise;
        };

        me.createPeerGroupVolatilityCalculationPromise = function(volatility) {
            var createPeerGroupVolatilityCalculationPromise = accountingGatewaySvc
                .createPeerGroupVolatilityCalculationPromise(volatility);
            return createPeerGroupVolatilityCalculationPromise;
        }

        me.updatePeerGroupVolCalculationPromise = function(volatility) {
            var updatePeerGroupVolCalculationPromise = accountingGatewaySvc
                .updatePeerGroupVolCalculationPromise(volatility);
            return updatePeerGroupVolCalculationPromise;
        }

        me.deletePeerGroupCalculationPromise = function(peerGroupVolCalcId) {
            var deletePeerGroupCalculationPromise = accountingGatewaySvc
                .deletePeerGroupCalculationPromise(peerGroupVolCalcId);
            return deletePeerGroupCalculationPromise;
        }

        me.getPeerGroupProfilesPromise = function() {
            var getPeerGroupProfilesPromise = accountingGatewaySvc.getPeerGroupProfilesPromise();
            return getPeerGroupProfilesPromise;
        }

        me.addPeerGroupTickerPromise = function(ticker) {
            var addPeerGroupTickerPromise = accountingGatewaySvc.addPeerGroupTickerPromise(ticker);
            return addPeerGroupTickerPromise;
        }

        me.deletePeerGroupTickerPromise = function (peerGroupProfileTickerId) {
            var deletePeerGroupTickerPromise = accountingGatewaySvc
                .deletePeerGroupTickerPromise(peerGroupProfileTickerId);
            return deletePeerGroupTickerPromise;
        }

        me.updatePeerGroupProfilePromise = function(profile) {
            var updatePeerGroupProfilePromise = accountingGatewaySvc.updatePeerGroupProfilePromise(profile);
            return updatePeerGroupProfilePromise;
        }
        
        me.getPeerGroupVolatilityRatePrices = function(id) {
            var pricesPromise = accountingGatewaySvc.getPeerGroupVolatilityRatePrices(id);
            return pricesPromise;
        }

        me.getExerciseMarketValues = function (pageSize, pageNum, filters, sort) {
            var emvPromise = accountingGatewaySvc.getExerciseMarketValues(pageSize, pageNum, filters, sort);
            return emvPromise;
        }

        me.getEmvCountries = function () {
            var emvCountryPromise = accountingGatewaySvc.getEmvCountries();
            return emvCountryPromise;
        }

        me.updateExerciseMarketValue = function (data) {
            var updatePromise = accountingGatewaySvc.updateExerciseMarketValue(data);
            return updatePromise;
        }

        me.deleteExerciseMarketValue = function (id) {
            var deletePromise = accountingGatewaySvc.deleteExerciseMarketValue(id);
            return deletePromise;
        }

        me.getLegalEntities = function () {
            var lePromise = accountingGatewaySvc.getLegalEntities();
            return lePromise;
        }

        me.updateLegalEntityStatus = function (data) {
            var updatePromise = accountingGatewaySvc.updateLegalEntityStatus(data);
            return updatePromise;
        }

        me.getCountryRules = function () {
            var crPromise = accountingGatewaySvc.getCountryRules();
            return crPromise;
        }

        me.getTaxationRules = function () {
            var trPromise = accountingGatewaySvc.getTaxationRules();
            return trPromise;
        }

        me.updateCountryRule = function (data) {
            var updatePromise = accountingGatewaySvc.updateCountryRule(data);
            return updatePromise;
        }

        me.deleteCountryRule = function (id) {
            var deletePromise = accountingGatewaySvc.deleteCountryRule(id);
            return deletePromise;
        }

        me.getAccountingOptions = function() {
            var accoutingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
            return accoutingOptionsPromise;
        };

        me.getCategoryNames = function() {
            let getCategoryNamesPromise = accountingGatewaySvc.getCategoryName();
            return getCategoryNamesPromise;
        }

        me.getSelectedCategoryValues = function(categoryid) {
            let getSelectedCategorValuesPromise = accountingGatewaySvc.getSelectedCategoryValues(categoryid);
            return getSelectedCategorValuesPromise;
        }

        me.getPerfCycles = function () {
            let getPerfCyclePromise = accountingGatewaySvc.getPerfCycles();
            return getPerfCyclePromise;
        }

        me.getPerfCycleById = function (perfCycleId) {
            let getPerfCycleByIdPromise = accountingGatewaySvc.getPerfCycleById(perfCycleId);
            return getPerfCycleByIdPromise;
        }

    }
})();