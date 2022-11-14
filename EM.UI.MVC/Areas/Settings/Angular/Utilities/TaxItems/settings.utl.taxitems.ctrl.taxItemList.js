(function() {
    'use strict';

    angular.module('settings.util').controller('utilTaxItemsListController', ctrlFn);
    ctrlFn.$inject = ["utilitiesMainSvc", "taxItemsSvc", "$state", "uiAlertsService", "$confirm", "$q", "$scope"];
    function ctrlFn(utilitiesMainSvc, taxItemsSvc, $state, uiAlertsService, $confirm, $q, $scope) {
        var vm = this;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.datasourcepromise = taxItemsSvc.getTaxItems();
        uiAlertsService.clearAlerts();
        vm.selectedTaxItems = [];
        vm.pageName = "Tax Items";

        vm.spinner = {
            active: true
        };
        vm.columnDefs = [
            { field: 'name', displayName: 'TAX ITEM NAME', visible: true },
            { field: 'code', displayName: 'TAX ITEM CODE', visible: true },
            { field: 'country', displayName: 'Country', visible: true },
            { field: 'stateOrProvince', displayName: 'STATE/PROVINCE', visible: true },
            { field: 'district', displayName: 'DISTRICT/REGION', visible: true },
            { field: 'city', displayName: 'CITY', visible: true },
            { field: 'applyTo', displayName: 'APPLY TO', visible: true },
            {
                field: 'taxItemEffectiveDate',
                displayName: 'EFFECTIVE DATE',
                visible: true,
                cellFilter: "date:'MM/dd/yyyy'",
                filterCellFiltered: true,
                type: 'date',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'mostRecentRateOrAmount',
                displayName: 'RATE/AMOUNT',
                visible: true,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'withholdingSalaryLimit',
                displayName: 'WITHHOLDING LIMIT',
                visible: true,
                type: 'number',
                cellClass: 'grid-align-number-right',
                cellFilter: 'customCurrency'
            }
        ];

        vm.viewDetail = function(rowEntity) {
            $state.go("TaxItems.Details", { id: rowEntity.id });
        }

        vm.utilitiesMainService.isInitialized.intialized = true;
        vm.addNew = function() {
            $state.go("TaxItems.Details");
        }

        vm.goToTransactions = function() {
            $state.go("TaxItems.Transactions");
        }

        vm.deleteSelected = function () {

            var confirmMessage = "Deleting the Tax Item cannot be reversed.\n* Deleting this tax item will delete this tax from\n   all existing taxable event transactions.\nContinue?";
            $confirm({ text: confirmMessage },
                {
                    size: 'sm', template: '<div class="modal-header"><h3 class="modal-title">{{data.title}}</h3></div>' +
                        '<div class="modal-body" style="white-space: pre-wrap;">{{data.text}}</div>' +
                        '<div class="modal-footer">' +
                        '<button class="btn btn-primary" ng-click="ok()">{{data.ok}}</button>' +
                        '<button class="btn btn-secondary" ng-click="cancel()">{{data.cancel}}</button>' +
                        '</div>'
                }).then(function () {
                uiAlertsService.clearAlerts();
                vm.spinner.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + vm.selectedTaxItems.length + ' tax item(s).'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                vm.selectedTaxItems.forEach(function (taxItem) {
                    promises.push(taxItemsSvc.deleteTaxItem(taxItem.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) {
                            successfulCount++;
                        }
                    });

                    if (successfulCount === vm.selectedTaxItems.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' tax item(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all tax items(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    vm.refreshAfterDelDirFn();

                    vm.spinner.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    vm.spinner.active = false;

                });
            });
        }

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        vm.actionList = [
                {
                    displayName: "Create New",
                    action: vm.addNew,
                    safeForReadOnly: false
                },
                {
                    displayName: "Transactions",
                    action: vm.goToTransactions
                },
                {
                    displayName: "Delete Selected",
                    action: vm.deleteSelected,
                    disabled: true,
                    safeForReadOnly: false
                }
        ];

        $scope.$watch('ctrl.selectedTaxItems', function () {
            if (vm.selectedTaxItems.length === 0) {
                vm.actionList.forEach(function (item) {
                    if (item.displayName === 'DELETE SELECTED')
                        item.disabled = true;
                });
            }
            else {
                vm.actionList.forEach(function (item) {
                    if (item.displayName === "DELETE SELECTED") {
                        item.disabled = false;
                    }
                });
            }
        });
    }

})();