"use strict";
/*
 This AngularJS Service is responsible for accessing the Web API layer.
 It is not responsible for any UI related displays.  It should only
 deal with data related access.
*/
(function () {
    angular.module("sessionProfile")
        .service("profileGatewaySvc", svcFn);
    //Injection notation needed for proper minification
    svcFn.$inject = ["$resource", "gatewaySvc", "$q", "accountSvc"];
    function svcFn($resource, gatewaySvc, $q, accountSvc) {
        var me = this;
        me.roleList = [];
        me.companyList = [];
        me.proxyCompanyList = [];
        me.isRoleListDirty = true;
        me.isCompanyListDirty = true;
        me.isProxyCompanyListDirty = true;
        var roleRsc = gatewaySvc.createResource('/EM/api/account/role');
        var companyRsc = gatewaySvc.createResource('/EM/api/account/company');
        var proxyCompanyRsc = gatewaySvc.createResource('/EM/api/account/proxy/company');
        var proxyEquityholderRsc = gatewaySvc.createResource('/EM/api/account/proxy/equityholder');
        var acctUiRsc = gatewaySvc.createResource('/EM/api/account/ui');
        me.getAccountUiPromise = function () {
            var deferredValue = $q.defer();
            var actualPromise = acctUiRsc.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        };
        me.getRolesPromise = function () {
            var retvalDf = $q.defer();
            if (me.isRoleListDirty) {
                var prms = roleRsc.query().$promise;
                prms.then(function (result) {
                    var resultData = result.data;
                    if (resultData.length > 0) {
                        me.roleList = result.data;
                        me.isRoleListDirty = false;
                        retvalDf.resolve(me.roleList);
                    }
                    else {
                        retvalDf.reject({ status: '418', data: { message: "Error: No Roles returned" } });
                    }
                });
            }
            else {
                retvalDf.resolve(me.roleList);
            }
            return retvalDf.promise;
        };
        me.getCompaniesPromise = function (roleid) {
            var retvalDf = $q.defer();
            if (me.isCompanyListDirty) {
                var prms = companyRsc.query({ roleID: roleid }).$promise;
                prms.then(function (result) {
                    var resultData = gatewaySvc.propToArray(result.data);
                    if (resultData.length > 0) {
                        me.companyList = gatewaySvc.propToArray(result.data);
                        me.isCompanyListDirty = false;
                        retvalDf.resolve(me.companyList);
                    }
                    else {
                        // Reject with a mocked response
                        retvalDf.reject({ status: 418, data: { message: "Error: No Companies returned" } });
                    }
                });
            }
            else {
                retvalDf.resolve(me.companyList);
            }
            return retvalDf.promise;
        };
        me.getProxyCompanies = function () {
            var defer = $q.defer();
            if (me.isProxyCompanyListDirty) {
                var prms = proxyCompanyRsc.query().$promise;
                prms.then(function (resp) {
                    me.proxyCompanyList = gatewaySvc.propToArray(resp.data);
                    me.isProxyCompanyListDirty = false;
                    defer.resolve(me.proxyCompanyList);
                });
            }
            else {
                defer.resolve(me.proxyCompanyList);
            }
            return defer.promise;
        };
        me.getProxyEquityholders = function (searchTerm) {
            var defer = $q.defer();
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var prms = proxyEquityholderRsc.query({ searchTerm: searchTerm, limit: 50 }).$promise;
            prms.then(function (resp) {
                defer.resolve(resp.data);
            });
            prms.catch(function (resp) {
                defer.reject(resp);
            });
            return defer.promise;
        };
        me.getRolesLookupPromises = function () {
            var retval = {
                roleListPromise: null,
                roleLookupPromise: null
            };
            var roleLookupDeferred = $q.defer();
            var rolesDeferred = $q.defer();
            var roleLookup = {};
            var roleid;
            var rolePromise = me.getRolesPromise();
            rolePromise.then(function (roleList) {
                for (var i = 0; i < roleList.length; i++) {
                    roleid = roleList[i].id;
                    roleLookup[roleid] = roleList[i];
                }
                roleLookupDeferred.resolve(roleLookup);
            });
            rolePromise.catch(function (respError) {
                if (respError.status == 418) {
                    roleLookupDeferred.reject(respError);
                }
            });
            retval.roleListPromise = rolePromise;
            retval.roleLookupPromise = roleLookupDeferred.promise;
            return retval;
        };
        /*
        Setters
        */
        me.setRole = function (roleid) {
            accountSvc.setAccountDirty();
            me.isCompanyListDirty = true;
            me.isProxyCompanyListDirty = true;
            return roleRsc.set(roleid + "").$promise;
        };
        me.setCompany = function (companyid) {
            me.isProxyCompanyListDirty = true;
            accountSvc.setAccountDirty();
            return companyRsc.set(companyid + "").$promise;
        };
        me.setProxyCompany = function (proxyCompanyID) {
            accountSvc.setAccountDirty();
            return proxyCompanyRsc.set(proxyCompanyID + "").$promise;
        };
        me.setProxyEquityHolder = function (proxyEquityholderID) {
            accountSvc.setAccountDirty();
            return proxyEquityholderRsc.set(proxyEquityholderID + "").$promise;
        };
    }
})();
//# sourceMappingURL=sessionProfile.svc.profileGatewaySvc.js.map