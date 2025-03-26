(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctExpectedPerformanceFactorController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$uibModal", "$q", "$scope", "validationService", "deleteService", "$localStorage", "uiGridConstants"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService: uic.UiAlertsService, $uibModal, $q: ng.IQService, $scope, validationService, deleteService, $localStorage, uiGridConstants) {

        $scope.forms = {};

        const AWARDTYPE_PSSH = 'PSSH';
        const AWARDTYPE_PSUH = 'PSUH';
        const AWARDTYPE_CPSUH = 'CPSUH';
        const PERF_CYCLE_FIELDNAME = 'perfCycleName';
        const VESTING_DATE_FIELDNAME = 'vestingDate';

        var vm = this;
        vm.selectedExpectedPerformanceFactors = [];
        vm.isInitialized = false;
        vm.epf = {};
        vm.filterPopupTitle = "Participant Attributes";
        vm.accountingOptions = {};
        vm.planList = [];
        vm.perfCycles = [];
        vm.metrices = [];
        vm.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;

        accountingSvc.getPerfCycles().then(res => {
            vm.perfCycles = res.data.filter(p => p.applyToHybridModel);
        });

        vm.getPerfCyclesForEdit = (rowEntity, colDef) => (rowEntity.awardType == 'PSSH' || rowEntity.awardType == 'PSUH' || rowEntity.awardType == 'CPSUH') ? vm.perfCycles : null;
        vm.getMetricesForEdit = (rowEntity, colDef) => accountingSvc.hybridMetrices.filter(m => m.performanceScheduleId == rowEntity.perfCycle);
       

        vm.isTabReadOnly = () => {
            return accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingPerformanceSettings);
        }

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && !vm.isTabReadOnly();        

        vm.epfs = [];
        vm.PAPopData = {};

        vm.categories = [];
        vm.participantAttributes = [];
        vm.participantAttributesCopy = [];
        vm.isCreatingNew = true;
        vm.participantAttributeDetails = [];

        let categoryNamesPromise = accountingSvc.getCategoryNames();
        categoryNamesPromise.then(result => {
            this.categories = result.data;
        });

        vm.getSelectedCategoryValues = function ({ id }) {
            return accountingSvc.getSelectedCategoryValues(id);
        }
        vm.getAwardTypeOptions = function () {
            return vm.awardTypes;
        }
        vm.getPlanListOptions = function () {
            return vm.planList;
        }
        vm.getGrantPackageCodeListOptions = function () {
            return vm.accountingOptions.grantPackageCodes;
        }

        vm.awardTypes = [];

        if (vm.isPerformanceHybridEnabled) {

            vm.awardTypes.push(...[
                { id: 'PSSM', value: 'PSSM' },
                { id: 'PSSH', value: 'PSSH' },
                { id: 'PSUM', value: 'PSUM' },
                { id: 'PSUH', value: 'PSUH' },
                { id: 'CPSUM', value: 'CPSUM' },
                { id: 'CPSUH', value: 'CPSUH' }
            ]);

        } else {

            vm.awardTypes.push(...[
                { id: 'PSS', value: 'PSS' },
                { id: 'PSU', value: 'PSU' },
                { id: 'CPSU', value: 'CPSU' }
            ]);

        }

        vm.awardTypes.push({ id: 'PNQ', value: 'PNQ' });

        if (accountingSvc.showPIU) {
            vm.awardTypes.push({ id: 'PIU', value: 'PIU' });
        }

        vm.perfCycleChange = () => {

            $scope.forms.epfForm.perfCycle.$setDirty();

            vm.metrices = [];
            accountingSvc.getPerfCycleById(vm.epf.perfCycle).then(res => {
                vm.metrices = res.performanceCycleSegments.at(-1).performanceMetricSegments;
            });

        }

        vm.isHybridAwardSelected = () => {
            return vm.epf.awardType == AWARDTYPE_PSSH || vm.epf.awardType == AWARDTYPE_PSUH || vm.epf.awardType == AWARDTYPE_CPSUH;
        }

        vm.dirFunctionExporter = {};

        vm.exportSelected = function () {
            vm.dirFunctionExporter.exportSelected();
        }

        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'awardType', displayName: 'Award Type', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getAwardTypeOptions, filter: { type: 'select' }, width: 120
                },
                {
                    field: 'grantDate', displayName: 'Grant Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"grantDate\" input-name=\"grantDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'asOfDate', displayName: 'As Of Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly },
                { field: 'performanceFactor', displayName: 'EPS Performance Factor', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly },
                {
                    field: 'planName', displayName: 'Plan', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.plan\" ng-change=\"MODEL_COL_FIELD=row.entity.plan\"" +
                        "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getPlanListOptions, filter: { type: 'select' }
                },
                {
                    field: 'grantPackageCode', displayName: 'Grant Package Code', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.grantPackageCodeId\" ng-change=\"MODEL_COL_FIELD=row.entity.grantPackageCodeId\" " +
                        "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getGrantPackageCodeListOptions, filter: { type: 'select' }
                }
            ]
        };

        if (vm.isPerformanceHybridEnabled) {
            vm.gridOptions.columnDefs.push(
                {
                    field: 'vestingDate', displayName: 'Vesting Date', filterCellFiltered: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        '<div>' +
                        '<form name="inputForm">' +
                        '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="vestingDate" input-name="vestingDate" no-button="true">' +
                        '</date-picker-inline-edit>' +
                        '</form>' +
                        '</div>'
                },
                {
                    field: 'perfCycleName', displayName: 'Performance Cycle', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, type: 'text',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.perfCycle\" ng-change=\"MODEL_COL_FIELD = row.entity.perfCycle\" " +
                        "ng-options=\"field.id as field.cycleScheduleName CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "<option value=\"\"></option>" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getPerfCyclesForEdit
                },
                {
                    field: 'metricName', displayName: 'Metric Name', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, type: 'text',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.metricId\" ng-change=\"MODEL_COL_FIELD = row.entity.metricId\" " +
                        "ng-options=\"field.id as field.metricNumber+' - '+field.metricName CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "<option value=\"\"></option>" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getMetricesForEdit
                }
            );
        }

        //vm.gridOptions.columnDefs.push(
        //    {
        //        field: 'participantAttribute', displayName: 'Participant Attribute', enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-center', width: 160,
        //        cellTemplate: vm.safeForReadOnly ?
        //            `<button type="button" class="btn btn-primary btn-sm" ng-click="grid.appScope.vm.rowActionFn(row.entity.id, true)">
        //                 <span class="glyphicon glyphicon-pencil" aria-hidden="true"></span>
        //            </button>
        //            <button type="button" class="btn btn-secondary btn-sm" ng-click="grid.appScope.vm.rowActionFn(row.entity.id, false)">
        //                 <span class="glyphicon glyphicon-eye-open" aria-hidden="true"></span>
        //            </button>` :
        //            `<button type="button" class="btn btn-secondary btn-sm" ng-click="grid.appScope.vm.rowActionFn(row.entity.id, false)">
        //                 <span class="glyphicon glyphicon-eye-open" aria-hidden="true"></span>
        //            </button>`,
        //        enableFiltering: false,
        //        visible: false
        //    }
        //);

        vm.openPAEditModal = function (id, canEdit) {
            var record = vm.epfs.find(record => record.id === id);
            let pa = [];
            let paCopy = [];
            let paCategories = [];
            vm.isInitialized = false;
            let promises = [];
            let attributes = record.participantAttributes;

            let paCategoryNamesPromise = accountingSvc.getCategoryNames();

            paCategoryNamesPromise.then(result => {
                paCategories = result.data;
                let apiresponse = 0;
                attributes?.forEach((each) => {
                    each.categoryDetails = paCategories?.filter(r =>
                        !attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                    );
                    if (!each.isInitialized) {
                        let paDropdownValues = accountingSvc.getSelectedCategoryValues(each.participantAttributeId);
                        promises.push(
                            paDropdownValues.then(result1 => {
                                apiresponse++;
                                let allDropdownValuesFromAPI = [];
                                let unavailableSelectedValues = [];
                                let selectedValuesfromAPI = [];
                                result1.forEach(eachVal => {
                                    allDropdownValuesFromAPI.push({
                                        equityHolderAttributeValue: eachVal.equityHolderAttributeValue,
                                        disabled: false
                                    })
                                });
                                let unavailableValues = each.participantAttributeValues.filter(selectedValue =>
                                    !allDropdownValuesFromAPI.some(val =>
                                        val.equityHolderAttributeValue === selectedValue));
                                unavailableValues.forEach(eachDelVal => {
                                    unavailableSelectedValues.push({
                                        equityHolderAttributeValue: eachDelVal,
                                        disabled: true
                                    })
                                });
                                each.participantAttributeDropdownValues = [...allDropdownValuesFromAPI, ...unavailableSelectedValues];

                                each.participantAttributeValues.filter(selectedValue => {
                                    let valueAvailable = allDropdownValuesFromAPI.find(val => val.equityHolderAttributeValue === selectedValue);
                                    if (valueAvailable) {
                                        selectedValuesfromAPI.push({
                                            equityHolderAttributeValue: valueAvailable.equityHolderAttributeValue,
                                            disabled: false
                                        });
                                    } else {
                                        selectedValuesfromAPI.push({
                                            equityHolderAttributeValue: selectedValue,
                                            disabled: true
                                        });
                                    }
                                });
                                each.participantAttributeValues = selectedValuesfromAPI;
                                each.isInitialized = true;
                            }).catch((err) => {
                                apiresponse++;
                            })
                        );
                    }
                });

                Promise.all(promises).then(() => {
                    pa = attributes;
                    paCopy = JSON.parse(JSON.stringify(attributes));
                    vm.isInitialized = true;

                    const modalInstance = $uibModal.open({
                        controller: "settingsUtilParticpantAttributeControllerDir",
                        controllerAs: "ctrl",
                        resolve: {
                            attributeslist: () => pa,
                            participantAttrPopUpEditMode: () => canEdit,
                            categories: () => paCategories,
                            isCreatingNew: () => false,
                            participantAttributesCopy: () => paCopy,
                            getselectedcategoryvalues: () => vm.getSelectedCategoryValues,
                            filterPopupTitle: () =>  vm.filterPopupTitle
                        },
                        scope: $scope,
                        size: "lg",
                        templateUrl: "/em/Scripts/Angular/modules/uicomponents/participantAttributePopUp.html"
                    });

                    modalInstance.result.then((result) => {
                        record.participantAttributes = result.participantAttributeDetails;
                        vm.saveChangesFn(record, _, _);
                    });
                });
            }).catch((err) => {
                vm.isInitialized = true;
            });
        }

        vm.getData = function () {
            vm.isInitialized = false;
            var promises = [];
            var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
            promises.push(accountingOptionsPromise);

            var planListPromise = accountingGatewaySvc.getPlanListPromise();
            promises.push(planListPromise);

            var dataPromise = accountingSvc.getExpectedPerformanceFactorsPromise();
            promises.push(dataPromise);
            $q.all(promises).then(function (results) {
                // accountig options dropdown list
                vm.accountingOptions = accountingSvc.massageOptionsData(results[0]);

                // plans dropdown list
                var planOptionsList = [];
                results[1].forEach(function (plan) {
                    planOptionsList.push({
                        id: plan.id,
                        value: plan.planName
                    });
                });
                vm.planList = planOptionsList;

                // grid data
                results[2].forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    item.grantDate = new Date(item.grantDate);
                    item.vestingDate = item.vestingDate ? new Date(item.vestingDate) : "";
                });
                vm.gridOptions.data = results[2];
                vm.epfs = results[2];
                vm.isInitialized = true;
            });
        }();

        // create a new expected performance factor
        vm.createExpectedPerformanceFactor = function () {

            vm.isInitialized = false;
            var activeForm = $scope.forms.epfForm;

            if (!vm.isHybridAwardSelected()) {
                vm.epf.perfCycle = null;
                vm.epf.metricId = null;
            }

            // validation
            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {
                vm.epf.participantAttributes = vm.participantAttributeDetails;
                var createPromise = accountingSvc.createExpectedPerformanceFactorPromise(vm.epf);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.reloadData();
                    }
                });
                createPromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                createPromise.finally(function () {
                    activeForm.$setPristine();
                    vm.isInitialized = true;
                });
            }
        }

        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.isInitialized = false;

            if (rowEntity.awardType != AWARDTYPE_PSSH && rowEntity.awardType != AWARDTYPE_PSUH && rowEntity.awardType != AWARDTYPE_CPSUH) {
                rowEntity.perfCycle = null;
                rowEntity.metricId = null;
            }

            if (colDef.field == PERF_CYCLE_FIELDNAME) {
                rowEntity.metricId = null;
            }

            if (colDef.field == VESTING_DATE_FIELDNAME && rowEntity.perfCycle && !rowEntity.vestingDate) {
                uiAlertsService.clearAlerts();
                rowEntity.vestingDate = oldValue;
                uiAlertsService.createErrorAlert("Vesting Date is required, if Performance Cycle is selected");
                vm.isInitialized = true;
                return;
            }

            var savePromise = accountingSvc.updateExpectedPerformanceFactorPromise(rowEntity);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function() {
                vm.reloadData();
            });
        }

        vm.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                    'Deleting the selected expected performance factors cannot be reversed. Continue?',
                    'sm',
                    vm.selectedExpectedPerformanceFactors,
                    'expected performance factors',
                    vm,
                    vm.isInitialized,
                    uiAlertsService,
                    accountingSvc.deleteExpectedPerformanceFactorPromise,
                    null,
                    function(res) {
                        vm.selectedExpectedPerformanceFactors = [];
                    }
                );
        }

        vm.reloadData = function () {
            var dataPromise = accountingSvc.getExpectedPerformanceFactorsPromise();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.asOfDate = item.asOfDate ? new Date(item.asOfDate) : "";
                    item.grantDate = item.grantDate ? new Date(item.grantDate) : "";
                    item.vestingDate = item.vestingDate ? new Date(item.vestingDate) : "";
                });
                vm.gridOptions.data = data;
                vm.epfs = data;
                vm.isInitialized = true;
            });
        }

        vm.validatMetricKeyPress = function (event) {
            // Allow backspace (8), null (0), and enter (13) characters
            if (event.charCode === 8 || event.charCode === 0 || event.charCode === 13) {
                return true;
            }
            // Allow numeric characters (0-9)
            if (event.charCode >= 48 && event.charCode <= 57) {
                return true;
            }
            // Prevent any other keypress
            event.preventDefault();
        }

        vm.setDirtyByPlan = function () {

            $scope.forms.epfForm.grantDate.$setDirty();
            $scope.forms.epfForm.awardType.$setDirty();
        }
    }

})();