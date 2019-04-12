(function () {
    angular.module("settings.util")
    .controller("settingsLookupExchangeRatesController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["lookupSvc", "$state", "$q", "$scope", "$confirm", "uiAlertsService"];
    function ctrlFn(lookupSvc, $state, $q, $scope, $confirm, uiAlertsService) {

        var vm = this;
        vm.lookupService = lookupSvc;
        vm.weeks = [];
        vm.selectedWeekIndex = 0;

        vm.selectedRates = { rows: [] };

        // column definitions to be passed into the list page directive
        var columnDefs = [
            { field: 'currencyDescription', displayName: 'CURRENCY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'sunday.exchangeRate', displayName: 'SUNDAY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'monday.exchangeRate', displayName: 'MONDAY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'tuesday.exchangeRate', displayName: 'TUESDAY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'wednesday.exchangeRate', displayName: 'WEDNESDAY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'thursday.exchangeRate', displayName: 'THURSDAY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'friday.exchangeRate', displayName: 'FRIDAY', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'saturday.exchangeRate', displayName: 'SATURDAY', visible: true, enableColumnMenu: false, enableCellEdit: false }

        ];

        vm.gridOptions = {
            columnDefs: columnDefs
        };

        vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
        loadData(vm.selectedWeekIndex);

        function loadData() {
            var exchangeRatesWeeksPromise = vm.lookupService.getExchangeRates();
            $q.all([exchangeRatesWeeksPromise]).then(function (results) {
                vm.weeks = results[0].data;
                vm.loadExchangeRates(vm.selectedWeekIndex);
            });
        };

        vm.loadExchangeRates = function (index) {
            vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
            vm.selectedWeekIndex = index;
            if (vm.weeks) {
                if (vm.weeks.length > 0) {
                    vm.gridOptions.data = vm.weeks[index].exchangeRates;
                }
            }
            vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
        };

        vm.editDetails = function () {
            var asOf = vm.weeks[vm.selectedWeekIndex].dateRange[0];
            $state.go("LookupTables.ExchangeRates.Details", { state: 'edit', date: asOf});
        };

        vm.addNew = function () {
            $state.go("LookupTables.ExchangeRates.Details", { state: 'new', date: new Date() });
        };


        //set up action lists
        vm.actionList = [
            {
                displayName: "NEW EXCHAGE RATE",
                action: vm.addNew
            }, {
                displayName: "EDIT EXCHANGE RATES",
                action: vm.editDetails
            }
        ];

        $scope.$watch(function() {
                return vm.weeks;
            },
            function() {
                if (vm.weeks) {
                    if (vm.weeks.length > 0) {
                        vm.actionList.forEach(function(item) {
                            if (item.displayName === 'EDIT EXCHANGE RATES') {
                                item.disabled = false;
                            }
                        });
                    } else {
                        vm.actionList.forEach(function(item) {
                            if (item.displayName === 'EDIT EXCHANGE RATES') {
                                item.disabled = true;
                            }
                        });
                    }
                } else {
                    vm.actionList.forEach(function (item) {
                        if (item.displayName === 'EDIT EXCHANGE RATES') {
                            item.disabled = true;
                        }
                    });
                    
                }
            });

    };
})();
