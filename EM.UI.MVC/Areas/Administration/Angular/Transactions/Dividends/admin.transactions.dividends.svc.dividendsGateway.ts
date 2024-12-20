(function() {
    angular.module("admin.transactions").service("dividendsGateway", serviceFn);

    serviceFn.$inject = ["$resource", "gatewaySvc", "$q"];

    function serviceFn($resource, gatewaySvc, $q) {
        var vm = this;

        vm.getDividendAndDeuListResource = function (pageSize, pageNum, asOfDate, filters, sort, loadAll, isPreview) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/dividends/dividendsanddeus",
                {
                    pageSize: pageSize, pageNum: pageNum, asOfDate: asOfDate, filters: filters, sort: sort, loadAll: loadAll, isPreview: isPreview
                });
            return resource.query().$promise;
        }

        vm.getDividendDetails = function (dividendId, isPreviewDetail) {
            var detailsResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividend", { id: dividendId, isPreviewDetail: isPreviewDetail });
            return detailsResource.query().$promise;
        }

        vm.getDividendEquivalentDetails = function (deuId, isPreviewDetail) {
            var detailsResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendequivalent", { id: deuId, isPreviewDetail: isPreviewDetail });
            return detailsResource.query().$promise;
        }

        vm.getDividendPreview = function (dividend) {
            var previewResource = gatewaySvc.createResource("/em/api/dividends/preview");
            return previewResource.set(dividend).$promise;
        }

        vm.getDividendEquivalentsPreview = function (dividend) {
            var previewResource = gatewaySvc.createResource("/em/api/dividends/dividendequivalents/preview");
            return previewResource.set(dividend).$promise;
        }

        vm.processDividend = function (dividend) {
            var createResource = gatewaySvc.createResource("/em/api/dividends/dividend");
            return createResource.set(dividend).$promise;
        }

        vm.processDividendEquivalent = function (dividend) {
            var createResource = gatewaySvc.createResource("/em/api/dividends/dividendequivalent");
            return createResource.set(dividend).$promise;
        }

        vm.deleteDividend = function(dividendId) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividend", { id: dividendId });
            return deleteResource.delete().$promise;
        }

        vm.deleteDivEquivalentTransaction = function(divEquivalentId) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/divequivalenttransaction", { id: divEquivalentId });
            return deleteResource.delete().$promise;
        }

        vm.deleteDividendTransaction = function (id) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendtransaction", { id: id });
            return deleteResource.delete().$promise;
        }

        vm.deleteDividendEquivalent = function(deId) {
            var deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendequivalent", { id: deId });
            return deleteResource.delete().$promise;
        }

        vm.saveDividend = function(id, dividend) {
            var saveResource = gatewaySvc.createResourceWithParams("/em/api/dividends/:id/dividendequivalent", { id: id });
            return saveResource.update(dividend).$promise;
        }

        vm.getAwardLabels = function() {
            var labelsResource = gatewaySvc.createResourceWithParams("/em/api/lookup/category/:id", { id: 26 });
            return labelsResource.query().$promise;
        }

        vm.getSecurityListPromise = function () {
            var securityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        vm.getPlanListPromise = function () {
            var planListResource = gatewaySvc.createResource('/EM/api/plan');
            var deferredValue = $q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        vm.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/marketprice', { asOfDate: asOfDate, stockOptionPlanId: stockOptionPlanId, grantType: grantType }, false);
            return apiResource.query().$promise;
        };


        vm.getSecurityMarketPrice = function (asOfDate, securityId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/:id/marketprice', { asOfDate: asOfDate, id: securityId }, false);
            return apiResource.query().$promise;
        };

        vm.getSecurityCurrency = function (securityId) {
            var apiResource = gatewaySvc.createResourceWithParams('/em/api/securities/detail/:id/securitycurrency', {id: securityId }, false);
            return apiResource.query().$promise;
        };
        vm.getPlanSecurityCurrency = function (planId) {
            const apiResource = gatewaySvc.createResourceWithParams(`/EM/api/plan/detail/${planId}/plansecuritycurrency`);
            return apiResource.query().$promise;
        }

        vm.getDividendTransactions = function(pageSize, pageNum) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/dividends/transactions", { page: pageNum, pageSize: pageSize });
            return apiResource.query().$promise;
        }

        vm.getDividendEquivalentTransactions = function (pageSize, pageNum) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/dividends/dividendequivalents/transactions", { page: pageNum, pageSize: pageSize });
            return apiResource.query().$promise;
        }

        vm.getSchemaPropertyValueByName = function(name, defaultValue) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/schema/schemapropertyvalue", { name: name, defaultValue: defaultValue});
            return apiResource.query().$promise;
        }
        vm.deletePreviewDividendAndDeu = function (id, isDeu) {
            let deleteResource = gatewaySvc
                .createResourceWithParams("/em/api/dividends/:id/dividendanddeutransactionpreview", { id: id, isDeu: isDeu });
            return deleteResource.delete().$promise;
        }
    }
})();