(function () {
    angular.module("admin.esppOfferingPeriods").controller("adminEsppOfferingPeriodsDetailController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService"];

    function ctrlFn(adminEsppOfferingPeriodsService) {
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;

    }
})();