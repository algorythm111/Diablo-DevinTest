"use strict";
(function () {
    angular.module("home").service("homeAlertSvc", svcFn);
    //Injection notation needed for proper minification
    svcFn.$inject = ["$resource", "gatewaySvc", "$sessionStorage"];
    function svcFn($resource, gatewaySvc, $sessionStorage) {
        var me = this;
        var ackCompanyErrorRsc = gatewaySvc.createResource('/EM/api/account/validation/errorcompanyack');
        var ackESPPErrorRsc = gatewaySvc.createResource('/EM/api/account/validation/erroresppack');
        var ackUserMsgRsc = gatewaySvc.createResource('/EM/api/account/usermessages');
        me.ackCompanyError = function () {
            $sessionStorage.homeAlertAckedCompanyErrors = true;
            return ackCompanyErrorRsc.set().$promise;
        };
        me.ackESPPError = function () {
            $sessionStorage.homeAlertAckedEsppErrors = true;
            return ackESPPErrorRsc.set().$promise;
        };
        me.hasAckedCompanyError = function () {
            if ($sessionStorage.homeAlertAckedCompanyErrors) {
                // Account for undefined and defined
                return true;
            }
            else {
                return false;
            }
        };
        me.hasAckedEsppError = function () {
            if ($sessionStorage.homeAlertAckedEsppErrors) {
                // Account for undefined and defined
                return true;
            }
            else {
                return false;
            }
        };
        me.ackUserMsgError = function () {
            $sessionStorage.homeAlertAckedUserMessage = true;
            var msgsPrms = ackUserMsgRsc.query().$promise;
            msgsPrms.then(function (resp) {
                var msgs = resp.data;
                for (var i = 0; i < msgs.length; i++) {
                    var emailID = msgs[i].emailId;
                    var userID = msgs[i].userId;
                    var setPrms = ackUserMsgRsc.set({ "emailId": emailID, "userId": userID }, {}).$promise;
                }
            });
        };
        me.hasAckedUserMessage = function () {
            if ($sessionStorage.homeAlertAckedUserMessage) {
                // Account for undefined and defined
                return true;
            }
            else {
                return false;
            }
        };
    }
})();
//# sourceMappingURL=home.svc.homeAlertSvc.js.map