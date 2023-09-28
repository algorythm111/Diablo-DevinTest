module account {
    function profileGatewayService($resource: ng.resource.IResourceService, gatewaySvc: GatewayService, $q: ng.IQService, accountSvc: any) {
        var me = this;

        var roleResource = gatewaySvc.createResource('/EM/api/account/role');
        var companyResource = gatewaySvc.createResource('/EM/api/account/company');
        var proxyCompanyResource = gatewaySvc.createResource('/EM/api/account/proxy/company');
        var proxyEquityholderResource = gatewaySvc.createResource('/EM/api/account/proxy/equityholder');
        var acctUiResource = gatewaySvc.createResource('/EM/api/account/ui');

        me.getAccountUiPromise = () => {
            var deferredValue = $q.defer();
            var actualPromise = acctUiResource.query().$promise;
            actualPromise.then((result: any) => {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };

        me.getRolesPromise = () => roleResource.query().$promise;

        me.setRole = (roleId: any) => roleResource.set(roleId + "").$promise;

        me.getCompaniesPromise = () => companyResource.query().$promise;

        me.setCompany = companyId => companyResource.set(companyId + "").$promise;

        me.getProxyCompaniesPromise = () => proxyCompanyResource.query().$promise;

        me.setProxyCompany = (proxyCompanyId: any) => proxyCompanyResource.set(proxyCompanyId + "").$promise;

        me.getProxyEquityholdersPromise = searchTerm => {
            var defer = $q.defer();
            var promise = proxyEquityholderResource.query({ searchTerm: searchTerm, limit: 10 }).$promise;
            promise.then(resp => {
                defer.resolve(resp.data);
            });
            promise.catch(resp => {
                defer.reject(resp);
            });
            return defer.promise;
        };

        me.setProxyEquityholder = (proxyEquityholderId: string) => {
            return proxyEquityholderResource.set(proxyEquityholderId + "").$promise;
        };

        me.changePassword = changePasswordDto => {
            var rsc = gatewaySvc.createResourceWithParams("/em/api/account/password");
            return rsc.update(changePasswordDto).$promise;
        };

        me.resetPassword = resetPasswordDto => {
            var rsc = gatewaySvc.createResourceWithParams("/em/api/account/reset-password");
            return rsc.update(resetPasswordDto).$promise;
        };
    }

    profileGatewayService.$inject = ["$resource", "gatewaySvc", "$q", "accountSvc"];
    accountModule.service("acctProfileGatewaySvc", profileGatewayService);
}
