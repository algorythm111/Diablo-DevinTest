"use strict";
(function () {
    angular.module("admin.esppProviders").service("esppProviderGateway", svcFn);
    svcFn.$inject = ["gatewaySvc", "$q"];
    function svcFn(gatewaySvc, $q) {
        var me = this;
        me.getEsppProviderListPromise = function () {
            var resource = gatewaySvc.createResource("/em/api/esppprovider/providerlist");
            return resource.query().$promise;
        };
        me.getEsppCompanyListPromise = function () {
            var resource = gatewaySvc.createResource("/em/api/connector/espp/companies");
            return resource.query().$promise;
        };
        me.getConnectorRelationshipsPromise = function () {
            var resource = gatewaySvc.createResource("/em/api/esppprovider/relationships");
            return resource.query().$promise;
        };
        me.saveConfigurationPromise = function (configuration) {
            var resource = gatewaySvc.createResource("/em/api/esppprovider/configuration");
            return resource.set(configuration).$promise;
        };
        me.getEsppTransferFilesPromise = function (companyId, startDate, endDate) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/esppprovider/transfer/files", { companyId: companyId, fromDate: startDate, toDate: endDate });
            return resource.query().$promise;
        };
        me.getEsppTransferStatusPromise = function (companyId, fileId, startDate, endDate) {
            var resource = gatewaySvc.createResourceWithParams("/em/api/esppprovider/transfer/status", { companyId: companyId, fileId: fileId, fromDate: startDate, toDate: endDate });
            return resource.query().$promise;
        };
    }
})();
//# sourceMappingURL=admin.esppProviders.svc.providerGateway.js.map