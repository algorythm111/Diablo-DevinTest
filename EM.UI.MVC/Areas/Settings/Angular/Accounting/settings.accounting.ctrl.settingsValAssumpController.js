(function () {
    angular.module('settings.accounting').controller('settingsValAssumpController', ctrlFn);

    ctrlFn.$inject = ["accountingSvc", "$scope", "$timeout", "$localStorage", "roleEnum", "uiAlertsService"];
    function ctrlFn(accountingSvc, $scope, $timeout, $localStorage, roleEnum, uiAlertsService) {
        var vm = this;
        uiAlertsService.clearAlerts();

        accountingSvc.isInitialized.initialized = true;
        vm.expectedTermSection = {};
        vm.expectedTermSection.open = true;
        vm.dividendSection = {};
        vm.dividendSection.open = true;
        vm.volatilitiesSection = {};
        vm.volatilitiesSection.open = true;
        vm.esppVolatilityRates = {};
        vm.esppVolatilityRates.open = true;
        vm.pgvSection = {};
        vm.pgvSection.open = true;
        vm.peerGroupProfile = {};
        vm.peerGroupProfile.open = true;
        vm.toggleAllText = "Collapse All";
        vm.isEsppRole = false;
        vm.enablePGV = $localStorage.userProfileLocal.enablePGV;

        if ((userProfile.roleId === roleEnum.ESPP_Plan_Admin) ||
            (userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ANONYMOUS) || 
            (userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            vm.isEsppRole = true;
        }

        $timeout(function() {
            vm.toggleAll();
        },0);
        vm.toggleAll = function () {
            if (vm.toggleAllText == "Collapse All") {
                vm.expectedTermSection.open = vm.dividendSection.open = vm.esppVolatilityRates.open = vm.volatilitiesSection.open = vm.pgvSection.open = vm.peerGroupProfile.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.expectedTermSection.open = vm.dividendSection.open = vm.esppVolatilityRates.open = vm.volatilitiesSection.open = vm.pgvSection.open = vm.peerGroupProfile.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        $scope.$on('AnExpectedTermAdded', function () {
            $scope.$broadcast('refreshVolatilityRates');
        });

    }
})();