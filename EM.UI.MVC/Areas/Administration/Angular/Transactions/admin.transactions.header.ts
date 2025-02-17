(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsHeaderCtrl", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$stateParams", "$localStorage", "$q"];

    function ctrlFn(transactionSvc, $stateParams, $localStorage, $q) {
        var vm = this;
        vm.transactionSvc = transactionSvc;
        var pathArray = window.location.pathname.split('/');
        vm.transactionSvc.isInitialized.initialized = true;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];
        vm.enableResidualCarryForward = vm.localStorage["enableResidualCarryForward"];
        vm.IsCapTableAnalyticsCompany = $localStorage["userProfileLocal"].isCapTableAnalyticsCompany;
        vm.showPIUTab = vm.localStorage.showPIU;
        vm.showTransferGrant = vm.localStorage.grantTransfersEnabled;
        // only show seed capital tab if enabled in schema properties and have convertible debt or safe securities setup in settings
        vm.HasSeedCapital = false;
        vm.EnableLongShares = vm.localStorage.enableLongShares === true;

        if (vm.localStorage.enableSeedCapital && vm.accessibleMenus.indexOf('ADMINISTRATION.TRANSACTIONS.SEEDCAPITAL') > -1) {
            // TODO this code causes the Seed Capital tab to flash, must fix
            vm.transactionSvc.getSeedCapOptions().then((result) => {
                vm.HasSeedCapital = !!result.seedCapitalSecurities?.length;
            });
        }
    }
})();