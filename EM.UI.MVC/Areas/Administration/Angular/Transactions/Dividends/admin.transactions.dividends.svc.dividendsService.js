(function() {
    angular.module("admin.transactions").service("dividendsService", serviceFn);

    serviceFn.$inject = ["dividendsGateway"];

    function serviceFn(dividendsGateway) {
        var me = this;
        me.dividendsGateway = dividendsGateway;
        me.getDividendsListPromise = function (pageSize, pageNum, asOfDate, filters, sort, loadAll) {
            var promise = me.dividendsGateway.getDividendsListResource(pageSize, pageNum, asOfDate, filters, sort, loadAll);
            return promise;
        }

        me.getDividendEquivalentsListPromise = function (pageSize, pageNum, asOfDate, filters, sort, loadAll) {
            var promise = me.dividendsGateway.getDividendEquivalentsListResource(pageSize, pageNum, asOfDate, filters, sort, loadAll);
            return promise;
        }

        me.getDividendDetails = function(id) {
            var promise = me.dividendsGateway.getDividendDetails(id);
            return promise;
        }

        me.getDividendEquivalentDetails = function(id) {
            var promise = me.dividendsGateway.getDividendEquivalentDetails(id);
            return promise;
        }

        me.getDividendPreview = function(dividend) {
            var promise = me.dividendsGateway.getDividendPreview(dividend);
            return promise;
        }

        me.getDividendEquivalentsPreview = function (dividend) {
            var promise = me.dividendsGateway.getDividendEquivalentsPreview(dividend);
            return promise;
        }

        me.processDividend = function (dividend) {
            var promise = me.dividendsGateway.processDividend(dividend);
            return promise;
        }

        me.processDividendEquivalent = function (dividend) {
            var promise = me.dividendsGateway.processDividendEquivalent(dividend);
            return promise;
        }
        me.deleteDividend = function(id) {
            var promise = me.dividendsGateway.deleteDividend(id);
            return promise;
        }

        me.deleteDividendEquivalent = function(id) {
            var promise = me.dividendsGateway.deleteDividendEquivalent(id);
            return promise;
        }

        me.deleteDivEquivalentTransaction = function(id) {
            var promise = me.dividendsGateway.deleteDivEquivalentTransaction(id);
            return promise;
        }

        me.deleteDividendTransaction = function(id) {
            var promise = me.dividendsGateway.deleteDividendTransaction(id);
            return promise;
        }

        me.saveDividend = function(id, dividend) {
            var promise = me.dividendsGateway.saveDividend(id, dividend);
            return promise;
        }

        me.getSecurityList = function () {
            var securityListPromise = me.dividendsGateway.getSecurityListPromise();
            return securityListPromise;
        };

        me.getPlanList = function () {
            var planListPromise = me.dividendsGateway.getPlanListPromise();
            return planListPromise;
        }

        me.getAwardLabels = function() {
            var labelsPromise = me.dividendsGateway.getAwardLabels();
            return labelsPromise;
        }

        me.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType) {
            var marketPricePromise = me.dividendsGateway.getMarketPrice(asOfDate, stockOptionPlanId, grantType);
            return marketPricePromise;
        };
        me.getSecurityMarketPrice = function (asOfDate, securityId) {
            var marketPricePromise = me.dividendsGateway.getSecurityMarketPrice(asOfDate, securityId);
            return marketPricePromise;
        };

        me.getDividendEquivalentTransactions = function (pageSize, pageNum) {
            var promise = me.dividendsGateway.getDividendEquivalentTransactions(pageSize, pageNum);
            return promise;
        }
        
        me.getDividendTransactions = function (pageSize, pageNum) {
            var promise = me.dividendsGateway.getDividendTransactions(pageSize, pageNum);
            return promise;
        }
        
        me.getSchemaPropertyValueByName = function (name, defaultValue) {
            var promise = me.dividendsGateway.getSchemaPropertyValueByName(name, defaultValue);
            return promise;
        }

        //me.getSchemaPropertyValueByName = function (name, defaultValue) {
        //    var promise = me.dividendsGateway.getSchemaPropertyValueByName(name, defaultValue);
        //    return promise;
        //}

    }
})();