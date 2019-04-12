(function() {
    "use strict";

    angular.module("settings.company").service("companyGatewaySvc", gatewaySvcFunction);

    gatewaySvcFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function gatewaySvcFunction($resource, gatewaySvc, $q) {
        var me = this;

        me.getCompanyDetail = function(companyId) {
            var getCompanyDetails = gatewaySvc
                .createResourceWithParams("/EM/api/company/:companyId", { companyId: companyId });
            return getCompanyDetails.query().$promise;
        };

        me.getOptions = function(companyId) {
            var getOptions = gatewaySvc
                .createResourceWithParams("/em/api/company/:companyId/options", { companyId: companyId });
            return getOptions.query().$promise;
        };

        me.getSecurities = function () {
            var getSecurities = gatewaySvc.createResource("/em/api/securities");
            return getSecurities.query().$promise;
        }

        me.updateCompany = function (company) {
            var updateCompany = gatewaySvc.createResourceWithParams("/em/api/company/:companyId", { companyId: company.Id });
            return updateCompany.update(company).$promise;
        };

        me.createCompany = function(company) {
            var createCompany = gatewaySvc.createResourceWithParams("/em/api/company");
            return createCompany.set(company).$promise;
        };

        me.getBrokerDetails = function (brokerId) {
            var brokerDetails = gatewaySvc.createResourceWithParams("/em/api/broker/companybroker/:brokerId", { brokerId: brokerId });
            return brokerDetails.query().$promise;
        };

        me.testFtpConnection = function(ftpProfile) {
            var ftpConnection = gatewaySvc.createResourceWithParams("/em/api/company/ftptest");
            return ftpConnection.set(ftpProfile).$promise;
        };

        me.uploadLogo = function(image, companyId) {
            var uploadLogo = gatewaySvc.basicFilePostResource("/em/api/company/:companyId/upload", { companyId: companyId });
            return uploadLogo.set(image).$promise;
        };

        me.deleteLogo = function (companyId) {
            var deletePromise = gatewaySvc.createResourceWithParams("/em/api/company/:companyId/logo", { companyId: companyId });
            return deletePromise.delete().$promise;
        }
    }

})();