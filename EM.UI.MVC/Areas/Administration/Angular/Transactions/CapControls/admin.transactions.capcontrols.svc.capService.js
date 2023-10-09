"use strict";
(function () {
    angular.module("admin.transactions")
        .service("capControlSvc", svcFn);
    //Injection notation needed for proper minification
    svcFn.$inject = ["capGatewaySvc", "$q"];
    function svcFn(capGatewaySvc, $q) {
        var vm = this;
        //transfer
        vm.transferCapData = function () {
            var promise = capGatewaySvc.transferCapData();
            return promise;
        };
        //run Cap Table Analytics
        vm.RunCapTableAnalytics = function () {
            var promise = capGatewaySvc.RunCapTableAnalytics();
            return promise;
        };
        vm.lastTransferData = function () {
            var promise = capGatewaySvc.lastTransferData();
            return promise;
        };
        vm.isUserSA = function () {
            var promise = capGatewaySvc.isUserSA();
            return promise;
        };
        vm.downloadDataSet = function (selection) {
            var promise = capGatewaySvc.downloadDataSet(selection);
            return promise;
        };
        vm.resetCapControlData = function () {
            var promise = capGatewaySvc.resetCapControlData();
            return promise;
        };
    }
    ;
})();
//# sourceMappingURL=admin.transactions.capcontrols.svc.capService.js.map