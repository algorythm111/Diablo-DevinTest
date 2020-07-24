(function() {
    "use strict";

    angular.module("settings.company").service("companyGatewaySvc", gatewaySvcFunction);
    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];

    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        this.getCompanyDetail = function(companyId) {
            var getCompanyDetails = gatewaySvc
                .createResourceWithParams("/EM/api/company/:companyId", { companyId: companyId });
            return getCompanyDetails.query().$promise;
        };

        this.getOptions = function(companyId) {
            var getOptions = gatewaySvc
                .createResourceWithParams("/em/api/company/:companyId/options", { companyId: companyId });
            return getOptions.query().$promise;
        };

        this.getSecurities = function () {
            var getSecurities = gatewaySvc.createResource("/em/api/securities");
            return getSecurities.query().$promise;
        };

        this.updateCompany = function (company) {
            var updateCompany = gatewaySvc.createResourceWithParams("/em/api/company/:companyId", { companyId: company.Id });
            return updateCompany.update(company).$promise;
        };

        this.createCompany = function(company) {
            var createCompany = gatewaySvc.createResourceWithParams("/em/api/company");
            return createCompany.set(company).$promise;
        };

        this.getBrokerDetails = function (brokerId) {
            var brokerDetails = gatewaySvc.createResourceWithParams("/em/api/broker/companybroker/:brokerId", { brokerId: brokerId });
            return brokerDetails.query().$promise;
        };

        this.testFtpConnection = function(ftpProfile) {
            var ftpConnection = gatewaySvc.createResourceWithParams("/em/api/company/ftptest");
            return ftpConnection.set(ftpProfile).$promise;
        };

        this.uploadLogo = function(image, companyId) {
            var uploadLogo = gatewaySvc.basicFilePostResource("/em/api/company/:companyId/upload", { companyId: companyId });
            return uploadLogo.set(image).$promise;
        };

        this.deleteLogo = function (companyId) {
            var deletePromise = gatewaySvc.createResourceWithParams("/em/api/company/:companyId/logo", { companyId: companyId });
            return deletePromise.delete().$promise;
        };
    }
})();
