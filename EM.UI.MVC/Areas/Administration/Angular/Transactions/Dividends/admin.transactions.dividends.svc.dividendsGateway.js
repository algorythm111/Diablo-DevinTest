(function() {
    angular.module("admin.transactions").service("dividendsGateway", serviceFn);

    serviceFn.$inject = ["$resource", "gatewaySvc", "$q"];

    function serviceFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getDividendsListResource = function (pageSize, pageNum, asOfDate, filters, sort, loadAll) {
            var dividendsResource = gatewaySvc.createResourceWithParams("/em/api/dividends",
                {
                    pageSize: pageSize, pageNum: pageNum, asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
                });
            return dividendsResource.query().$promise;
        }

        me.getDividendEquivalentsListResource = function (pageSize, pageNum, asOfDate, filters, sort, loadAll) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/dividends/dividendequivalents",
                {
                    pageSize: pageSize, pageNum: pageNum, asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll
                });
            return resource.query().$promise;
        }

        me.getDividendDetails = function(dividendId) {
            var detailsResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividend", { id: dividendId });
            return detailsResource.query().$promise;
        }

        me.getDividendEquivalentDetails = function (deuId) {
            var detailsResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendequivalent", { id: deuId });
            return detailsResource.query().$promise;
        }

        me.getDividendPreview = function (dividend) {
            var previewResource = gatewaySvc.createResource("/em/api/dividends/preview");
            return previewResource.set(dividend).$promise;
        }

        me.getDividendEquivalentsPreview = function (dividend) {
            var previewResource = gatewaySvc.createResource("/em/api/dividends/dividendequivalents/preview");
            return previewResource.set(dividend).$promise;
        }

        me.processDividend = function (dividend) {
            var createResource = gatewaySvc.createResource("/em/api/dividends/dividend");
            return createResource.set(dividend).$promise;
        }

        me.processDividendEquivalent = function (dividend) {
            var createResource = gatewaySvc.createResource("/em/api/dividends/dividendequivalent");
            return createResource.set(dividend).$promise;
        }

        me.deleteDividend = function(dividendId) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividend", { id: dividendId });
            return deleteResource.delete().$promise;
        }

        me.deleteDivEquivalentTransaction = function(divEquivalentId) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/divequivalenttransaction", { id: divEquivalentId });
            return deleteResource.delete().$promise;
        }

        me.deleteDividendTransaction = function (id) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendtransaction", { id: id });
            return deleteResource.delete().$promise;
        }

        me.deleteDividendEquivalent = function(deId) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendequivalent", { id: deId });
            return deleteResource.delete().$promise;
        }

        me.saveDividend = function(id, dividend) {
            var saveResource = gatewaySvc.createResourceWithParams("/em/api/dividends/:id/dividendequivalent", { id: id });
            return saveResource.update(dividend).$promise;
        }

        me.getAwardLabels = function() {
            var labelsResource = gatewaySvc.createResourceWithParams("/em/api/lookup/category/:id", { id: 26 });
            return labelsResource.query().$promise;
        }

        me.getSecurityListPromise = function () {
            var securityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getPlanListPromise = function () {
            var planListResource = gatewaySvc.createResource('/EM/api/plan');
            var deferredValue = $q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', { asOfDate: asOfDate, stockOptionPlanId: stockOptionPlanId, grantType: grantType }, false);
            return apiResource.query().$promise;
        };


        me.getSecurityMarketPrice = function (asOfDate, securityId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/:id/marketprice', { asOfDate: asOfDate, id: securityId }, false);
            return apiResource.query().$promise;
        };

        me.getDividendTransactions = function(pageSize, pageNum) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/dividends/transactions", { page: pageNum, pageSize: pageSize });
            return apiResource.query().$promise;
        }

        me.getDividendEquivalentTransactions = function (pageSize, pageNum) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/dividends/dividendequivalents/transactions", { page: pageNum, pageSize: pageSize });
            return apiResource.query().$promise;
        }

        //me.getSchemaPropertyValueByName = function (name, defaultValue) {
        //    var apiResource = gatewaySvc.createResourceWithParams("/em/api/schema/schemapropertyvalue", { name: name, defaultValue: defaultValue });
        //    return apiResource.query().$promise;
        //}
    }
})();