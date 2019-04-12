(function() {
    angular.module('settings.accounting').controller('settingsPerfSettings', ctrlFn);

    ctrlFn.$inject = ["accountingSvc", "$timeout"];
    function ctrlFn(accountingSvc, $timeout) {
        var vm = this;

        accountingSvc.isInitialized.initialized = true;
        vm.evfSection = {};
        vm.evfSection.open = true;
        vm.epfSection = {};
        vm.epfSection.open = true;
        vm.flagsSection = {};
        vm.flagsSection.open = true;
        vm.toggleAllText = "Collapse All";
        $timeout(function () {
            vm.toggleAll();
        }, 0);
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.evfSection.open = vm.epfSection.open = vm.flagsSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.evfSection.open = vm.epfSection.open = vm.flagsSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }
    }
})();