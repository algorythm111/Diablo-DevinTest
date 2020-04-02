"use strict";
/////<reference path="~/Scripts/jasmine/jasmine.js"/>
/////<reference path="~/Scripts/angular.js"/>
/////<reference path="~/Scripts/angular-mocks.js"/>
/////<reference path="~/Scripts/angular-cookies.min.js"/>
/////<reference path="~/Scripts/angular-resource.min.js"/>
/////<reference path="~/Scripts/ngStorage-master/ngStorage.min.js"/>
/////<reference path="~/Scripts/angular-animate.min.js"/>
/////<reference path="~/Scripts/angular-ui-router.min.js"/>
/////<reference path="~/Content/node_modules/angular-treasure-overlay-spinner/src/treasure-overlay-spinner.js"/>
/////<reference path="~/Scripts/angular-ui/ui-bootstrap-tpls.min.js"/>
/////<reference path="~/Scripts/Angular/modules/tokenmgmt/tokenmgmt.module.js"/>
/////<reference path="~/Scripts/Angular/modules/tokenmgmt/tokenmgmt.svc.tokenSvc.js"/>
/////<reference path="~/Scripts/Angular/modules/gateway/gateway.module.js"/>
/////<reference path="~/Scripts/Angular/modules/gateway/gateway.config.httpinterceptor.js"/>
/////<reference path="~/Scripts/Angular/modules/gateway/gateway.constants.js"/>
/////<reference path="~/Scripts/Angular/modules/gateway/gateway.module.js"/>
/////<reference path="~/Scripts/Angular/modules/gateway/gateway.svc.gatewaySvc.js"/>
/////<reference path="~/Scripts/Angular/modules/account/account.module.js"/>
/////<reference path="~/Scripts/Angular/modules/account/account.svc.accountSvc.js"/>
/////<reference path="~/Areas/SessionProfile/Angular/sessionProfile.module.js"/>
/////<reference path="~/Areas/SessionProfile/Angular/sessionProfile.svc.profileGatewaySvc.js"/>
/////<reference path="~/Areas/SessionProfile/Angular/sessionProfile.svc.profileSvc.js"/>
//describe("SessionProfile Service Test", function() {
//    var profileSvc = null;
//    var $sessionStorage = null;
//    var profileGatewaySvc = null;
//    var $rootScope = null;
//    var accountSvc = null;
//    beforeEach(module("sessionProfile"));
//    describe('Testing Initial Construction of Service', function () {
//        beforeEach(inject(function ($injector) {
//            profileSvc = $injector.get('profileSvc');
//        }));
//        it('verify spinner flags exist and are set', function() {
//            expect(profileSvc.spinner.role.active).toEqual(true);
//            expect(profileSvc.spinner.company.active).toEqual(true);
//            expect(profileSvc.spinner.proxyCompany.active).toEqual(true);
//            expect(profileSvc.spinner.proxyEquityholder.active).toEqual(true);
//            expect(profileSvc.spinner.startProfileSetup.active).toEqual(true);
//        });
//        describe('Testing Verify initial data from storage', function() {
//            beforeEach(inject(function($injector) {
//                $sessionStorage = $injector.get('$sessionStorage');
//            }));
//            it('Verify that if local storage is empty, a sessionProfile object is created and stored by the service.', function() {
//                expect($sessionStorage.sessionProfile).toEqual({});
//            });
//            it('Verify that if local storage is populated, that data is hydrated to the service', function() {
//                var roleChoice = "roleID";
//                var companyChoice = "coID";
//                var proxyCoReq = "proxyCompanyReqBoolean";
//                var proxyCoChoice = "proxyCoID";
//                var proxyEqhChoice = "proxyEqhID";
//                $sessionStorage.sessionProfile.roleChoice = roleChoice;
//                $sessionStorage.sessionProfile.companyChoice = companyChoice;
//                $sessionStorage.sessionProfile.proxyCompanyRequired = proxyCoReq;
//                $sessionStorage.sessionProfile.proxyCompanyChoice = proxyCoChoice;
//                $sessionStorage.sessionProfile.proxyEquityholderChoice = proxyEqhChoice;
//                // This should hydrate from storage.  
//                profileSvc.initDefaultsFromStorage();
//                expect(profileSvc.roleChoice).toEqual(roleChoice);
//                expect(profileSvc.companyChoice).toEqual(companyChoice);
//                expect(profileSvc.proxyCompanyRequired).toEqual(proxyCoReq);
//                expect(profileSvc.proxyCompanyChoice).toEqual(proxyCoChoice);
//                expect(profileSvc.proxyEquityholderChoice).toEqual(proxyEqhChoice);
//            });
//        });
//    });
//    describe('Basic Function Execution', function() {
//        beforeEach(inject(function ($injector) {
//            profileSvc = $injector.get('profileSvc');
//            $sessionStorage = $injector.get('$sessionStorage');
//        }));
//        it("Verify resetUserAcks function resets sessionStorage",function() {
//            profileSvc.resetUserAcks();
//            expect($sessionStorage.homeAlertAckedUserMessage).toEqual(false);
//            expect($sessionStorage.homeAlertAckedEsppErrors).toEqual(false);
//            expect($sessionStorage.homeAlertAckedCompanyErrors).toEqual(false);
//        });
//    })
//    describe('Testing Role Functions', function () {
//        function fakeGetRolesLookupPromises($q, resolveRoleLookupPromise, resolveRolePromise) {
//            var defer1 = $q.defer();
//            var defer2 = $q.defer();
//            defer1.resolve(resolveRoleLookupPromise);
//            defer2.resolve(resolveRolePromise);
//            return { roleLookupPromise: defer1.promise, roleListPromise: defer2.promise };
//        }
//        // reminder $q requires a digest cycle for then to be called
//        beforeEach(inject(function ($injector, $q) {
//            profileGatewaySvc = $injector.get('profileGatewaySvc');
//            profileSvc = $injector.get('profileSvc');
//            $rootScope = $injector.get('$rootScope');
//            accountSvc = $injector.get('accountSvc');
//            spyOn(profileGatewaySvc, "getRolesLookupPromises").and.returnValue(fakeGetRolesLookupPromises($q, 'foo', 'bar'));
//            spyOn(accountSvc, "getAccountPromise").and.callFake(function () {
//               var d = $q.defer();
//               d.resolve();
//               return d.promise;
//            })
//            spyOn(profileSvc, "selectRole").and.callFake(function () {/*Do nothing*/ });
//        }));
//        it('Verify the spinner is going', function() {
//            expect(profileSvc.spinner.role.active).toEqual(true);
//        });
//        it('Verify that the role list was called', function() {
//            var retval = profileSvc.initRoleLists();
//            expect(profileGatewaySvc.getRolesLookupPromises).toHaveBeenCalled();
//        });
//        it('Verify that initRoleLists returns data properly', function() {
//            var retval = profileSvc.initRoleLists();
//            expect(retval).not.toBeNull();
//            var testRoleLookupResult = null; 
//            var testRoleResult = null;
//            retval.roleLookupPromise.then(function(result) {
//                testRoleLookupResult = result;   
//            });
//            retval.roleListPromise.then(function (result) {
//                testRoleResult = result;   
//            });
//            $rootScope.$apply();
//            expect(profileSvc.selectRole).toHaveBeenCalled();
//            expect(testRoleLookupResult).toEqual("foo");
//            expect(testRoleResult).toEqual("bar");
//        });
//    });
//    describe('Testing Company Functions', function() {
//    });
//    describe('Testing Proxy Company Functions', function() {
//    });
//    describe('Testing Proxy Equityholder Functions', function(){
//    });
//    describe('Testing Redirections', function() {
//    });
//});
//# sourceMappingURL=sessionProfile.svc.profileSvc.spec.js.map