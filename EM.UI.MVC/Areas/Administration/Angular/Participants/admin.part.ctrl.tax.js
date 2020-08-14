(function () {
    angular.module("admin.participants")
    .controller("adminParticipantTaxController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "uiAlertsService", "uiGridConstants", "$localStorage", "$confirm", "$q"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, uiAlertsService, uiGridConstants, $localStorage, $confirm, $q) {
        var vm = this;
        uiAlertsService.alerts = [];
        vm.valSvc = validationService;
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.participantService.validationContext.activeForm = 'Tax';
        vm.taxWithholding = {};
        vm.taxWithholding.taxYear = new Date().getFullYear();
        vm.taxWithholding.taxItem = null;
        vm.taxWithholding.ytdAmount = 0;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.spinnerStatus = { active: false };

        // validation
        $scope.$watch('taxForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.participantService.validationContext.taxForm = value;

                //Force the field validation
                if (vm.participantService.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.taxForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.taxForm);
        });

        vm.clearFn = function () {
            vm.taxWithholding = {};
            vm.taxWithholding.taxYear = new Date().getFullYear();
            vm.taxWithholding.taxItem = null;
            vm.taxWithholding.ytdAmount = 0;
        }


        vm.setTaxWithholding = function () {
            uiAlertsService.clearAlerts();
            if (vm.taxWithholding.taxItem == null) {
                uiAlertsService.createErrorAlert('Tax item required');
            }
            if (vm.taxWithholding.ytdAmount < 0 || angular.isUndefined(vm.taxWithholding.ytdAmount)) {
                uiAlertsService.createErrorAlert('Withholding must be 0 or greater');
            }
            vm.saveChangesFn(vm.taxWithholding);
        }

        vm.deleteTaxWithholding = function () {
            var promises = [];

            $confirm({
                    text:
                        'Deleting a Tax Withhholding is permanent and cannot be undone. The Tax Withholding will be permanently deleted. Do you want to proceed?'
                },
                { size: 'sm' }).then(
                function() {
                    uiAlertsService.clearAlerts();
                    vm.spinnerStatus.active = true;

                    vm.selectedTaxWithholding.forEach(function(taxWithholdings) {
                        promises.push(vm.participantService.deleteTaxWithholding(taxWithholdings.taxItem.id, vm.participantService.equityHolderId, taxWithholdings.taxYear, taxWithholdings.ytdAmount));
                        vm.gridOptions.data.splice(vm.gridOptions.data.indexOf(taxWithholdings), 1);
                    });

                    $q.all(promises).then(function(results) {
                            var successfulCount = 0;

                            results.forEach(function(result) {
                                if (result.successful) successfulCount++;
                            });

                            if (successfulCount === vm.selectedTaxWithholding.length) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + successfulCount + ' tax withholding(s).';
                            } else {
                                alert.type = 'warning';
                                alert.message = 'Unable to delete all tax withholding(s).';
                            }
                            uiAlertsService.clearAlerts();
                            uiAlertsService.addNewAlert(alert);

                            vm.participantService.equityHolder.taxWithholdings = vm.gridOptions.data;

                            vm.selectedTaxWithholding = [];

                            vm.spinnerStatus.active = false;

                        },
                        function(err) {
                            uiAlertsService.clearAlerts(alert);
                            uiAlertsService.createErrorAlert(err);
                            vm.spinnerStatus.active = false;

                        });
                });

        }

        vm.getTaxFilterOptions = function () {
            var opts = [];
            vm.participantService.taxItemOptions.forEach(function (item) {
                var thing = { id: item, value: item.name };
                opts.push(thing);
            });
            return opts;
        }


        vm.gridOptions = {
            columnDefs: [
                { field: 'taxYear', displayName: 'Tax Year', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, sort: { direction: uiGridConstants.DESC } },
                { field: 'taxItem', displayName: 'Tax Item', cellTemplate: '<div class="ui-grid-cell-contents">{{row.entity.taxItem.name}}</div>', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor', editDropdownOptionsFunction: vm.getTaxFilterOptions },
                { field: 'ytdAmount', displayName: 'YTD Amount', enableColumnMenu: false, cellFilter: 'customCurrency : 2', type: 'number', cellClass: 'part-grid-align-number-right', headerCellClass: 'grid-align-left', enableCellEdit: vm.safeForReadOnly }
            ]
        }

        vm.formatDecimal = function() {
            if (angular.isNumber(vm.taxWithholding.ytdAmount)) {
                vm.taxWithholding.ytdAmount = vm.taxWithholding.ytdAmount.toFixed(2);
            }
        }


        // Save changes to a withholding
        vm.saveChangesFn = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();

            var savingItem = rowEntity;
            delete savingItem.$$hashKey;
            delete savingItem.taxItem.$$hashKey;
            var savePromise = vm.participantService.saveTaxWithholding(savingItem);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();

                    // check for dupes, and if none add to the grid
                    var shouldAdd = true;

                    for (var i = 0; i < vm.gridOptions.data.length; i++) {
                        if (vm.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                            vm.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                            if (angular.isDefined(oldValue)) {
                                if (oldValue.id !== rowEntity.taxItem.id) {
                                    shouldAdd = false;
                                    continue;
                                }
                            } else {
                                shouldAdd = false;
                                vm.gridOptions.data[i].ytdAmount = rowEntity.ytdAmount;
                            }
                        }   
                    }
                    vm.clearFn();

                    if (shouldAdd) {
                        vm.gridOptions.data.push(rowEntity);
                    }
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        // Get Data
        if (angular.isDefined(vm.participantService.equityHolder.taxWithholdings) && vm.participantService.equityHolder.taxWithholdings.length > 0) {
            vm.gridOptions.data = vm.participantService.equityHolder.taxWithholdings;
        } else {
            var dataPromise = vm.participantService.getTaxWithholdingHistory(vm.participantService.equityHolderId);
            dataPromise.then(function (data) {
                vm.gridOptions.data = data.data;
            });
        }



    };
})();