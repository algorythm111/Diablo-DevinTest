(function () {
    angular.module('settings.accounting').controller('settingsPerfSettings', ctrlFn);

    ctrlFn.$inject = ["accountingSvc", "$timeout", "$localStorage"];
    function ctrlFn(accountingSvc, $timeout, $localStorage) {
        var vm = this;

        accountingSvc.isInitialized.initialized = true;
        vm.apfSection = {};
        vm.apfSection.open = true;
        vm.evfSection = {};
        vm.evfSection.open = true;
        vm.epfSection = {};
        vm.epfSection.open = true;
        vm.flagsSection = {};
        vm.flagsSection.open = true;
        vm.toggleAllText = "Collapse All";
        vm.capTableAnalyticsEnabled = $localStorage["userProfileLocal"].capTableAnalyticsEnabled;
        //$timeout(function () {
        //    vm.toggleAll();
        //}, 0);
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.apfSection.open = vm.evfSection.open = vm.epfSection.open = vm.flagsSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.apfSection.open = vm.evfSection.open = vm.epfSection.open = vm.flagsSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }
    }
})();