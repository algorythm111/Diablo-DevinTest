(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctExpectedVestFactorController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$uibModal", "$q", "$scope", "validationService", "deleteService", "$localStorage", "uiGridEditConstants", "uiGridConstants", "$timeout", "$confirm"];

    function controllerFn(
        accountingSvc,
        accountingGatewaySvc,
        uiAlertsService: uic.UiAlertsService,
        $uibModal,
        $q: ng.IQService,
        $scope,
        validationService,
        deleteService,
        $localStorage,
        uiGridEditConstants: any,
        uiGridConstants,
        $timeout: ng.ITimeoutService,
        $confirm: IConfirmFactory,
    ) {
        $scope.forms = {};

        const AWARDTYPE_PSSH = 'PSSH';
        const AWARDTYPE_PSUH = 'PSUH';
        const AWARDTYPE_CPSUH = 'CPSUH';
        const PERF_CYCLE_FIELDNAME = 'perfCycleName';
        const VESTING_DATE_FIELDNAME = 'vestingDate';
        const METRIC_FIELDNAME = 'metricName';

        var vm = this;
        vm.selectedExpectedVestFactors = [];
        vm.isInitialized = false;
        vm.evf = {};
        vm.accountingOptions = {};
        vm.planList = [];
        vm.evfs = [];
        vm.PAPopData = {};
        vm.filterPopupTitle = "Participant Attributes";
        vm.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;
        vm.perfCycles = [];
        vm.metrices = [];

        vm.categories = [];
        vm.participantAttributes = [];
        vm.participantAttributesCopy = [];
        vm.isCreatingNew = true;
        vm.participantAttributeDetails = [];

        vm.evfGridApis = {};
        vm.canWrite = false;
        vm.canDelete = false;
        vm.canExport = false;
        vm.errorMessage = [];

        vm.nextPage = 1;
        vm.pageSize = 50;
        vm.pagesLoaded;
        vm.totalResults;
        vm.filters = {};
        vm.sort ={};
        vm.results = {};
        vm.grantPackageCodeFilterOptions = [];
        vm.perfCycleFilterOptions = [];
        vm.metricesFilterOptions = [];
        vm.isDropdownDataReady = false;

        let categoryNamesPromise = accountingSvc.getCategoryNames();
        categoryNamesPromise.then(result => {
            this.categories = result.data;
        });

        vm.perfCyclePromise = accountingSvc.getPerfCycles();
        vm.perfCyclePromise.then(res => {
            vm.perfCycles = res.data.filter(p => p.applyToHybridModel);
        });

        vm.perfCycleChange = () => {

            $scope.forms.evfForm.perfCycle.$setDirty();

            vm.metrices = [];
            accountingSvc.getPerfCycleById(vm.evf.perfCycle).then(res => {
                vm.metrices = res.performanceCycleSegments.at(-1).performanceMetricSegments;
            });

        }

        vm.assignPerformanceFactor = () => {
            const selectedMetric = vm.metrices.find(metric => metric.metricNumber === vm.evf.metricId);
            if (selectedMetric) {
                vm.evf.minimumPerformanceFactor = selectedMetric.minimumPerformanceFactor;
                vm.evf.maximumPerformanceFactor = selectedMetric.maximumPerformanceFactor;
            } else {
                vm.evf.minimumPerformanceFactor = null;
                vm.evf.maximumPerformanceFactor = null;
            }
        }

        vm.getPerfCyclesForEdit = (rowEntity, colDef) => (rowEntity.awardType == 'PSSH' || rowEntity.awardType == 'PSUH' || rowEntity.awardType == 'CPSUH') ? vm.perfCycles : null;
        vm.getMetricesForEdit = (rowEntity, colDef) => accountingSvc.hybridMetrices.filter(m => m.performanceScheduleId == rowEntity.perfCycle);

        vm.getSelectedCategoryValues = function ({ id }) {
            return accountingSvc.getSelectedCategoryValues(id);
        }
        vm.getAwardTypeOptions = function() {
            return vm.awardTypes;
        }
        vm.getPlanListOptions = function() {
            return vm.planList;
        }
        vm.getGrantPackageCodeListOptions = function() {
            return vm.accountingOptions.grantPackageCodes;
        }

        vm.isTabReadOnly = () => {
            return accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingPerformanceSettings);
        }

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && !vm.isTabReadOnly();
        vm.canWrite = vm.safeForReadOnly;

        vm.awardTypes = [];

        if (vm.isPerformanceHybridEnabled) {

            vm.awardTypes.push(...[
                { id: 'PSSM', value: 'PSSM', label: 'PSSM' },
                { id: 'PSSH', value: 'PSSH', label: 'PSSH' },
                { id: 'PSUM', value: 'PSUM', label: 'PSUM' },
                { id: 'PSUH', value: 'PSUH', label: 'PSUH' },
                { id: 'CPSUM', value: 'CPSUM', label: 'CPSUM' },
                { id: 'CPSUH', value: 'CPSUH', label: 'CPSUH' }
            ]);

        } else {

            vm.awardTypes.push(...[
                { id: 'PSS', value: 'PSS', label: 'PSS' },
                { id: 'PSU', value: 'PSU', label: 'PSU' },
                { id: 'CPSU', value: 'CPSU', label: 'CPSU' }
            ]);

        }

        vm.awardTypes.push({ id: 'PNQ', value: 'PNQ', label: 'PNQ' });

        if (accountingSvc.showPIU) {
            vm.awardTypes.push({ id: 'PIU', value: 'PIU', label: 'PIU' });
        }

        vm.isHybridAwardSelected = () => {
            return vm.evf.awardType == AWARDTYPE_PSSH || vm.evf.awardType == AWARDTYPE_PSUH || vm.evf.awardType == AWARDTYPE_CPSUH; 
        }

        vm.checkStart = function (term, value, row, column) {
            term = term.replace(/\\/g, "");
            let now = moment(value);
            if (!value) {
                return false;
            }
            if (term) {
                if (moment(term).isAfter(now, "day")) return false;
            }
            return true;
        }

        vm.checkEnd = function (term, value, row, column) {
            term = term.replace(/\\/g, "");
            let now = moment(value);
            if (!value) {
                return false;
            }
            if (term) {
                if (moment(term).isBefore(now, "day")) return false;
            }
            return true;
        }

        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'awardType', displayName: 'Award Type', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getAwardTypeOptions, filter: { type: 'select', selectOptions: vm.awardTypes }, width: 120
                },
                {
                    field: 'grantDate', displayName: 'Grant Date', filterCellFiltered: true, enableColumnMenu: false, cellFilter: "companyDate", type: 'date',
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input placeholder="From" class="ui-grid-filter-input ui-grid-input-45" type="text" ng-model="col.filters[0].term"/> <input placeholder="To" class="ui-grid-filter-input ui-grid-input-50"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: vm.checkStart }, { condition: vm.checkEnd }],
                    enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        '<div>' + 
                        '<form name="inputForm">' +
                        '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="grantDate" input-name="grantDate" no-button="true">' +
                        '</date-picker-inline-edit>' +
                        '</form>' +
                        '</div>'
                },
                {
                    field: 'asOfDate', displayName: 'As Of Date', filterCellFiltered: true, enableColumnMenu: false, cellFilter: "companyDate", type: 'date',
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input placeholder="From" class="ui-grid-filter-input ui-grid-input-45" type="text" ng-model="col.filters[0].term"/> <input placeholder="To" class="ui-grid-filter-input ui-grid-input-50"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: vm.checkStart }, { condition: vm.checkEnd }],
                    enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        '<div>'+
                        '<form name="inputForm">' +
                        '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="asOfDate" input-name="asOfDate" no-button="true">'+
                        '</date-picker-inline-edit>' +
                        '</form>'+
                        '</div>'
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly },
                { field: 'minimumPerformanceFactor', displayName: 'Minimum Performance Factor', visible: false, removeFromAvailable: true },
                { field: 'maximumPerformanceFactor', displayName: 'Maximum Performance Factor', visible: false, removeFromAvailable: true },
                { field: 'expectedVestFactor', displayName: 'Expense Performance Factor', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, type: 'number' },
                {
                    field: 'planName', displayName: 'Plan', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                            "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.plan\" ng-change=\"MODEL_COL_FIELD=row.entity.plan\"" +
                                "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                                "for field in editDropdownOptionsArray\">" +
                            "</select>" +
                        "</form>" +
                    "</div>",
                    editDropdownOptionsFunction: vm.getPlanListOptions, filter: { type: 'select', selectOptions: vm.planList }
                },
                {
                    field: 'grantPackageCode', displayName: 'Grant Package Code', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.grantPackageCodeId\" ng-change=\"MODEL_COL_FIELD = row.entity.grantPackageCodeId\" " +
                            "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                            "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                    "</form>" +
                "</div>",
                    editDropdownOptionsFunction: vm.getGrantPackageCodeListOptions, filter: { type: 'select', selectOptions: vm.grantPackageCodeFilterOptions }
                }
            ],
            enableFiltering: true,
            selectionRowHeaderWidth: 80,
            rowHeight: 40,
            enableRowHeaderSelection: true,
            exporterCsvFilename: 'EVF.csv',
            infiniteScrollRowsFromEnd: 50,
            infiniteScrollDown: true,
            infiniteScrollUp: false,
            onRegisterApi: (gridApi) => {
                vm.evfGridApis = gridApi;
                vm.GridEvent(gridApi);
            }
        };

        if (vm.isPerformanceHybridEnabled) {
            vm.gridOptions.columnDefs.push(
                {
                    field: 'vestingDate', displayName: 'Vesting Date', filterCellFiltered: true, enableColumnMenu: false, cellFilter: "companyDate", type: 'date',
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input placeholder="From" class="ui-grid-filter-input ui-grid-input-45" type="text" ng-model="col.filters[0].term"/> <input placeholder="To" class="ui-grid-filter-input ui-grid-input-50"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: vm.checkStart }, { condition: vm.checkEnd }],
                    enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        '<div>' +
                        '<form name="inputForm">' +
                        '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="vestingDate" input-name="vestingDate" no-button="true">' +
                        '</date-picker-inline-edit>' +
                        '</form>' +
                        '</div>'
                },
                {
                    field: 'perfCycleName', displayName: 'Performance Cycle', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.perfCycle\" ng-change=\"MODEL_COL_FIELD = row.entity.perfCycle\" " +
                        "ng-options=\"field.id as field.cycleScheduleName CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "<option value=\"\"></option>" +
                        "</select>" +
                        "</form>" +
                        "</div>", 
                    editDropdownOptionsFunction: vm.getPerfCyclesForEdit, filter: { type: 'select', selectOptions: vm.perfCycleFilterOptions },
                    cellTooltip: function (row, col) {
                        return row.entity.perfCycleName || '';
                    }
                },
                {
                    field: 'metricName', displayName: 'Metric Name', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.metricId\" ng-change=\"MODEL_COL_FIELD = row.entity.metricId\" " +
                        "ng-options=\"field.id as field.metricNumber+' - '+field.metricName CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "<option value=\"\"></option>"+
                        "</select>" +
                        "</form>" +
                        "</div>", 
                    editDropdownOptionsFunction: vm.getMetricesForEdit, filter: { type: 'select', selectOptions: vm.metricesFilterOptions },
                    cellTooltip: function (row, col) {
                        return row.entity.metricName || '';
                    }
                }
            );
        }

        vm.openPAEditModal = function (id, canEdit) {
            var record = vm.evfs.data.find(record => record.id === id);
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
                            filterPopupTitle: () => vm.filterPopupTitle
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

            var dataPromise = accountingSvc.getExpectedVestFactorsPromise(vm.pageSize, vm.nextPage, JSON.stringify(vm.filters), JSON.stringify(vm.sort));
            promises.push(dataPromise);
            promises.push(vm.perfCyclePromise);
            promises.push(accountingSvc.metricsPromise);
            $q.all(promises).then(function (results) {
                // accountig options dropdown list
                vm.accountingOptions = accountingSvc.massageOptionsData(results[0]);

                vm.grantPackageCodeFilterOptions = vm.accountingOptions.grantPackageCodes.map(item => {
                    return {
                        id: item.id,
                        value: item.value,
                        label: item.value
                    };
                });
                vm.gridOptions.columnDefs.find(c => c.field === 'grantPackageCode').filter = {
                    type: 'select',
                    selectOptions: vm.grantPackageCodeFilterOptions
                };

                // plans dropdown list
                var planOptionsList = [];
                results[1].forEach(function (plan) {
                    planOptionsList.push({
                        id: plan.id,
                        value: plan.planName,
                        label: plan.planName
                    });
                });
                vm.planList = planOptionsList;

                vm.gridOptions.columnDefs.find(c => c.field === 'planName').filter = {
                    type: 'select',
                    selectOptions: vm.planList
                };

                // grid data
                results[2].data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    item.grantDate = new Date(item.grantDate);
                    item.vestingDate = item.vestingDate ? new Date(item.vestingDate) : "";
                });
                vm.results = results;
                vm.gridOptions.data = results[2].data;
                vm.evfs = results[2];

                results[3].data.forEach(function (item) {
                    vm.perfCycleFilterOptions.push({
                        id: item.id,
                        value: item.cycleScheduleName,
                        label: item.cycleScheduleName
                    })
                });

                let seenLabels = new Set();
                results[4].data.forEach(function (item) {
                    let label = item.metricNumber + '-' + item.metricName;

                    if (!seenLabels.has(label)) {
                        seenLabels.add(label);
                        vm.metricesFilterOptions.push({
                            id: item.id,
                            value: label,
                            label: label
                        });
                    }
                });

                vm.isDropdownDataReady = true;
                vm.isInitialized = true;
                vm.loadGridData();
            });
        }();

        // create 
        vm.createExpectedVestFactor = function () {
            vm.isInitialized = false;

            var activeForm = $scope.forms.evfForm;

            if (!vm.isHybridAwardSelected()) {
                vm.evf.perfCycle = null;
                vm.evf.metricId = null;
                vm.evf.minimumPerformanceFactor = null;
                vm.evf.maximumPerformanceFactor = null;
            }

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {
                vm.evf.participantAttributes = vm.participantAttributeDetails;
                var createPromise = accountingSvc.createExpectedVestFactorPromise(vm.evf);

                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.evf = {};
                        activeForm.$setPristine();
                        activeForm.$setUntouched();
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
                rowEntity.minimumPerformanceFactor = null;
                rowEntity.maximumPerformanceFactor = null;
            }

            if (rowEntity.perfCycle == null || rowEntity.metricId == null) {
                rowEntity.minimumPerformanceFactor = null;
                rowEntity.maximumPerformanceFactor = null;
            }

            if (colDef.field == PERF_CYCLE_FIELDNAME) {
                rowEntity.metricId = null;
            }
            if (colDef.field == METRIC_FIELDNAME && rowEntity.perfCycle && !rowEntity.metricId) {
                uiAlertsService.clearAlerts();
                rowEntity.metricName = oldValue;
                uiAlertsService.createErrorAlert("Metric is required, if Performance Cycle is selected");
                vm.isInitialized = true;
                return;
            }

            var savePromise = accountingSvc.updateExpectedVestFactorPromise(rowEntity);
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
            savePromise.finally(function () {
                vm.reloadData();
            });
        }

        vm.deleteSelected = function() {
            var success = deleteService.confirmAndDelete(
                    'Deleting the selected expected vest factors cannot be reversed. Continue?',
                    'sm',
                    vm.selectedExpectedVestFactors,
                    'expected vest factors',
                    vm,
                    vm.isInitialized,
                    uiAlertsService,
                    accountingSvc.deleteExpectedVestFactorPromise,
                    null,
                    function(res) {
                        vm.selectedExpectedVestFactors = [];
                        vm.reloadData();
                    }
                );
        }

        vm.reloadData = function () {
            vm.pagesLoaded = 0;
            vm.nextPage = 1;
            var dataPromise = accountingSvc.getExpectedVestFactorsPromise(vm.pageSize, vm.nextPage, vm.filters, vm.sort);
            dataPromise.then(function (data) {
                data.data.forEach(function (item) {
                    item.asOfDate = item.asOfDate ? new Date(item.asOfDate) : "";
                    item.grantDate = item.grantDate ? new Date(item.grantDate) : "";
                    item.vestingDate = item.vestingDate ? new Date(item.vestingDate) : "";
                });
                vm.gridOptions.data = data.data;
                vm.evfs = data;
                vm.isInitialized = true;
            });
        }

        vm.validatMetricKeyPress = function(event) {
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
            $scope.forms.evfForm.grantDate.$setDirty();
            $scope.forms.evfForm.awardType.$setDirty();
        }

        vm.exportSelected = function() {
            vm.evfGridApis.exporter.csvExport('selected', 'visible');
            $timeout(500).then(() => {
                vm.evfGridApis.selection.clearSelectedRows();
            });
        }

        vm.GridEvent = function(gridApi) {
            gridApi.edit.on.afterCellEdit($scope, (rowEntity, colDef, newValue: number, oldValue: number) => {
                if (oldValue !== newValue) {
                    vm.saveChangesFn(rowEntity, oldValue, colDef);
                } else {
                    rowEntity[colDef.field] = oldValue;
                }
            });
            gridApi.infiniteScroll.on.needLoadMoreData($scope, () => {
                vm.isInitialized = false;
                vm.nextPage = vm.pagesLoaded + 1;
                vm.loadServerData(null, null, this.nextPage !== 1);
            });

            gridApi.selection.on.rowSelectionChanged($scope, () => {
                vm.selectedExpectedVestFactors = gridApi.selection.getSelectedRows();
                vm.validateDelete();
                vm.validateExport();
            });
            gridApi.selection.on.rowSelectionChangedBatch($scope, () => {
                vm.selectedExpectedVestFactors = gridApi.selection.getSelectedRows();
                vm.validateDelete();
                vm.validateExport();
            });

            gridApi.core.on.sortChanged($scope, (grid, sort) => {
                vm.isInitialized = false;
                vm.pagesLoaded = 0;
                vm.nextPage = 1;
                vm.loadServerData(grid.columns, sort);
            });

            let filterTimeoutPromise = null;
            gridApi.core.on.filterChanged($scope, () => {
                if (filterTimeoutPromise) {
                    $timeout.cancel(filterTimeoutPromise);
                }

                filterTimeoutPromise = $timeout(() => {
                    vm.isInitialized = false;
                    let grid = gridApi.grid;
                    let gridCols = grid.columns;
                    vm.pagesLoaded = 0;
                    vm.nextPage = 1;

                    vm.evfGridApis.selection.clearSelectedRows();
                    vm.evfGridApis.infiniteScroll.resetScroll(false, false);

                    $timeout(500).then(() => {
                        vm.loadServerData(gridCols, null);
                    });
                }, 1000);
            });
        }

        vm.loadServerData = function(gridCols, sortCols, lazyLoading: boolean = false) {
            if (gridCols) {
                vm.filters = {};
                gridCols.forEach((col) => {
                    if (col.filters[0].term) {
                        let defName = col.field;
                        let term = col.filters[0].term;
                        // asOfDate filter
                        if (col.filters.length === 2) {
                            let startDate = col.filters[0].term;
                            let endDate = col.filters[1].term;
                            vm.filters[defName] = [startDate, endDate];
                        } else {
                            vm.filters[defName] = [term];
                        }
                    }
                });
            }

            // set sorts
            if (sortCols) {
                vm.sort = {};
                sortCols.forEach((col) => {
                    vm.sort = {
                        sortColumn: col.field,
                        sortDescending: col.sort.direction !== 'asc'
                    }
                });
            }

            let promise = accountingSvc.getExpectedVestFactorsPromise(vm.pageSize, vm.nextPage, vm.filters, vm.sort);

            promise.then((result) => {
                vm.evfs = result;
                vm.loadGridData(lazyLoading);

            });
            promise.finally(() => {
                vm.isInitialized = true;
            });
        }

        vm.loadGridData = function(lazyLoading: boolean = false) {
            vm.evfs.data.forEach((item) => {
                item.asOfDate = new Date(item.asOfDate);
                item.grantDate = new Date(item.grantDate);
                item.vestingDate = item.vestingDate ? new Date(item.vestingDate) : "";
            });
            if (lazyLoading) {
                vm.gridOptions.data = [...vm.gridOptions.data, ...vm.evfs.data];
            } else {
                vm.gridOptions.data = vm.evfs.data;
            }
            vm.totalResults = vm.evfs.totalResults;
            vm.pagesLoaded = Math.ceil(vm.gridOptions.data.length / vm.pageSize);

            let keepLoading = vm.totalResults - (vm.pagesLoaded * vm.pageSize) > 0;

            vm.evfGridApis.infiniteScroll.dataLoaded(false, keepLoading);
        }
        
        vm.validateDelete = function() {
            vm.canDelete = vm.canWrite && vm.selectedExpectedVestFactors.length > 0;
        }

        vm.validateExport = function() {
            vm.canExport = vm.selectedExpectedVestFactors.length > 0;
        }
    }

})();