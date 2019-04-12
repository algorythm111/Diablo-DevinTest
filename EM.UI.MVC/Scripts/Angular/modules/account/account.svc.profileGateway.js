(function () {
    angular.module("account")
    .service("acctProfileGatewaySvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["$resource", "gatewaySvc", "$q", "accountSvc"];
    function svcFn($resource, gatewaySvc, $q, accountSvc) {
        var me = this;

        var roleResource = gatewaySvc.createResource('/EM/api/account/role');
        var companyResource = gatewaySvc.createResource('/EM/api/account/company');
        var proxyCompanyResource = gatewaySvc.createResource('/EM/api/account/proxy/company');
        var proxyEquityholderResource = gatewaySvc.createResource('/EM/api/account/proxy/equityholder');
        var acctUiResource = gatewaySvc.createResource('/EM/api/account/ui');

        me.getAccountUiPromise = function () {
            var deferredValue = $q.defer();
            var actualPromise = acctUiResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getRolesPromise = function () {
            return roleResource.query().$promise;
        }

        me.setRole = function(roleId) {
            return roleResource.set(roleId + "").$promise;
        }

        me.getCompaniesPromise = function() {
            return companyResource.query().$promise;
        }

        me.setCompany = function (companyId){        
            return companyResource.set(companyId + "").$promise;
        }

        me.getProxyCompaniesPromise = function() {
            return proxyCompanyResource.query().$promise;
        }
        
        me.setProxyCompany = function(proxyCompanyId) {
            return proxyCompanyResource.set(proxyCompanyId + "").$promise;
        }

        me.getProxyEquityholdersPromise = function (searchTerm) {
            var defer = $q.defer();
            var promise = proxyEquityholderResource.query({ searchTerm: searchTerm, limit: 10 }).$promise;
            promise.then(function (resp) {
                defer.resolve(resp.data);
            });
            promise.catch(function (resp) {
                defer.reject(resp);
            });
            return defer.promise;
        }

        me.setProxyEquityholder = function(proxyEquityholderId) {
            return proxyEquityholderResource.set(proxyEquityholderId + "").$promise;
        }

        me.changePassword = function (changePasswordDto) {
            var rsc = gatewaySvc.createResourceWithParams("/em/api/account/password");
            return rsc.update(changePasswordDto).$promise;
        }
       


    }
})();