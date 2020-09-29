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
        vm.IsCapTableAnalyticsCompany = $localStorage["userProfileLocal"].isCapTableAnalyticsCompany;
        vm.showPIUTab = vm.localStorage.showPIU;
        // only show seed capital tab if enabled in schema properties and have convertible debt or safe securities setup in settings
        vm.HasSeedCapital = false;
        vm.EnableLongShares = vm.localStorage.enableLongShares === true;

        var promises = {
            seedCapOptions: vm.transactionSvc.getSeedCapOptions()
    };
        $q.all(promises).then(function(results) {
            var data = results.seedCapOptions.seedCapitalSecurities;
            if (data.length > 0 && vm.localStorage.enableSeedCapital) {
                vm.HasSeedCapital = true;
            }
        });
    }
})();