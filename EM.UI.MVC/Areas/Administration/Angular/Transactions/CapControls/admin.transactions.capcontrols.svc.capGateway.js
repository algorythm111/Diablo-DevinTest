"use strict";
(function () {
    angular.module("admin.transactions")
        .service("capGatewaySvc", svcFn);
    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var vm = this;
        vm.transferCapData = function () {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/capcontrols/transferCapData');
            var updatePromise = updateResource.update().$promise;
            return updatePromise;
        };
        vm.RunCapTableAnalytics = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/capcontrols/runCapTableAnalytics');
            return resource.query().$promise;
        };
        vm.lastTransferData = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/capcontrols/lastTransferData');
            return resource.query().$promise;
        };
        vm.isUserSA = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/capcontrols/isUserSA');
            return resource.query().$promise;
        };
        vm.resetCapControlData = function () {
            var updateResource = gatewaySvc.createResourceWithParams('/em/api/capcontrols/resetData');
            var updatePromise = updateResource.update().$promise;
            return updatePromise;
        };
        vm.downloadDataSet = function (selection) {
            var resource = gatewaySvc.createResourceWithParams('/em/api/capcontrols/downloadDataObjects', { selection: selection });
            var promise = resource.query().$promise;
            return promise;
        };
    }
    ;
})();
//# sourceMappingURL=admin.transactions.capcontrols.svc.capGateway.js.map