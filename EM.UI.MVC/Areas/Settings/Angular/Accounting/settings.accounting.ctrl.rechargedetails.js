(function () {
    angular.module('settings.accounting').controller('rechargeDetailsController', ctrlFn);

    ctrlFn.$inject = ["accountingSvc", "$scope", "$timeout", "$sessionStorage", "$location", "uiAlertsService", "$q", "$filter"];
    function ctrlFn(accountingSvc, $scope, $timeout, $sessionStorage, $location, uiAlertsService, $q, $filter) {
        var vm = this;
        vm.isInitialized = false;
        vm.accountingSvc = accountingSvc;

        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.emvSection.open = vm.emvSection.open = vm.leSection.open = vm.crlSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.emvSection.open = vm.emvSection.open = vm.leSection.open = vm.crlSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.emvSection = {
            open: true,
            columnDefs: [
                { field: 'description', displayName: 'COUNTRY', visible: true, enableColumnMenu: false },
                { field: 'effectiveDate', displayName: 'EFFECTIVE DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center' },
                { field: 'marketValueDisplay', displayName: 'EXERCISE MARKET VALUE', visible: true, enableColumnMenu: false, type: "number", cellClass: 'grid-align-right' }
            ],
            dataPager: function (pageSize, pageNum, theDate, filters, sort) {
                if (filters && filters.length === 0) {
                    filters = null;
                }

                if (sort && !sort.sortColumn) {
                    sort = null;
                } else if (sort && sort.sortColumn === "marketValueDisplay") {
                    sort.sortColumn = "exermarketvalue";
                }

                var getDataPromise = accountingSvc.getExerciseMarketValues(pageSize, pageNum, filters, sort);
                return getDataPromise;
            },
            dataTransformer: function (data) {
                angular.forEach(data, function (item) {
                    if (item.marketValue) {
                        item.marketValueDisplay = $filter('number')(item.marketValue, 6);
                    }

                    if (item.effectiveDate) {
                        item.effectiveDate = new Date(item.effectiveDate);
                    }
                    
                });

                return data;
            }
        };

        vm.leSection = { open: true };
        vm.allLegalEntities = null;
        vm.eligibleLegalEntities = null;
        vm.selectedColumns = null;
        vm.availableColumns = null;

        vm.crlSection = {
            open: true,
            columnDefs: [
                { field: 'description', displayName: 'COUNTRY', visible: true, enableColumnMenu: false },
                { field: 'rule', displayName: 'RULE', visible: true, enableColumnMenu: false },
                { field: 'basis', displayName: 'BASIS', visible: true, enableColumnMenu: false }
            ],
            dataPager: function () {
                var getDataPromise = accountingSvc.getCountryRules();
                return getDataPromise;
            }
        };
        
        // init the page
        vm.initPage = function () {
            vm.isInitialized = false;
            var promises = [];

            // Legal Entities
            var lePromise = accountingSvc.getLegalEntities();
            promises.push(lePromise);
            lePromise.then(function (data) {
                vm.allLegalEntities = data.legalEntities;
                vm.availableColumns = data.legalEntities;
                vm.eligibleLegalEntities = data.eligibleLegalEntities;
                vm.selectedColumns = data.eligibleLegalEntities;
            });
            lePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            
            $q.all(promises).then(function () {
                vm.isInitialized = true;
            });
        }
        
        // legal entities
        var storagePrefix = "ui-grid-" + $location.absUrl();
        vm.storage = $sessionStorage[storagePrefix];
        vm.selectButtonDisable = true;
        vm.unselectButtonDisable = true;
        vm.previouslySelectedIndex = -1;
        vm.currentSelectedColumns = [];
        vm.currentAvailableColumns = [];

        vm.clickAvailableColumn = function (column, $event) {
            var columnsToAdd = [];
            if ($event.shiftKey && vm.previouslySelectedIndex != -1) {
                var firstIndex = vm.previouslySelectedIndex;
                var secondIndex = vm.availableColumns.indexOf(column);
                if (vm.availableColumns.indexOf(column) < vm.previouslySelectedIndex) {
                    var temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                columnsToAdd = vm.availableColumns.slice(firstIndex, secondIndex + 1);
            } else {
                if (!$event.ctrlKey) {
                    vm.currentAvailableColumns = [];
                }
                columnsToAdd.push(column);
            }
            vm.previouslySelectedIndex = vm.availableColumns.indexOf(column);
            columnsToAdd.forEach(function (column) {
                if (vm.currentAvailableColumns.indexOf(column) > -1) {
                    var index = vm.currentAvailableColumns.indexOf(column);
                    if (!$event.shiftKey) {
                        vm.currentAvailableColumns.splice(index, 1);
                    }
                } else {
                    vm.currentAvailableColumns.push(column);
                }
            });
        }

        vm.clickSelectedColumn = function (column, $event) {
            var columnsToAdd = [];
            if ($event.shiftKey && vm.previouslySelectedIndex != -1) {
                var firstIndex = vm.previouslySelectedIndex;
                var secondIndex = vm.selectedColumns.indexOf(column);
                if (vm.selectedColumns.indexOf(column) < vm.previouslySelectedIndex) {
                    var temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                columnsToAdd = vm.selectedColumns.slice(firstIndex, secondIndex + 1);
            } else {
                if (!$event.ctrlKey) {
                    vm.currentSelectedColumns = [];
                }
                columnsToAdd.push(column);
            }
            vm.previouslySelectedIndex = vm.selectedColumns.indexOf(column);
            columnsToAdd.forEach(function (column) {
                if (vm.currentSelectedColumns.indexOf(column) > -1) {
                    var index = vm.currentSelectedColumns.indexOf(column);
                    if (!$event.shiftKey) {
                        vm.currentSelectedColumns.splice(index, 1);
                    }
                } else {
                    vm.currentSelectedColumns.push(column);
                }
            });
        }

        vm.selectAvailableColumn = function () {
            if (vm.currentAvailableColumns.length > 0) {
                vm.currentAvailableColumns.forEach(function (column) {
                    vm.selectedColumns.push(column);
                    var removalIndex = vm.availableColumns.indexOf(column);
                    vm.availableColumns.splice(removalIndex, 1);
                });
                vm.selectButtonDisable = true;
                vm.unselectButtonDisable = false;
                vm.currentSelectedColumns = vm.currentAvailableColumns;
                vm.currentAvailableColumns = [];
            }
            vm.previouslySelectedIndex = -1;

            //save the selections
            updateRecharEntities(vm.currentSelectedColumns, true);

        }

        vm.unselectSelectedColumn = function () {
            if (vm.currentSelectedColumns.length > 0) {
                vm.currentSelectedColumns.forEach(function (column) {
                    vm.availableColumns.push(column);
                    var removalIndex = vm.selectedColumns.indexOf(column);
                    vm.selectedColumns.splice(removalIndex, 1);

                });
                vm.selectButtonDisable = false;
                vm.unselectButtonDisable = true;
                vm.currentAvailableColumns = vm.currentSelectedColumns;
                vm.currentSelectedColumns = [];
            }
            vm.previouslySelectedIndex = -1;

            //save the selections
            updateRecharEntities(vm.currentAvailableColumns, false);
        }
        
        function updateRecharEntities(entities, rechargeEligible) {
            vm.isInitialized = false;
            var entityPromises = [];
            
            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert({ type: "info", message: "Saving Legal Entities..." });

            entities.forEach(function (entity) {
                entity.rechargeEligible = rechargeEligible;
                var promise = accountingSvc.updateLegalEntityStatus(entity);

                entityPromises.push(promise);
                promise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

            });

            $q.all(entityPromises).then(function () {
                uiAlertsService.clearAlerts();
                vm.isInitialized = true;
                uiAlertsService.addNewAlert({ type: "success", message: "Successfully saved Legal Entities." });
            });
        }

        vm.initPage();
    }
})();