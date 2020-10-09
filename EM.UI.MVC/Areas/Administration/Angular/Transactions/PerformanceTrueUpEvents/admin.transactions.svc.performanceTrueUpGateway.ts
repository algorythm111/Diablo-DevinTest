(function () {
    angular.module("admin.transactions").service("performanceTrueUpGateway", serviceFn);

    serviceFn.$inject = ["gatewaySvc"];

    function serviceFn(gatewaySvc) {
        var vm = this;

        vm.getProcessedPerformanceTrueUps = function () {
            var apiResource = gatewaySvc.createResource("/em/api/award/performanceTrueUpEvents");
            return apiResource.query().$promise;
        }

        vm.resetPerformanceTrueUpEvents = function (vestingScheduleIds) {
            var apiResource = gatewaySvc.createResourceWithParams("/em/api/award/performanceTrueUpEvents/reset");
            return apiResource.update(vestingScheduleIds).$promise;;
        }
    }
})();