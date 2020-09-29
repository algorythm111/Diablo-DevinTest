(function () {
    angular.module("admin.transactions").service("performanceTrueUpService", serviceFn);

    serviceFn.$inject = ["performanceTrueUpGateway", "$localStorage"];

    function serviceFn(performanceTrueUpGateway, $localStorage) {
        var vm = this;
        vm.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        vm.formatShareNumber = function () {
            return 'formatNumberLocale:' + vm.sharePrecision;
        }

        vm.getProcessedPerformanceTrueUps = function () {
            var getPromise = performanceTrueUpGateway.getProcessedPerformanceTrueUps();
            return getPromise;
        }

        vm.resetPerformanceTrueUpEvents = function (vestingScheduleIds) {
            var putPromise = performanceTrueUpGateway.resetPerformanceTrueUpEvents(vestingScheduleIds);
            return putPromise;
        }
    }
})();