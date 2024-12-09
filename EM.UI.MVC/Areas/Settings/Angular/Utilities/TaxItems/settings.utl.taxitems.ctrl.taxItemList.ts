(function () {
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
            { field: 'name', displayName: 'Tax Item Name', visible: true },
            { field: 'code', displayName: 'Tax Item Code', visible: true },
            { field: 'country', displayName: 'Country', visible: true },
            { field: 'stateOrProvince', displayName: 'State/Province', visible: true },
            { field: 'district', displayName: 'District/Region', visible: true },
            { field: 'city', displayName: 'City', visible: true },
            { field: 'applyTo', displayName: 'Apply To', visible: true },
            {
                field: 'taxItemEffectiveDate',
                displayName: 'Effective Date',
                visible: true,
                cellFilter: "companyDate",
                filterCellFiltered: true,
                type: 'date',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'mostRecentRateOrAmount',
                displayName: 'Rate/Amount',
                visible: true,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'withholdingSalaryLimit',
                displayName: 'Withholding Limit',
                visible: true,
                type: 'number',
                cellClass: 'grid-align-number-right',
                cellFilter: 'customCurrency'
            },
            {
                field: 'taxGroups',
                displayName: 'Tax Groups',
                visible: false,
                cellFilter: "join:', ':'value'",
                cellTooltip: true,
                filterCellFiltered: true,
            }
        ] as uiGrid.IColumnDef[];

        vm.viewDetail = function (rowEntity) {
            $state.go("TaxItems.Details", { id: rowEntity.id });
        }

        vm.utilitiesMainService.isInitialized.intialized = true;
        vm.addNew = function () {
            $state.go("TaxItems.Details");
        }

        vm.goToTransactions = function () {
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
                safeForReadOnly: false,
            },
            {
                displayName: "Transactions",
                action: vm.goToTransactions,
            },
            {
                displayName: "Delete Selected",
                action: vm.deleteSelected,
                disabled: () => !vm.selectedTaxItems?.length,
                safeForReadOnly: false,
            }
        ] as uic.types.ICallbackAction[];
    }

})();