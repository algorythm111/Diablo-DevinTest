(function() {
    angular.module("settings.accounting").controller("taxEntityRatesController", ctrlFn);

    ctrlFn.$inject = ["accountingSvc", "uiAlertsService", "TaxEntityId", "$q", "$uibModalInstance", "$scope", "validationService", "uiGridConstants", "$localStorage"];

    function ctrlFn(accountingSvc, uiAlertsService, TaxEntityId, $q, $uibModalInstance, $scope, validationService, uiGridConstants, $localStorage) {
        var vm = this;
        vm.initialized = false;
        vm.selected = [];
        vm.taxEntityRate = {};
        vm.taxEntityRate.TaxEntityId = TaxEntityId;
        vm.gridOptions = {};
        vm.alerts = [];
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.gridOptions.columnDefs = [
            {
                field: 'asOfDate', name: 'asOfDate', displayName: 'As Of Date', enableColumnMenu: false, enableCellEdit: true, type: 'date', filterCellFiltered: true, cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                editableCellTemplate:
                    "<div><form name=\"inputForm\">" +
                    "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                    "</form></div>"
            },
            { field: 'statutoryTaxRate', name: 'statutoryTaxRate', displayName: 'StatutoryTaxRate', enableColumnMenu: false, enableCellEdit: true, type: 'number', validators: { required: true }, cellTemplate: 'ui-grid/cellTitleValidator' },
            {
                field: 'taxDeductionAllowed', name: 'taxDeductionAllowed', displayName: 'Tax Deduction Allowed', enableColumnMenu: false, enableCellEdit: true,
                cellClass: 'grid-align-center',
                cellTemplate: '<div class="checkbox">' +
                                 '<input disabled type="checkbox" ng-model="row.entity.taxDeductionAllowed" ng-checked="{{COL_FIELD}}"/>' +
                                 '<label></label>' +
                              '</div>',
                editableCellTemplate:
            "<div style=\"padding: 0;\"><form name=\"inputForm\">" +
                "<div class=\"checkbox\" style=\"padding: 0; top: -10px; left: 5px;\">" +
                "<input type=\"checkbox\" style=\"top: -15px;-ms-transform: scale(2);-moz-transform: scale(2);-webkit-transform: scale(2);\" ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown " +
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
            },
            {
                field: 'nolPosition', name: 'nolPosition', displayName: 'NOL Position', enableColumnMenu: false, enableCellEdit: true,
                cellClass: 'grid-align-center',
                editableCellTemplate:
                            "<div style=\"padding: 0;\"><form name=\"inputForm\">" +
                                "<div class=\"checkbox\" style=\"padding: 0; top: -10px; left: 5px;\">" +
                                "<input type=\"checkbox\" style=\"top: -15px;-ms-transform: scale(2);-moz-transform: scale(2);-webkit-transform: scale(2);\" ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown " +
                                "ng-model=\"MODEL_COL_FIELD\">" +
                                "<label></label>" +
                                "</form>" +
                                "</div>" +
                            "</div>"
,
                cellTemplate: '<div class="checkbox">' +
                                    '<input disabled type="checkbox" ng-model="row.entity.nolPosition" ng-checked="{{COL_FIELD}}"/>' +
                                    '<label></label>' +
                                  '</div>',
                cellFilter: 'friendlyBoolFilter',
                filter: {
                    term: '1',
                    type: uiGridConstants.filter.SELECT,
                    selectOptions: [{ value: 'Yes', label: 'Yes' }, { value: 'No', label: 'No' }]
                },
                filterCellFiltered: true
            }
        ];

        vm.updateTaxEntityRate = function (rowEntity, oldValue, colDef) {

            vm.alerts = [];

            var alert = {
                type: "info",
                message: "Saving changes..."
            }
            vm.alerts.push(alert);
            var taxEntityRate = {
                taxEntityId: TaxEntityId,
                asOfDate: rowEntity.asOfDate,
                statutoryTaxRate: rowEntity.statutoryTaxRate,
                taxDeductionAllowed: rowEntity.taxDeductionAllowed === "Y" || rowEntity.taxDeductionAllowed,  // if we're not changing this column we'll get the bool value rather than Y or N
                nolPosition: rowEntity.nolPosition === "Y" || rowEntity.nolPosition // if we're not changing this column we'll get the bool value rather than Y or N
            }
            if (colDef.name === "asOfDate" && rowEntity.asOfDate) {
                var deletePromise = accountingSvc.deleteTaxEntityRate(rowEntity.taxEntityId, oldValue);
                deletePromise.then(function(result) {
                    if (result.successful) {
                        var createPromise = accountingSvc.createTaxEntityRate(taxEntityRate, TaxEntityId);
                        createPromise.then(function(result) {
                            vm.intialized = true;
                            vm.alerts = [];
                            var alert;
                            if (result.successful) {
                                alert = {
                                    type: "success",
                                    message: "Saved"
                                };
                                vm.alerts.push(alert);
                            } else {
                                alert = {
                                    type: 'danger',
                                    message: result.errors.join().replace(',', ' ')
                                };
                                vm.alerts.push(alert);
                            }
                        });
                        createPromise.catch(function (err) {
                            vm.alerts = [];
                            vm.createErrorAlert(err);
                        });
                    } else {
                        var alert = {
                            type: 'danger',
                            message: 'Error saving changes'
                        }
                        vm.alerts = [];
                        vm.alerts.push(alert);
                    }
                });
            } else {
                var savePromise = accountingSvc.updateTaxEntityRate(taxEntityRate, TaxEntityId);
                savePromise.then(function (result) {
                    var alert;
                    if (result.successful) {
                        vm.alerts = [];
                        alert = {
                            type: "success",
                            message: "Saved"
                        };
                        vm.alerts.push(alert);
                        vm.taxEntityRate = {};
                    } else {
                        alert = {
                            type: 'error',
                            message: result.errors.join().replate(',', '')
                        };
                        vm.alerts.push(alert);
                    }
                    vm.taxEntityRate = {};
                });
                savePromise.catch(function (err) {
                    vm.alerts = [];
                    vm.createErrorAlert(err);
                });
            }
        }

        // Create Tax Rate
        vm.createTaxEntityRate = function () {
            vm.alerts = [];
            var alert = {};
            var activeForm = $scope.taxEntityRatesForm;
            if (activeForm.$invalid) {

                alert = {
                    type: "danger",
                    message:  "There are fields missing required for save. See the field(s) indicated below."
                };
                validationService.setFormDirty(activeForm);
                vm.alerts.push(alert);
            }
            else {
                vm.intialized = false;
                alert = {
                    type: "info",
                    message: "Saving changes..."
                }
                vm.alerts.push(alert);
                vm.taxEntityRate.taxEntityId = TaxEntityId;
                vm.taxEntityRate.nolPosition = vm.taxEntityRate.nolPosition == "Y";
                vm.taxEntityRate.taxDeductionAllowed = vm.taxEntityRate.taxDeductionAllowed == "Y";
                var createPromise = accountingSvc.createTaxEntityRate(vm.taxEntityRate, TaxEntityId);
                createPromise.then(function (result) {
                    vm.intialized = true;
                    vm.alerts = [];
                    var alert;
                    if (result.successful) {
                        alert = {
                            type: "success",
                            message: "Saved"
                        };
                        vm.alerts.push(alert);
                        vm.gridOptions.data.push(vm.taxEntityRate);
                    } else {
                        alert = {
                            type: 'danger',
                            message: result.errors.join().replace(',', ' ')
                        };
                        vm.alerts.push(alert);
                    }
                });
                createPromise.catch(function (err) {
                    vm.alerts = [];
                    vm.createErrorAlert(err);
                });

                createPromise.finally(function () {
                    activeForm.$setPristine();
                    vm.intialized = true;
                    vm.reloadData();
                    vm.taxEntityRate = {};
                });
            }
        }

        vm.deleteSelected = function () {
            vm.initialized = false;
            var alert = {
                type: "info",
                message: "Deleting " + vm.selected.length + "Tax Entity Rate(s)."
            }
            vm.alerts.push(alert);
            var deletePromises = [];
            vm.selected.forEach(function (row) {
                row.taxEntityId = TaxEntityId;
                var deletePromise = accountingSvc.deleteTaxEntityRate(row.taxEntityId, row.asOfDate);
                deletePromises.push(deletePromise);
            });

            $q.all(deletePromises)
                .then(function (results) {
                    vm.alerts = [];
                    var deletedCount = 0;
                    results.forEach(function (result) {
                        if (result.successful) {
                            deletedCount += 1;
                        }
                    });
                    var alert;
                    if (deletedCount == results.length) {
                        alert = {
                            type: "success",
                            message: "Deleted selected tax entity rates"
                        }
                    } else {
                        alert = {
                            type: "warning",
                            message: "Unable to delete all Tax entity rates."
                        }
                    }
                    vm.alerts.push(alert);
                    vm.reloadData();
                    vm.selected = [];
                }, function (err) {
                    vm.clearAlerts();
                    vm.createErrorAlert(err);
                    vm.selected = [];
                });
        }

        vm.close = function() {
            $uibModalInstance.dismiss('cancel');
        }

        vm.createErrorAlert = function (response) {
            if (response.status === 500) {
                var alert = {};
                alert.type = "danger";
                alert.message = "Error while saving.";
                vm.alerts.push(alert);
            } else {
                if (angular.isDefined(response.data)) {
                    response.data.errors.forEach(function (item) {
                        var alert = {};
                        alert.type = "danger";
                        alert.message = item;
                        vm.alerts.push(alert);
                    });
                } else {
                    var singlealert = {};
                    singlealert.type = "danger";
                    singlealert.message = response;
                    vm.alerts.push(singlealert);
                }

            }
        }
        vm.reloadData = function()
        {
            var dataPromise = accountingSvc.getTaxEntityRates(TaxEntityId);
            dataPromise.then(function (data) {
                vm.intialized = true;
                data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                });
                vm.gridOptions.data = data;
            });
        }

        var dataPromise = accountingSvc.getTaxEntityRates(TaxEntityId);
        dataPromise.then(function (data) {
            vm.intialized = true;
            data.forEach(function (item) {
                item.asOfDate = new Date(item.asOfDate);
            });
            vm.gridOptions.data = data;
            console.log(data);
        });
    }
})();