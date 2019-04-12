(function () {
    angular.module("settings.espplookups").controller("settingsEsppLookupListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["settingsEsppLookupsService", "$state", "$q", "$scope", "$confirm", "uiAlertsService", "$localStorage"];
    function ctrlFn(settingsEsppLookupsService, $state, $q, $scope, $confirm, uiAlertsService, $localStorage) {

        var vm = this;
        vm.lookupService = settingsEsppLookupsService;
        vm.categories = [];
        vm.selectedCategoryIndex = -1;
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPLOOKUPS") }, 10);
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        $scope.selectedValues = { rows: [] };

        // column definitions to be passed into the list page directive
        vm.columnDefs = [
            { field: 'value', displayName: 'LOOKUP VALUE', visible: true, enableColumnMenu: false, enableCellEdit : false},
            { field: 'description', displayName: 'LOOKUP DESCRIPTION', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'parentLookupValue.value', displayName: 'PARENT LOOKUP VALUE', visible: true, enableColumnMenu: false, enableCellEdit: false },
            { field: 'parentLookupValue.description', displayName: 'PARENT LOOKUP DESCRIPTION', visible: true, enableColumnMenu: false, enableCellEdit: false }
        ];

        vm.gridOptions = {
            columnDefs: vm.columnDefs,
            tabIndex: 0
           
        };
        
        
        vm.lookupService.isInitialized.intialized = false;
        loadData();
        

        function loadData() {
            var categoriesPromise = vm.lookupService.getlookupCategories();
            $q.all([categoriesPromise]).then(function (results) {
                vm.categories = results[0].data;
            }).finally(function () {
                vm.lookupService.isInitialized.intialized = true;
            });
        };

        vm.loadLookupValues = function (id, index) {
            vm.lookupService.isInitialized.intialized = false;
            vm.selectedCategoryIndex = index;

            if (vm.categories[index].lookupValues.length === 0) {
                var promise = vm.lookupService.getlookupListByCategoryId(id);
                
                promise.then(function (result) {
                    vm.categories[index].lookupValues = result.data.lookupValues;
                    vm.gridOptions.data = vm.categories[index].lookupValues;
                }).catch(function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                }).finally(function () {
                    vm.lookupService.isInitialized.intialized = true;
                });
            } else {
                vm.gridOptions.data = vm.categories[index].lookupValues;
                vm.lookupService.isInitialized.intialized = true;
            }
        };

        vm.viewDetail = function (rowEntity) {
            window.location.href = '/em/Settings/ESPPLookups/Detail/'+rowEntity.id;
        };

        vm.addNew = function () {
            window.location.href = '/em/Settings/ESPPLookups/Detail';
        }

        vm.deleteSelected = function () {
            uiAlertsService.clearAlerts();
            $confirm({ text: 'Deleting the selected lookups cannot be reversed. Depending on the number of lookups it may take a long time to delete. Continue?' },
                    { size: 'sm' })
                .then(function () {
                    vm.lookupService.isInitialized.intialized = false;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + $scope.selectedValues.rows.length + ' lookup(s).'
                    };
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];

                    $scope.selectedValues.rows.forEach(function (lookup) {
                        promises.push(vm.lookupService.deleteLookupChanges(lookup.id));
                    });

                    $q.all(promises)
                        .then(function (results) {
                            var successCount = 0;

                            results.forEach(function (result) {
                                if (result.successful) successCount++;
                            });

                            if (successCount === $scope.selectedValues.rows.length) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + successCount + ' lookup(s).';
                            }

                            uiAlertsService.clearAlerts();
                            uiAlertsService.addNewAlert(alert);

                            $scope.selectedValues = { rows: [] };
                            vm.categories[vm.selectedCategoryIndex].lookupValues = [];
                            vm.loadLookupValues(vm.categories[vm.selectedCategoryIndex].id, vm.selectedCategoryIndex);
                        }, function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                            vm.lookupService.isInitialized.intialized = true;
                        });
                });
        };

        //set up action lists
        vm.actionList = [
            {
                displayName: "NEW LOOKUP",
                action: vm.addNew,
                safeForReadOnly: false
            }, {
                displayName: "DELETE SELECTED",
                action: vm.deleteSelected,
                disabled: true
            }
        ];

        $scope.$watch('selectedValues.rows', function () {
            if (!vm.safeForReadOnly) return;
            if ($scope.selectedValues.rows.length === 0) {
                vm.actionList.every(function (item) {
                    if (item.displayName === 'DELETE SELECTED') {
                        item.disabled = true;
                        return false;
                    }
                    return true;
                });
            } else {
                vm.actionList.every(function (item) {
                    if (item.displayName === 'DELETE SELECTED') {
                        item.disabled = false;
                        return false;
                    }
                    return true;
                });
            }
        });

    }
})();
