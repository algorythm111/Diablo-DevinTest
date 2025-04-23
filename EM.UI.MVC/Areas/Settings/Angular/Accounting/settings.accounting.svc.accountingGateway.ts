(function () {
    'use strict';

    angular.module('settings.accounting').service('accountingGatewaySvc', gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        // Dropdown options
        me.getAccountingOptions = function () {
            var fiscalPeriodsListResource = gatewaySvc.createResource('/EM/api/accounting/accountingoptions');
            var deferredValue = $q.defer();
            var actualPromise = fiscalPeriodsListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.getPlanListPromise = function () {
            var planListResource = gatewaySvc.createResource('/EM/api/plan');
            var deferredValue = $q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        // Fiscal Period
        me.getFiscalPeriodsListPromise = function () {
            var fiscalPeriodsListResource = gatewaySvc.createResource('/EM/api/accounting/fiscalperiods');
            var deferredValue = $q.defer();
            var actualPromise = fiscalPeriodsListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createFiscalPeriod = function (fiscalPeriod) {
            var createFiscalPeriodPromise = gatewaySvc.createResource('/EM/api/accounting/fiscalperiods');
            return createFiscalPeriodPromise.set(fiscalPeriod).$promise;
        }

        me.updateFiscalPeriod = function (fiscalPeriod) {
            var saveFiscalPeriodPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/fiscalperiods');
            return saveFiscalPeriodPromise.update(fiscalPeriod).$promise;
        }

        me.deleteFiscalPeriod = function (fiscalPeriodId) {
            var deleteFiscalPeriodPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/fiscalperiods/:id', { id: fiscalPeriodId }, false);
            return deleteFiscalPeriodPromise.delete().$promise;
        }

        //Tax Entity

        me.getTaxEntitiesListPromise = function () {
            var taxEntitiesListResource = gatewaySvc.createResource('/EM/api/accounting/taxentities');
            var deferredValue = $q.defer();
            var actualPromise = taxEntitiesListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }
        
        me.getTaxRateDriverPromise = function () {
            var taxRateDriverResource = gatewaySvc.createResource('/EM/api/accounting/taxentities/taxratedriver');
            return taxRateDriverResource.query().$promise;
        }
        me.saveTaxRateDriver = function (id) {
            var taxRateDriverPromise = gatewaySvc.createResource('/EM/api/accounting/taxentities/taxratedriver/' + id);
            return taxRateDriverPromise.set(id).$promise;
        }
        me.createTaxEntity = function (taxEntity) {
            var createTaxEntityPromise = gatewaySvc.createResource('/EM/api/accounting/taxentities');
            return createTaxEntityPromise.set(taxEntity).$promise;

        }
        me.updateTaxEntity = function (taxEntity) {
            var saveTaxEntityPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/taxentities');
            return saveTaxEntityPromise.update(taxEntity).$promise;
        }

        me.deleteTaxEntity = function (taxEntityId) {
            var deleteTaxEntityPeriodPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/taxentities/:id', { id: taxEntityId }, false);
            return deleteTaxEntityPeriodPromise.delete().$promise;
        }


        // Tax Entity Rates
        me.getTaxEntityRatesListPromise = function (taxEntityId) {
            var taxEntityRatesListPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/taxentities/:id/taxentityrates', { id: taxEntityId }, false);
            var deferredValue = $q.defer();
            var actualPromise = taxEntityRatesListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createTaxEntityRate = function (taxEntityRate, taxEntityId) {
            var createTaxEntityRatePromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/taxentities/:id/taxentityrates', { id: taxEntityId }, false);
            return createTaxEntityRatePromise.set(taxEntityRate).$promise;
        }

        me.updateTaxEntityRate = function (taxEntityRate, taxEntityId) {
            var createTaxEntityRatePromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/taxentities/:id/taxentityrates', { id: taxEntityId }, false);
            return createTaxEntityRatePromise.update(taxEntityRate).$promise;
        }

        me.deleteTaxEntityRate = function (taxEntityId, asOfDate) {
            var saveTaxEntityRatePromise = gatewaySvc
                .createResourceWithParams(
                    '/EM/api/accounting/taxentities/:id/taxentityrates',
                    {
                        id: taxEntityId,
                        asOfDate: asOfDate
                    },
                    false);
            return saveTaxEntityRatePromise.delete().$promise;
        }

        // Dividend Rates

        me.getDividendRatesListPromise = function () {
            var dividendRatesListPromise = gatewaySvc.createResource('/EM/api/accounting/dividendrates');
            var deferredValue = $q.defer();
            var actualPromise = dividendRatesListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createDividendRatePromise = function (dividendRate) {
            var createDividendRatePromise = gatewaySvc.createResource('/EM/api/accounting/dividendrates');
            return createDividendRatePromise.set(dividendRate).$promise;
        }

        me.updateDividendRatePromise = function (dividendRate) {
            var updateDividendRatePromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/dividendrates');
            return updateDividendRatePromise.update(dividendRate).$promise;
        }

        me.deleteDividendRatePromise = function (securityId, dividendDate, accountingStandard) {
            var deleteDividendRatePromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/dividendrates',
                { securityId: securityId, dividendDate: dividendDate, accountingStandard: accountingStandard });
            return deleteDividendRatePromise.delete().$promise;
        }

        // Forfeiture Rates

        me.getEstimatedForfeitureRatesListPromise = function () {
            var dividendRatesListPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/forfeiturepercentages');
            var deferredValue = $q.defer();
            var actualPromise = dividendRatesListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createEstimatedForfeitureRatePromise = function (forfeitureRate) {
            var createEstimatedForfeiturePromise = gatewaySvc.createResource('/EM/api/accounting/forfeiturepercentages');
            return createEstimatedForfeiturePromise.set(forfeitureRate).$promise;
        }

        me.updateEstimatedForfeitureRatePromise = function (forfeitureRate) {
            var updateEstimatedForfeiturePromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/forfeiturepercentages/:id', { id: forfeitureRate.id });
            return updateEstimatedForfeiturePromise.update(forfeitureRate).$promise;
        }

        me.deleteEstimatedForfeitureRatePromise = function (forfeitureRateId) {
            var deleteEstimatedForfeiturePromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/forfeiturepercentages/:id', { id: forfeitureRateId });
            return deleteEstimatedForfeiturePromise.delete().$promise;
        }

        // Accounting Setup
        me.getAccountingSetupPromise = function () {
            var accountingSetupPromise = gatewaySvc.createResource('/EM/api/accounting/setup');
            var deferredValue = $q.defer();
            var actualPromise = accountingSetupPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.saveAccountingSetupPromise = function (setup) {
            var saveSetupPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/setup');
            return saveSetupPromise.update(setup).$promise;
        }

        // Expected Term
        me.getExpectedTermsListPromise = function () {
            var expectedTermsListPromise = gatewaySvc.createResource('/EM/api/accounting/expectedlives');
            var deferredValue = $q.defer();
            var actualPromise = expectedTermsListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createExpectedTermPromise = function (expectedTerm) {
            var createExpectedTermPromise = gatewaySvc.createResource('/EM/api/accounting/expectedlives');
            return createExpectedTermPromise.set(expectedTerm).$promise;
        }

        me.updateExpectedTermPromise = function (expectedTerm) {
            var updateExpectedTermPromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/expectedlives/:id', { id: expectedTerm.id });
            return updateExpectedTermPromise.update(expectedTerm).$promise;
        }

        me.deleteExpectedTermPromise = function (expectedTermId) {
            var deleteExpectedTermPromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/expectedlives/:id', { id: expectedTermId });
            return deleteExpectedTermPromise.delete().$promise;
        }

        // Analytics Performance Factor
        me.getAnalyticsPerformanceFactorsListPromise = function () {
            var getAnalyticsPerformanceFactorsListPromise = gatewaySvc.createResource('/EM/api/accounting/analyticsperformancefactors');
            var deferredValue = $q.defer();
            var actualPromise = getAnalyticsPerformanceFactorsListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createAnalyticsPerformanceFactorPromise = function (analyticsPerformanceFactor) {
            var createAnalyticsPerformanceFactor = gatewaySvc.createResource('/EM/api/accounting/analyticsperformancefactors');
            return createAnalyticsPerformanceFactor.set(analyticsPerformanceFactor).$promise;
        }

        me.updateAnalyticsPerformanceFactorPromise = function (analyticsPerformanceFactor) {
            var updateAnalyticsPerformanceFactor = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/analyticsperformancefactors/:id', { id: analyticsPerformanceFactor.id });
            return updateAnalyticsPerformanceFactor.update(analyticsPerformanceFactor).$promise;
        }

        me.deleteAnalyticsPerformanceFactorPromise = function (analyticsPerformanceFactorId) {
            var deleteAnalyticsPerformanceFactor = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/analyticsperformancefactors/:id', { id: analyticsPerformanceFactorId });
            return deleteAnalyticsPerformanceFactor.delete().$promise;
        }

        // Expected Vest Factor
        me.getExpectedVestFactorsListPromise = function (pageSize, pageNum, filters, sort) {
            var getExpectedVestFactorsListPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/expectedvestfactors', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = getExpectedVestFactorsListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.createExpectedVestFactorPromise = function (expectedVestFactor) {
            var createExpectedVestFactor = gatewaySvc.createResource('/EM/api/accounting/expectedvestfactors');
            return createExpectedVestFactor.set(expectedVestFactor).$promise;
        }

        me.updateExpectedVestFactorPromise = function (expectedVestFactor) {
            var updateExpectedVestFactor = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/expectedvestfactors/:id', { id: expectedVestFactor.id });
            return updateExpectedVestFactor.update(expectedVestFactor).$promise;
        }

        me.deleteExpectedVestFactorPromise = function (expectedVestFactorId) {
            var deleteExpectedVestFactor = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/expectedvestfactors/:id', { id: expectedVestFactorId });
            return deleteExpectedVestFactor.delete().$promise;
        }

        // Expected Performance Factor
        me.getExpectedPerformanceFactorsListPromise = function (pageSize, pageNum, filters, sort) {
            var getExpectedPerformanceFactorsListPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/expectedperformancefactors', { page: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            var deferredValue = $q.defer();
            var actualPromise = getExpectedPerformanceFactorsListPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        me.createExpectedPerformanceFactorPromise = function (expectedPerformanceFactor) {
            var createExpectedPerformanceFactor = gatewaySvc.createResource('/EM/api/accounting/expectedperformancefactors');
            return createExpectedPerformanceFactor.set(expectedPerformanceFactor).$promise;
        }

        me.updateExpectedPerformanceFactorPromise = function (expectedPerformanceFactor) {
            var updateExpectedPerformanceFactor = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/expectedperformancefactors/:id', { id: expectedPerformanceFactor.id });
            return updateExpectedPerformanceFactor.update(expectedPerformanceFactor).$promise;
        }

        me.deleteExpectedPerformanceFactorPromise = function (expectedPerformanceFactorId) {
            var deleteExpectedPerformanceFactor = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/expectedperformancefactors/:id', { id: expectedPerformanceFactorId });
            return deleteExpectedPerformanceFactor.delete().$promise;
        }

        // Volatility Rates
        me.getVolatilityRatesListPromise = function () {
            var getVolatilityRatesPromise = gatewaySvc.createResource('/EM/api/accounting/volatilityrates');
            var deferredValue = $q.defer();
            var actualPromise = getVolatilityRatesPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createVolatilityRatesPromise = function (volatilityRate) {
            var createVolatilityRatesPromise = gatewaySvc.createResource('/EM/api/accounting/volatilityrates');
            return createVolatilityRatesPromise.set(volatilityRate).$promise;
        }

        me.updateVolatilityRatesPromise = function (volatilityRate) {
            var updateVolatilityRatesPromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/volatilityrates/:id', { id: volatilityRate.id });
            return updateVolatilityRatesPromise.update(volatilityRate).$promise;
        }

        me.deleteVolatilityRatesPromise = function (volatilityRateId) {
            var deleteVolatilityRatePromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/volatilityrates/:id', { id: volatilityRateId });
            return deleteVolatilityRatePromise.delete().$promise;
        }

        me.getEsppVolatilityRateListPromise = function () {
            var resource = gatewaySvc.createResource("/em/api/espp/volatilityrate");
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }
        me.deleteEsppVolatilityRatesPromise = function (volatilityRateId) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/espp/volatilityrate/:volatilityRateId", { volatilityRateId: volatilityRateId }, false);
            return resource.delete().$promise;
        }
        me.updateEsppVolatilityRatePromise = function (volatilityRate, volatilityRateId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/volatilityrate/:volatilityRateId', { volatilityRateId: volatilityRateId }, false);
            return resource.update(volatilityRate).$promise;
        }

        me.getEsppVolatilityRateDetailPromise = function (volatilityRateId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/volatilityrate/detail/:volatilityRateId', { volatilityRateId: volatilityRateId });
            return resource.query().$promise;
        }
        me.createEsppVolatilityRatePromise = function (volatilityRate) {
            var resource = gatewaySvc.createResource('/EM/api/espp/volatilityrate');
            return resource.set(volatilityRate).$promise;
        }

        me.getEsppSecurityListPromise = function () {
            var resource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getEsppPlanListPromise = function (securityId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/espp/planslistbysecurity/:securityId', { securityId: securityId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getEsppOfferingPeriodsPromise = function (planId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiodsbyplan/:planId', { planId: planId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.getEsppPurchasePeriodsPromise = function (offeringPeriodId) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/espp/offeringperiods/:offeringPeriodId/purchaseperiods', { offeringPeriodId: offeringPeriodId });
            var deferredValue = $q.defer();
            var actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }
        // Performance Flags
        me.getPerformanceFlagsPromise = function () {
            var getPerformanceFlagsPromise = gatewaySvc.createResource('/EM/api/accounting/performanceflags');
            var deferredValue = $q.defer();
            var actualPromise = getPerformanceFlagsPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.createPerformanceFlagsPromise = function (performanceFlag) {
            var createPerformanceFlagsPromise = gatewaySvc.createResource('/EM/api/accounting/performanceflags');
            return createPerformanceFlagsPromise.set(performanceFlag).$promise;
        }

        me.updatePerformanceFlagsPromise = function (performanceFlag) {
            var updatePerformanceFlagsPromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/performanceflags/:id', { id: performanceFlag.id });
            return updatePerformanceFlagsPromise.update(performanceFlag).$promise;
        }

        me.deletePerformanceFlagsPromise = function (performanceFlagId) {
            var deletePerformanceFlagsPromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/performanceflags/:id', { id: performanceFlagId });
            return deletePerformanceFlagsPromise.delete().$promise;
        }

        me.calculateStatisticalVolatility = function (values) {
            var calculatedStatisticalVolatility = gatewaySvc
                .createResource('/EM/api/accounting/volatilityrates/calculatestatisticalvolatility');
            return calculatedStatisticalVolatility.set(values).$promise;
        }

        // Peer Group Volatility
        me.getPeerGroupVolatilityRatesPromise = function () {
            var getPeerGroupVolatilityRatesPromise = gatewaySvc.createResource('/EM/api/accounting/peergroupvolatilities');
            var deferredValue = $q.defer();
            var actualPromise = getPeerGroupVolatilityRatesPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        // Peer Group Volatility - detail
        me.getPeerGroupVolatilityRateDetailPromise = function (id) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/accounting/peergroupvolatilities/:id', { id: id });
            var detailPromise = apiResource.query().$promise;
            return detailPromise;
        };

        me.createPeerGroupVolatilityCalculationPromise = function (volatility) {
            var createPeerGroupVolatilityCalculationPromise = gatewaySvc
                .createResource('/EM/api/accounting/peergroupvolatilities');
            return createPeerGroupVolatilityCalculationPromise.set(volatility).$promise;
        }

        me.updatePeerGroupVolCalculationPromise = function (volatility) {
            var updatePeerGroupVolCalculationPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/peergroupvolatilities');
            return updatePeerGroupVolCalculationPromise.update(volatility).$promise;
        }

        me.deletePeerGroupCalculationPromise = function (peerGroupVolCalcId) {
            var deletePeerGroupCalculationPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/peergroupvolatilities/:id', { id: peerGroupVolCalcId });
            return deletePeerGroupCalculationPromise.delete().$promise;
        }

        me.getPeerGroupProfilesPromise = function () {
            var getPeerGroupProfilesPromise = gatewaySvc.createResource('/EM/api/accounting/peergroupvolatilities/peergroupprofile');
            var deferredValue = $q.defer();
            var actualPromise = getPeerGroupProfilesPromise.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        me.addPeerGroupTickerPromise = function (tickerInfo) {
            var addPeerGroupTickerPromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/peergroupvolatilities/peergroupprofile/addticker');
            return addPeerGroupTickerPromise.set(tickerInfo).$promise;
        }

        me.updatePeerGroupProfilePromise = function (profile) {
            var updatePeerGroupProfilePromise = gatewaySvc
                .createResourceWithParams('/EM/api/accounting/peergroupvolatilities/peergroupprofile');
            return updatePeerGroupProfilePromise.update(profile).$promise;
        }

        me.deletePeerGroupTickerPromise = function (peerGroupProfileTickerId) {
            var deletePeerGroupTickerPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/peergroupvolatilities/peergroupprofile/:id', { id: peerGroupProfileTickerId });
            return deletePeerGroupTickerPromise.delete().$promise;
        }

        me.getPeerGroupVolatilityRatePrices = function (peerGroupVolatilityId) {
            var pricesPromise = gatewaySvc.createResourceWithParams("/EM/api/accounting/peergroupvolatilities/:id/prices", { id: peerGroupVolatilityId });
            return pricesPromise.query().$promise;
        }

        me.getExerciseMarketValues = function (pageSize, pageNum, filters, sort) {
            var emvPromise = gatewaySvc.createResourceWithParams("/EM/api/accounting/rechargedetails/exercisemarketvalues", { pageNum: pageNum, pageSize: pageSize, filters: filters, sort: sort });
            return emvPromise.query().$promise;
        }

        me.getEmvCountries = function () {
            var emvPromise = gatewaySvc.createResourceWithParams("/EM/api/accounting/rechargedetails/exercisemarketvalues/countries");
            return emvPromise.query().$promise;
        }

        me.updateExerciseMarketValue = function (data) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/rechargedetails/exercisemarketvalues/save/:id', { id: data.exerciseMarketValueId });
            return resource.update(data).$promise;
        }

        me.deleteExerciseMarketValue = function (id) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/rechargedetails/exercisemarketvalues/delete/:id', { id: id });
            return resource.delete().$promise;
        }

        me.getLegalEntities = function () {
            var lePromise = gatewaySvc.createResourceWithParams("/EM/api/accounting/rechargedetails/legalentities");
            return lePromise.query().$promise;
        }

        me.updateLegalEntityStatus = function (data) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/rechargedetails/legalentities/save/:id', { id: data.lookupId });
            return resource.update(data).$promise;
        }

        me.getCountryRules = function () {
            var crPromise = gatewaySvc.createResourceWithParams("/EM/api/accounting/rechargedetails/countryrules");
            return crPromise.query().$promise;
        }

        me.getTaxationRules = function () {
            var trPromise = gatewaySvc.createResourceWithParams("/EM/api/accounting/rechargedetails/countryrules/taxationrules");
            return trPromise.query().$promise;
        }

        me.updateCountryRule = function (data) {
            var crPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/rechargedetails/countryrules/save/:id', { id: data.allocId });
            return crPromise.update(data).$promise;
        }

        me.deleteCountryRule = function (id) {
            var crPromise = gatewaySvc.createResourceWithParams('/EM/api/accounting/rechargedetails/countryrules/delete/:id', { id: id });
            return crPromise.delete().$promise;
        }

        //Period End Close (Snapshot)
        me.getPeriodEndCloseListPromise = function () {
            var resource = gatewaySvc.createResource('/EM/api/accounting/PeriodEndClose');
            return resource.query().$promise;
            //return result.data;
        }

        me.GetNextFiscalPeriodPromise = function (prevPeriodEndCloseId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/PrevPeriodEndClose/:prevPeriodEndCloseId', { prevPeriodEndCloseId: prevPeriodEndCloseId });
            return resource.query().$promise;
        }

        me.createPeriodEndClosePromise = function (periodEndClose) {
            var resource = gatewaySvc.createResource('/EM/api/accounting/PeriodEndClose');
            return resource.set(periodEndClose).$promise;
        }

        me.reportPeriodEndClosePromise = function (id, reported) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/PeriodEndClose/:id', { id: id });
            return resource.update(reported).$promise;
        }
        me.ToggleActivePeriodEndClosePromise = function (id) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/PeriodEndClose/:id', { id: id });
            return resource.delete(id).$promise;
        }
        me.GetLockDownListPromise = function (periodEndCloseId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/LockDown/:periodEndCloseId', { periodEndCloseId: periodEndCloseId });
            return resource.query().$promise;
        }
        me.RemovePeriodEndClosePromise = function (id) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/PeriodEndClose/remove/:id', { id: id });
            return resource.delete(id).$promise;
        }


        ///////////                    Lock Down                   /////////////////////////////

        me.GetAllLockDownListPromise = function () {
            var resource = gatewaySvc.createResource('/EM/api/accounting/LockDown');
            return resource.query().$promise;
        }

        me.CreateLockDownPromise = function (lockdown) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/LockDown');
            return resource.set(lockdown).$promise;
        }

        me.DeleteLockDownPromise = function (lockdownId) {
            var resource = gatewaySvc.createResourceWithParams('/EM/api/accounting/LockDown/:lockdownId', { lockdownId: lockdownId });
            return resource.delete(lockdownId).$promise;
        }

        /////////////////              Equity Holder Attributes         //////////////////////////

        me.getCategoryName = function () {
            let getCategoryNamePromise = gatewaySvc.createResource('/EM/api/EquityHolderAttribute/names');
            return getCategoryNamePromise.query().$promise;
        }
        me.getSelectedCategoryValues = function (categoryid) {
            let getSelectedCategorValuesPromise = gatewaySvc.createResourceWithParams('/EM/api/EquityHolderAttributeMapping/:id/participantValues', { id: categoryid }, true);
            return getSelectedCategorValuesPromise.query({ id: categoryid }).$promise;
        }


        ////////////////              Performance Cycles              /////////////////////////

        me.getPerfCycles = () => {
            let getPerfCyclePromise = gatewaySvc.createResource('/EM/api/award/perfcycles');
            return getPerfCyclePromise.query().$promise;
        }

        me.getPerfCycleById = (perfCycleId) => {
            let getPerfCyclePromise = gatewaySvc.createResourceWithParams('/EM/api/award/perfcycles/:id', { id: perfCycleId });
            return getPerfCyclePromise.query().$promise;
        }

        me.getHybridMetrices = () => {
            let getHybridMetricesPromise = gatewaySvc.createResource('/EM/api/award/perfcycles/hybridmetrices');
            return getHybridMetricesPromise.query().$promise;
        }
    }
})();