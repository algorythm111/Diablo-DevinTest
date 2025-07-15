(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctTaxEntitySetupController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "$uibModal", "$q", "$scope", "validationService", "uiGridConstants", "deleteService", "$localStorage", "$confirm"];

    function controllerFn(accountingSvc, uiAlertsService, $uibModal, $q, $scope, validationService, uiGridConstants, deleteService, $localStorage, $confirm) {
        var vm = this;
        accountingSvc.isInitialized.initialized = false;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;        
        vm.enabledTaxRateDriver = $localStorage.userProfileLocal.enabledTaxRateDriver;

        vm.isTabReadOnly = () => {
            return accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.CorporateTaxEntities);
        }

        vm.selectedRows = [];
        vm.taxRateDriver;
        vm.newTaxRateDriver;
        vm.availableDriver = [];
        vm.defaultTaxEntity = {};
        vm.taxRateDriverName;
        vm.gridOptions = {
            columnDefs: [
                { field: 'taxEntityCode', displayName: 'Tax Entity Code', enableColumnMenu: false, enableCellEdit: (!vm.isTabReadOnly() && !vm.enabledTaxRateDriver) },
                {
                    field: 'taxEntityDescription', displayName: 'Tax Entity Description', enableColumnMenu: false, enableCellEdit: (!vm.isTabReadOnly() && !vm.enabledTaxRateDriver)},
                    ...(!vm.enabledTaxRateDriver ? [{
                    field: 'corporateDefault', displayName: 'Corporate Default', enableColumnMenu: false, enableCellEdit: !vm.isTabReadOnly(),
                    cellClass: 'grid-align-center', headerCellClass: 'grid-align-center',
                    cellTemplate: '<div class="checkbox">' +
                        '<input disabled type="checkbox" ng-model="row.entity.corporateDefault" ng-checked="{{COL_FIELD}}"/>' +
                        '<label></label>' +
                        '</div>',
                    editableCellTemplate:
                        "<div class=\"p-0\"><form name=\"inputForm\">" +
                        "<div class=\"checkbox grid-checkbox-wrap\">" +
                        "<input class=\"grid-checkbox\" type=\"checkbox\" ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown " +
                        "ng-model=\"MODEL_COL_FIELD\">" +
                        "<label></label>" +
                        "</form>" +
                        "</div>" +
                        "</div>",
                    cellFilter: 'friendlyBoolFilter',
                    filter: {
                        term: '1',
                        type: uiGridConstants.filter.SELECT,
                        selectOptions: [{ value: 'Yes', label: 'Yes' }, { value: 'No', label: 'No' }]
                    },
                    filterCellFiltered: true
                }] : []),
                {
                    field: 'action', displayName: 'Action', enableColumnMenu: false, enableCellEdit: false,
                    cellTemplate: '<button ng-click="grid.appScope.vm.rowActionFn(row.entity.id)" class="btn btn-primary input-sm">ADD, VIEW, EDIT TAX RATES</button>',
                    enableFiltering: false
                }
            ]
        }

        accountingSvc.isInitialized.intialized = false;

        // Show Tax Entity Rates
        vm.showTaxEntityRatesModal = function(taxEntityId) {
            $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.taxentityrates.html",
                controller: "taxEntityRatesController",
                controllerAs: 'ctrl',
                size: 'xl',
                resolve: {
                    TaxEntityId: function() {
                        return taxEntityId;
                    }
                }
            });

        }

        // Create Tax Entity
        vm.createTaxEntity = function () {
            var activeForm = $scope.taxEntityForm;

            if (activeForm.$error.required) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
            }
            else {
                accountingSvc.isInitialized.initialized = false;

                var savePromise = accountingSvc.createTaxEntity(vm.taxEntity);
                var alert = {
                    type: "info",
                    message: "Saving Tax Entity..."
                }
                uiAlertsService.addNewAlert(alert);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        var alert = {
                            type: "success",
                            message: "Saved."
                        }
                        uiAlertsService.addNewAlert(alert);
                        vm.taxEntity.id = result.createdIds[0];
                        vm.gridOptions.data.push(vm.taxEntity);
                        vm.taxEntity = {};
                    } else {
                        result.externalErrors.forEach();
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                    accountingSvc.isInitialized.initialized = true;
                });
            }
        }

        // Save Tax Entity
        vm.saveChangesFn = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();
            var taxEntity = {
                id: rowEntity.id,
                companyId: rowEntity.companyId,
                taxEntityCode: rowEntity.taxEntityCode,
                taxEntityDescription: rowEntity.taxEntityDescription,
                corporateDefault: rowEntity.corporateDefault
            }
            var savePromise = accountingSvc.updateTaxEntity(taxEntity);
            savePromise.then(function (result) {
                if (result.successful) {
                    vm.reloadData();
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });


        }

        // Delete Selected
        vm.deleteSelected = function () {

            var success = deleteService.confirmAndDelete(
               'Deleting these tax entities cannot be reversed. Continue?',
               'sm',
               vm.selectedRows,
               'tax entity codes',
               vm,
               accountingSvc.isInitialized.initialized,
               uiAlertsService,
               accountingSvc.deleteTaxEntity,
                null,
                function(res) {
                    vm.selectedRows = [];
                }
              );
        }

        vm.showConfirmationTaxRateDriver = function () {
            if(vm.newTaxRateDriver == undefined)
            {
                return;
            }
            
            $confirm({ title: 'WARNING', text: 'New Tax Entity Code will be created based on the value from selected Participant Attribute. Participant Attribute will be Tax Rate Driver for Corporate Tax Entities. Participant Tax Entity Code will be aligned with the selected Tax Rate Driver. This process is expected to take longer. Are you sure you want to do this?'}, { size: 'sm' }).then(
                function () {
                    vm.taxRateDriver = vm.newTaxRateDriver;
                    vm.saveTaxRateDriver();
                }).catch(function(){
                    vm.newTaxRateDriver = vm.taxRateDriver;
                });
        }

        vm.saveTaxRateDriver = function() {
            var savePromise = accountingSvc.saveTaxRateDriver(vm.taxRateDriver);
                var alert = {
                    type: "info",
                    message: "Saving Tax Rate Driver..."
                }
                uiAlertsService.addNewAlert(alert);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        var alert = {
                            type: "success",
                            message: "Saved."
                        }
                        uiAlertsService.addNewAlert(alert);
                        vm.taxEntity.id = result.createdIds[0];
                        vm.gridOptions.data.push(vm.taxEntity);
                        vm.taxEntity = {};
                    } else {
                        result.externalErrors.forEach();
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    accountingSvc.isInitialized.initialized = true;
                });
                savePromise.finally(function () {
                    uiAlertsService.clearAlerts();
                    vm.reloadData();
                });
        }

        vm.reloadData = function() {
            var dataPromise = accountingSvc.getTaxEntities();
            dataPromise.then(function (data) {
                if (vm.enabledTaxRateDriver) {
                    vm.defaultTaxEntity = data.find(d => d.corporateDefault);
                    data = data.filter(d => !d.corporateDefault);
                }
                vm.gridOptions.data = data;
            });

            dataPromise.finally(function () {
                accountingSvc.isInitialized.initialized = true;
                if (vm.enabledTaxRateDriver) vm.taxRateDriverName = vm.availableDriver.filter(d => d.id === vm.newTaxRateDriver)[0].name;
            });
        }

        $q.all([
            accountingSvc.getTaxEntities(),
            accountingSvc.getTaxRateDriver()
        ]).then(function (results) {
            if (vm.enabledTaxRateDriver) {
                vm.defaultTaxEntity = results[0].find(d => d.corporateDefault);
                results[0] = results[0].filter(d => !d.corporateDefault);
                vm.taxRateDriverName = results[1].data.taxRateDriverName;
            }
            vm.gridOptions.data = results[0];
            vm.taxRateDriver = results[1].data.taxRateDriver;
            vm.newTaxRateDriver = vm.taxRateDriver;
            if(results[1].data.availableTaxRateDriver)
            {
                vm.availableDriver = Object.keys(results[1].data.availableTaxRateDriver).map(function(key) {
                    return {
                        id: Number(key),
                        name: results[1].data.availableTaxRateDriver[key]
                    };
                });
            }
        }).finally(function () {
            accountingSvc.isInitialized.initialized = true;
 
        });
    }

})();