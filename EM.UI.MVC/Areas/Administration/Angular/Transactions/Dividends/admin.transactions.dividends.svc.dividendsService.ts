(function() {
    angular.module("admin.transactions").service("dividendsService", serviceFn);

    serviceFn.$inject = ["dividendsGateway", "$localStorage"];

    function serviceFn(dividendsGateway, $localStorage) {
        var vm = this;
        vm.dividendsGateway = dividendsGateway;
        vm.enableDividendProcessingNextgen = $localStorage.userProfileLocal.dividendProcessingNextgenEnabled;
        vm.enableResidualCarryForward = $localStorage.userProfileLocal.enableResidualCarryForward;

        vm.getDividendAndDeuListPromise = function (pageSize, pageNum, asOfDate, filters, sort, loadAll, isPreview) {
            var promise = vm.dividendsGateway.getDividendAndDeuListResource(pageSize, pageNum, asOfDate, filters, sort, loadAll, isPreview);
             return promise;
        }

        vm.getDividendDetails = function(id, isPreviewDetail = false) {
            var promise = vm.dividendsGateway.getDividendDetails(id, isPreviewDetail);
            return promise;
        }

        vm.getDividendEquivalentDetails = function (id, isPreviewDetail = false) {
            var promise = vm.dividendsGateway.getDividendEquivalentDetails(id, isPreviewDetail);
            return promise;
        }

        vm.getDividendPreview = function(dividend) { 
            var promise = vm.dividendsGateway.getDividendPreview(dividend);
            return promise;
        }

        vm.getDividendEquivalentsPreview = function (dividend) {
            var promise = vm.dividendsGateway.getDividendEquivalentsPreview(dividend);
            return promise;
        }

        vm.processDividend = function (dividend) {
            var promise = vm.dividendsGateway.processDividend(dividend);
            return promise;
        }

        vm.processDividendEquivalent = function (dividend) {
            var promise = vm.dividendsGateway.processDividendEquivalent(dividend);
            return promise;
        }
        vm.deleteDividend = function(id) {
            var promise = vm.dividendsGateway.deleteDividend(id);
            return promise;
        }

        vm.deleteDividendEquivalent = function(id) {
            var promise = vm.dividendsGateway.deleteDividendEquivalent(id);
            return promise;
        }

        vm.deleteDivEquivalentTransaction = function(id) {
            var promise = vm.dividendsGateway.deleteDivEquivalentTransaction(id);
            return promise;
        }

        vm.deleteDividendTransaction = function(id) {
            var promise = vm.dividendsGateway.deleteDividendTransaction(id);
            return promise;
        }

        vm.saveDividend = function(id, dividend) {
            var promise = vm.dividendsGateway.saveDividend(id, dividend);
            return promise;
        }

        vm.getSecurityList = function () {
            var securityListPromise = vm.dividendsGateway.getSecurityListPromise();
            return securityListPromise;
        };

        vm.getPlanList = function () {
            var planListPromise = vm.dividendsGateway.getPlanListPromise();
            return planListPromise;
        }

        vm.getAwardLabels = function() {
            var labelsPromise = vm.dividendsGateway.getAwardLabels();
            return labelsPromise;
        }

        vm.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType) {
            var marketPricePromise = vm.dividendsGateway.getMarketPrice(asOfDate, stockOptionPlanId, grantType);
            return marketPricePromise;
        };

        vm.getSecurityCurrency = function (securityId) {
            var securityCurrencyPromise = vm.dividendsGateway.getSecurityCurrency(securityId);
            return securityCurrencyPromise;
        };

        vm.getPlanSecurityCurrency = function (planId) {
            var securityCurrencyPromise = vm.dividendsGateway.getPlanSecurityCurrency(planId);
            return securityCurrencyPromise;
        };

        vm.getSecurityMarketPrice = function (asOfDate, securityId) {
            var marketPricePromise = vm.dividendsGateway.getSecurityMarketPrice(asOfDate, securityId);
            return marketPricePromise;
        };

        vm.getDividendEquivalentTransactions = function (pageSize, pageNum) {
            var promise = vm.dividendsGateway.getDividendEquivalentTransactions(pageSize, pageNum);
            return promise;
        }
        
        vm.getDividendTransactions = function (pageSize, pageNum) {
            var promise = vm.dividendsGateway.getDividendTransactions(pageSize, pageNum);
            return promise;
        }
        
        vm.getSchemaPropertyValueByName = function (name, defaultValue) {
            var promise = vm.dividendsGateway.getSchemaPropertyValueByName(name, defaultValue);
            return promise;
        }
        vm.deletePreviewDividendAndDeu = function (id, isDeu) {
            let promise = vm.dividendsGateway.deletePreviewDividendAndDeu(id, isDeu);
            return promise;
        }
    }
})();