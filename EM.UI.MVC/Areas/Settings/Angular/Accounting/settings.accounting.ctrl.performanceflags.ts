(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctPerformanceFlagsController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "accountingGatewaySvc", "$uibModal", "$q", "$scope", "validationService", "deleteService", "$localStorage", "uiGridEditConstants","uiGridConstants"];

    function controllerFn(accountingSvc, uiAlertsService: uic.UiAlertsService, accountingGatewaySvc, $uibModal, $q: ng.IQService, $scope, validationService, deleteService, $localStorage, uiGridEditConstants: any, uiGridConstants) {

        $scope.forms = {};

        var me = this;
        me.perfs = [];
        me.PAPopData = {};
        me.filterPopupTitle = "Participant Attributes";
        me.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;

        me.categories = [];
        me.participantAttributes = [];
        me.participantAttributesCopy = [];
        me.isCreatingNew = true;
        me.participantAttributeDetails = [];

        let categoryNamesPromise = accountingSvc.getCategoryNames();
        categoryNamesPromise.then(result => {
            this.categories = result.data;
        });

        me.getSelectedCategoryValues = function ({ id }) {
            return accountingSvc.getSelectedCategoryValues(id);
        }
        me.isInitialized = false;
        uiAlertsService.alerts = [];

        me.selectedPerformanceFlags = [];
        me.performanceFlag = {};
        me.plans = [];

        me.isTabReadOnly = () => {
            return accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingPerformanceSettings);
        }

        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && !me.isTabReadOnly();
        me.perfFlags = [

            { id: 'Probable', value: 'Probable' },
            { id: 'Reasonably Probable', value: 'Reasonably Probable' },
            { id: 'Improbable', value: 'Improbable' }
        ];

        me.awardTypes = [
            { id: 'PNQ', value: 'PNQ' },
            { id: 'PSS', value: 'PSS' },
            { id: 'PSU', value: 'PSU' },
            { id: 'CPSU', value: 'CPSU' }
        ];

        if (accountingSvc.showPIU) {
            me.awardTypes.push({ id: 'PIU', value: 'PIU' });
        }

        me.dirFunctionExporter = {};

        me.exportSelected = function () {
            me.dirFunctionExporter.exportSelected();
        }

        me.gridOptions = {
            columnDefs: [
                {
                    field: 'awardType', displayName: 'Award Type', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor', cellFilter: 'emptySelectFilter',
                    editDropdownOptionsFunction: function () { return me.awardTypes; }, filter: { type: 'select' }
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, type: 'text' },
                {
                    field: 'planName', displayName: 'Plan', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                            "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.planId\" ng-change=\"MODEL_COL_FIELD=row.entity.planId.value\"" +
                                "ng-options=\"field as field.value CUSTOM_FILTERS " +
                                "for field in editDropdownOptionsArray\">" +
                            "</select>" +
                        "</form>" +
                    "</div>",
                    editDropdownOptionsFunction: function () { return me.plans; }, filter: { type: 'select' }
                },
                {
                    field: 'flag', displayName: 'Perf. Flag', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                            "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.flag\" ng-change=\"MODEL_COL_FIELD=row.entity.flag.value\"" +
                                "ng-options=\"field as field.value CUSTOM_FILTERS " +
                                "for field in editDropdownOptionsArray\">" +
                            "</select>" +
                        "</form>" +
                    "</div>",
                    editDropdownOptionsArray: me.perfFlags, filter: { type: 'select' }
                },
                {
                    field: 'grantDate', displayName: 'Grant Date', filterCellFiltered: true, enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"grantDate\" input-name=\"grantDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                },
                {
                    field: 'asOfDate', displayName: 'As Of Date', filterCellFiltered: true, enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                }
            ]
        }

        if (me.isPerformanceHybridEnabled) {
            me.gridOptions.columnDefs.push(
                {
                    field: 'cycledate', displayName: 'Vesting Date', filterCellFiltered: true, enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"cycledate\" input-name=\"cycledate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                },
                { field: 'metric', displayName: 'Metric Number', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, type: 'number' }
            );
        }

        //me.gridOptions.columnDefs.push(
        //    {
        //        field: 'participantAttribute', displayName: 'Participant Attribute', enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-center', width: 160,
        //        cellTemplate: me.safeForReadOnly ?
        //            `<button type="button" class="btn btn-primary btn-sm" ng-click="grid.appScope.vm.rowActionFn(row.entity.id, true)">
        //                        <span class="glyphicon glyphicon-pencil" aria-hidden="true"></span>
        //                </button>
        //                <button type="button" class="btn btn-secondary btn-sm" ng-click="grid.appScope.vm.rowActionFn(row.entity.id, false)">
        //                        <span class="glyphicon glyphicon-eye-open" aria-hidden="true"></span>
        //                </button>` :
        //            `<button type="button" class="btn btn-secondary btn-sm" ng-click="grid.appScope.vm.rowActionFn(row.entity.id, false)">
        //                        <span class="glyphicon glyphicon-eye-open" aria-hidden="true"></span>
        //                </button>`,
        //        enableFiltering: false,
        //        visible:false
        //    }
        //);

        me.openPAEditModal = function (id, canEdit) {
            var record = me.perfs.find(record => record.id === id);
            let pa = [];
            let paCopy = [];
            let paCategories = [];
            me.isInitialized = false;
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
                    me.isInitialized = true;

                    const modalInstance = $uibModal.open({
                        controller: "settingsUtilParticpantAttributeControllerDir",
                        controllerAs: "ctrl",
                        resolve: {
                            attributeslist: () => pa,
                            participantAttrPopUpEditMode: () => canEdit,
                            categories: () => paCategories,
                            isCreatingNew: () => false,
                            participantAttributesCopy: () => paCopy,
                            getselectedcategoryvalues: () => me.getSelectedCategoryValues,
                            filterPopupTitle: () => me.filterPopupTitle
                        },
                        scope: $scope,
                        size: "lg",
                        templateUrl: "/em/Scripts/Angular/modules/uicomponents/participantAttributePopUp.html"
                    });

                    modalInstance.result.then((result) => {
                        record.participantAttributes = result.participantAttributeDetails;
                        me.saveChangesFn(record, _, _);
                    });
                });
            }).catch((err) => {
                me.isInitialized = true;
            });
        }

        // get award types, plans, and grid data
        me.getData = function () {
            me.isInitialized = false;
            var promises = [];
            var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
            promises.push(accountingOptionsPromise);

            var planListPromise = accountingGatewaySvc.getPlanListPromise();
            promises.push(planListPromise);

            var dataPromise = accountingSvc.getPerformanceFlagsPromise();
            promises.push(dataPromise);
            $q.all(promises).then(function (results) {
                

                // plans dropdown list
                var planOptionsList = [];
                results[1].forEach(function (plan) {
                    planOptionsList.push({
                        id: plan.id,
                        value: plan.planName
                    });
                });
                me.plans = planOptionsList;              
                // grid data
                results[2].forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    if (item.grantDate) {
                        item.grantDate = new Date(item.grantDate);
                    }
                    item.cycledate = item.cycledate ? new Date(item.cycledate) : "";
                });
                me.gridOptions.data = results[2];
                me.perfs = results[2];
                me.isInitialized = true;

            }, function (err) {
                me.isInitialized = true;

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
               
            });
        }();
     
        // Save changes to a performance flag
        me.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            if ((rowEntity.metric !== undefined && rowEntity.metric !== null) && (!Number.isInteger(rowEntity.metric) || rowEntity.metric < 0 || rowEntity.metric > 99)) {
                uiAlertsService.createErrorAlert("Metric Number must be an integer between 0 and 99 or left empty.");
                me.isInitialized = false;
                me.reloadData();
                return;
            }
            uiAlertsService.createSavingAlert();
            me.isInitialized = false;
            // Only when we're changing the column will we have an object as the value. Otherwise, we shall have the Id
            if (colDef.name == "planName") {
                rowEntity.planId = rowEntity.planId.id;
            }
            var performanceFlag = {
                id: rowEntity.id,
                companyId: rowEntity.companyId,
                awardType: rowEntity.awardType,
                planId: rowEntity.planId,
                flag: rowEntity.flag,
                awardNumber: rowEntity.awardNumber,
                grantDate: rowEntity.grantDate,
                asOfDate: rowEntity.asOfDate,
                metric: rowEntity.metric,
                cycledate: rowEntity.cycledate,
                participantAttributes: rowEntity.participantAttributes
            }

            var savePromise = accountingSvc.updatePerformanceFlagsPromise(performanceFlag);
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
                me.reloadData();
            });
        }

        // Create a new performance flag
        me.createPerformanceFlag = function () {
            me.isInitialized = false;
            var activeForm = $scope.forms.performanceFlagsForm;

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                me.isInitialized = true;
            }

            else if (!(me.performanceFlag.grandDate || me.performanceFlag.planId || (me.performanceFlag.awardNumber && me.performanceFlag.awardType))) {

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("A valid award type/number, a plan, or a grant date should be selected to set the performance flag");
                me.isInitialized = true;
            }
            else {
                me.performanceFlag.participantAttributes = me.participantAttributeDetails;
                var savePromise = accountingSvc.createPerformanceFlagsPromise(me.performanceFlag);
                savePromise.then(function (result) {
                    if(result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        me.reloadData();
                        me.performanceFlag = {};
                        me.participantAttributes = [];
                        me.participantAttributesCopy = [];
                        me.participantAttributeDetails = [];
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                    me.isInitialized = true;
                });

            }
        }

        //Delete performance flags
        me.deletePerformanceFlag = function () {
            var success = deleteService.confirmAndDelete(
                    'Deleting the selected performance flags cannot be reversed. Continue?',
                    'sm',
                    me.selectedPerformanceFlags,
                    'performance flag(s)',
                    me,
                    me.isInitialized,
                    uiAlertsService,
                    accountingSvc.deletePerformanceFlagsPromise,
                    null,
                    function(res) {
                        me.selectedPerformanceFlags = [];
                    }
                );
        }

        me.reloadData = function () {
            // Get Data
            var dataPromise = accountingSvc.getPerformanceFlagsPromise();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.asOfDate = item.asOfDate ? new Date(item.asOfDate) : "";
                    item.grantDate = item.grantDate ? new Date(item.grantDate) : "";
                    item.cycledate = item.cycledate ? new Date(item.cycledate) : "";
                });
                me.gridOptions.data = data;
                me.perfs = data;
            });

            dataPromise.finally(function () {
                me.isInitialized = true;
            });
        }

        me.validatMetricKeyPress = function (event) {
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
    }

})();