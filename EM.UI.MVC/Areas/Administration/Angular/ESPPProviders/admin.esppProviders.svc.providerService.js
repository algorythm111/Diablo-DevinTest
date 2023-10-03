"use strict";
(function () {
    angular.module("admin.esppProviders").service("esppProviderService", svcFn);
    svcFn.$inject = ["esppProviderGateway", "$q"];
    function svcFn(esppProviderGateway, $q) {
        var me = this;
        me.gateway = esppProviderGateway;
        me.validationContext = {};
        me.isLoading = true; // spinner
        me.eqhCodeVisible = true;
        if (!me.connectorRelationships) {
            // Initialize connector relationship list once as they do not change often.
            me.connectorRelationships = [];
            me.gateway.getConnectorRelationshipsPromise()
                .then(function (result) {
                me.connectorRelationships = result.data;
            });
        }
        me.getConnectorRelationships = function () {
            return me.connectorRelationships;
        };
        me.getProviderList = function () {
            return me.gateway.getEsppProviderListPromise();
        };
        me.getEsppCompanyList = function () {
            return me.gateway.getEsppCompanyListPromise();
        };
        me.saveConfiguration = function (configuration) {
            return me.gateway.saveConfigurationPromise(configuration);
        };
        me.getEsppTransferFiles = function (companyId, startDate, endDate) {
            return me.gateway.getEsppTransferFilesPromise(companyId, startDate, endDate);
        };
        me.getEsppTransferStatus = function (companyId, fileId, startDate, endDate) {
            return me.gateway.getEsppTransferStatusPromise(companyId, fileId, startDate, endDate);
        };
    }
})();
//# sourceMappingURL=admin.esppProviders.svc.providerService.js.map