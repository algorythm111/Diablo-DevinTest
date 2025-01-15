(() => {
    class SettingsPerfSettingsController {

        public safeForReadOnly: boolean;
        public capTableAnalyticsEnabled: boolean;
        public dirFunctionExporter: any;
        public selectedRecords = [];
        public isInitialized = false;
        public perfSettings: any;
        public accountingOptions = { grantPackageCodes: [] };
        public planList = [];

        public awardTypes = [
            { id: 'PNQ', value: 'PNQ' },
            { id: 'PSS', value: 'PSS' },
            { id: 'PSU', value: 'PSU' },
            { id: 'CPSU', value: 'CPSU' }//,
            //{ id: 'N', value: 'NQSO'}
        ];

        public perfFlags = [

            { id: 'Probable', value: 'Probable' },
            { id: 'Reasonably Probable', value: 'Reasonably Probable' },
            { id: 'Improbable', value: 'Improbable' }
        ];

        static readonly $inject = [
            "accountingSvc",
            "accountingGatewaySvc",
            "$q",
            "$scope",
            "validationService",
            "uiAlertsService",
            "$localStorage",
            "deleteService",
            "profileState",
            "roleEnum",
        ];

        constructor(
            private readonly accountingSvc,
            private readonly accountingGatewaySvc,
            private readonly $q: ng.IQService,
            private readonly $scope,
            private readonly validationService: ValidationService,
            private uiAlertsService: uic.UiAlertsService,
            private $localStorage,
            private deleteService,
            private profileState: any,
            private roleEnum: RoleEnum,
        ) {
            this.getData();
            this.dirFunctionExporter = {};
            this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
            this.capTableAnalyticsEnabled = this.$localStorage.userProfileLocal.capTableAnalyticsEnabled
                && this.profileState.storage.roleId === this.roleEnum.Stock_Option_Admin;
            if (this.capTableAnalyticsEnabled)
                this.gridOptions.columnDefs = this.columnDefsCapTableAnalytics;
            if (accountingSvc.showPIU) {
                this.awardTypes.push({ id: 'PIU', value: 'PIU' });
            }

        }

        public getAwardTypeOptions() {
            return this.awardTypes;
        }

        public getPlanListOptions() {
            return this.planList;
        }

        public getPerfFlags() {
            return this.perfFlags;
        }


        public getGrantPackageCodeListOptions() {
            return this.accountingOptions.grantPackageCodes;
        }

        public exportSelected() {
            this.dirFunctionExporter.exportSelected();
        }

        public getData() {
            this.isInitialized = false;
            var promises = [];
            var accountingOptionsPromise = this.accountingGatewaySvc.getAccountingOptions();
            promises.push(accountingOptionsPromise);

            var planListPromise = this.accountingGatewaySvc.getPlanListPromise();
            promises.push(planListPromise);

            var dataPromise = this.accountingSvc.getExpectedVestFactorsPromise();
            promises.push(dataPromise);

            dataPromise = this.accountingSvc.getAnalyticsPerformanceFactorsPromise();
            promises.push(dataPromise);

            dataPromise = this.accountingSvc.getExpectedPerformanceFactorsPromise();
            promises.push(dataPromise);

            dataPromise = this.accountingSvc.getPerformanceFlagsPromise();
            promises.push(dataPromise);

            this.$q.all(promises).then((results) => {
                // accountig options dropdown list
                this.accountingOptions = this.accountingSvc.massageOptionsData(results[0]);

                // plans dropdown list
                var planOptionsList = [];
                results[1].forEach(function (plan) {
                    planOptionsList.push({
                        id: plan.id,
                        value: plan.planName
                    });
                });
                this.planList = planOptionsList;

                // grid data getExpectedVestFactorsPromise
                this.prepareRecords(results[2]);

                // grid data getAnalyticsPerformanceFactorsPromise
                this.prepareRecords(results[3]);

                // grid data getExpectedPerformanceFactorsPromise
                this.prepareRecords(results[4]);

                // grid data getPerformanceFlagsPromise
                this.prepareRecords(results[5]);

                this.isInitialized = true;
            });
        }

        public prepareRecords(data) {
            data.forEach(function (item) {
                if (!item.asOfDate) item.asOfDate = '';
                else item.asOfDate = new Date(item.asOfDate);
                item.grantDate = new Date(item.grantDate);
            });
            this.gridOptions.data = this.gridOptions.data.concat(data);
        }

        public prepareAnalyticsPerformanceFactor(record) {
            let data = {
                id: record.id,
                companyId: record.companyId,
                awardType: record.awardType,
                grantDate: record.grantDate,
                awardNumber: record.awardNumber,
                analyticsPerfFactor: record.analyticsPerfFactor,
                plan: record.plan,
                planName: record.planName,
            }
            return data;
        }

        public prepareExpectedVestFactor(record) {
            let data = {
                id: record.id,
                companyId: record.companyId,
                awardType: record.awardType,
                grantDate: record.grantDate,
                asOfDate: record.asOfDate,
                awardNumber: record.awardNumber,
                expectedVestFactor: record.expectedVestFactor,
                plan: record.plan,
                grantPackageCodeId: record.grantPackageCodeId,
                grantPackageCode: record.grantPackageCode,
                planName: record.planName,
            }
            return data;
        }

        public prepareExpectedPerformanceFactor(record) {
            let data = {
                id: record.id,
                companyId: record.companyId,
                awardType: record.awardType,
                grantDate: record.grantDate,
                asOfDate: record.asOfDate,
                awardNumber: record.awardNumber,
                performanceFactor: record.performanceFactor,
                plan: record.plan,
                planName: record.planName,
                grantPackageCodeId: record.grantPackageCodeId,
                grantPackageCode: record.grantPackageCode,
            }
            return data;
        }

        public preparePerformanceFlags(record) {
            let data = {
                id: record.id,
                companyId: record.companyId,
                awardType: record.awardType,
                awardNumber: record.awardNumber,
                plan: record.plan,
                planName: record.planName,
                grantDate: record.grantDate,
                flag: record.flag,
                asOfDate: record.asOfDate,
            }
            return data;
        }

        // create 
        public createNew() {
            this.isInitialized = false;
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();
            var activeForm = this.$scope.perfSettingsForm;

            if (activeForm.$invalid) {
                this.validationService.setFormDirty(activeForm);
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                this.isInitialized = true;
            }
            else {
                let promises = [];
                let promiseData;

                if (this.perfSettings.analyticsPerfFactor > 0) {
                    promiseData = this.prepareAnalyticsPerformanceFactor(this.perfSettings);
                    var savePromise = this.accountingSvc.createAnalyticsPerformanceFactorPromise(promiseData);
                    promises.push(savePromise);
                }
                if (this.perfSettings.expectedVestFactor > 0) {
                    promiseData = this.prepareExpectedVestFactor(this.perfSettings);
                    var savePromise = this.accountingSvc.createExpectedVestFactorPromise(promiseData);
                    promises.push(savePromise);
                }
                if (this.perfSettings.performanceFactor > 0) {
                    promiseData = this.prepareExpectedPerformanceFactor(this.perfSettings);
                    var savePromise = this.accountingSvc.createExpectedPerformanceFactorPromise(promiseData);
                    promises.push(savePromise);
                }
                if (this.perfSettings.flag) {
                    promiseData = this.preparePerformanceFlags(this.perfSettings);
                    var savePromise = this.accountingSvc.createPerformanceFlagsPromise(promiseData);
                    promises.push(savePromise);
                }

                this.$q.all(promises).then((result) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                });
                this.$q.all(promises).catch((err) =>{
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                this.$q.all(promises).finally(() => {
                    this.reloadData();
                    this.isInitialized = true;
                    activeForm.$setPristine();
                });
            }
        }

        public saveChangesFn = (rowEntity, oldValue, colDef): void => {
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();
            var promises = [];
            let promiseData;
            if (!oldValue) {
                if (colDef.name == 'analyticsPerfFactor' || colDef.name == 'expectedVestFactor' || colDef.name == 'performanceFactor' || colDef.name == 'flag') {
                    rowEntity[colDef.field] = oldValue;
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(`Cannot modify ${colDef.displayName} field.`);
                    return;
                }

            }

            if (rowEntity.analyticsPerfFactor) {
                promiseData = this.prepareAnalyticsPerformanceFactor(rowEntity);
                var savePromise = this.accountingSvc.updateAnalyticsPerformanceFactorPromise(promiseData);
                promises.push(savePromise);
            }
            if (rowEntity.expectedVestFactor) {
                promiseData = this.prepareExpectedVestFactor(rowEntity);
                var savePromise = this.accountingSvc.updateExpectedVestFactorPromise(promiseData);
                promises.push(savePromise);
            }
            if (rowEntity.performanceFactor) {
                promiseData = this.prepareExpectedPerformanceFactor(rowEntity);
                var savePromise = this.accountingSvc.updateExpectedPerformanceFactorPromise(promiseData);
                promises.push(savePromise);
            }
            if (rowEntity.flag) {
                promiseData = this.preparePerformanceFlags(rowEntity);
                var savePromise = this.accountingSvc.updatePerformanceFlagsPromise(promiseData);
                promises.push(savePromise);
            }

            this.$q.all(promises).then((result) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavedAlert();
                this.reloadData();
            });
            this.$q.all(promises).catch((err) => {
                rowEntity[colDef.field] = oldValue;
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            });
        }

        public deleteSelected(): void {
            var success = this.deleteService.confirmAndDelete(
                'Deleting the selected records cannot be reversed. Continue?',
                'sm',
                this.selectedRecords,
                'Selected records',
                this,
                this.isInitialized,
                this.uiAlertsService,
                this.deleteRecords.bind(this),
                null,
                function (res) {
                    this.selectedRecords = [];
                }
            );
        }

        public deleteRecords(id: number): ng.IPromise<util.interfaces.ISaveResult> {
            let record = this.selectedRecords.find(x => x.id == id);
            let promise;
            if (record.analyticsPerfFactor) {
                promise = this.accountingSvc.deleteAnalyticsPerformanceFactorPromise(record.id);
            }
            if (record.expectedVestFactor) {
                promise = this.accountingSvc.deleteExpectedVestFactorPromise(record.id);
            }
            if (record.performanceFactor) {
                promise = this.accountingSvc.deleteExpectedPerformanceFactorPromise(record.id);
            }
            if (record.flag) {
                promise = this.accountingSvc.deletePerformanceFlagsPromise(record.id);
            }
            promise.then(r => {
                if (r.successful) {
                    this.gridOptions.data = this.gridOptions.data.filter(x => x.id != id);
                }
            });
            return promise;
        }

        public reloadData() {

            this.isInitialized = false;
            var promises = [];

            var dataPromise = this.accountingSvc.getExpectedVestFactorsPromise();
            promises.push(dataPromise);

            dataPromise = this.accountingSvc.getAnalyticsPerformanceFactorsPromise();
            promises.push(dataPromise);

            dataPromise = this.accountingSvc.getExpectedPerformanceFactorsPromise();
            promises.push(dataPromise);

            dataPromise = this.accountingSvc.getPerformanceFlagsPromise();
            promises.push(dataPromise);

            this.$q.all(promises).then((results) => {

                this.gridOptions.data = [];
                // grid data getExpectedVestFactorsPromise
                this.prepareRecords(results[0]);

                // grid data getAnalyticsPerformanceFactorsPromise
                this.prepareRecords(results[1]);

                // grid data getExpectedPerformanceFactorsPromise
                this.prepareRecords(results[2]);

                // grid data getPerformanceFlagsPromise
                this.prepareRecords(results[3]);

                this.isInitialized = true;
            });
        }

        public changeCapTableAnalytics() {
            if (this.perfSettings.analyticsPerfFactor > 0) this.perfSettings.asOfDate = null;
        }

        public setDirtyByPlan() {
            this.$scope.perfSettingsForm.grantDate.$setDirty();
            this.$scope.perfSettingsForm.awardType.$setDirty();
        }


        gridOptions = {
            columnDefs: [
                {
                    field: 'awardType',
                    displayName: 'Award Type',
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: this.getAwardTypeOptions.bind(this),
                    filter: { type: 'select' }
                },
                {
                    field: 'grantDate',
                    displayName: 'Grant Date',
                    filterCellFiltered: true,
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    type: 'date',
                    enableCellEdit: true,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        '<div>' +
                        '<form name="inputForm">' +
                        '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="grantDate" input-name="grantDate" no-button="true">' +
                        '</date-picker-inline-edit>' +
                        '</form>' +
                        '</div>'
                },
                {
                    field: 'asOfDate',
                    displayName: 'As Of Date',
                    filterCellFiltered: true,
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    type: 'date',
                    enableCellEdit: true,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        '<div>' +
                        '<form name="inputForm">' +
                        '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="asOfDate" input-name="asOfDate" no-button="true">' +
                        '</date-picker-inline-edit>' +
                        '</form>' +
                        '</div>'
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: true },
                { field: 'expectedVestFactor', displayName: 'Expense Performance Factor', enableColumnMenu: false, enableCellEdit: true },
                { field: 'performanceFactor', displayName: 'EPS Performance Factor', enableColumnMenu: false, enableCellEdit: true },
                {
                    field: 'flag',
                    displayName: 'Perf. Flag',
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.flag\" ng-change=\"MODEL_COL_FIELD=row.entity.flag.value\"" +
                        "ng-options=\"field as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: this.getPerfFlags.bind(this),
                    filter: { type: 'select' }
                },
                {
                    field: 'planName',
                    displayName: 'Plan',
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.plan\" ng-change=\"MODEL_COL_FIELD=row.entity.plan\"" +
                        "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: this.getPlanListOptions.bind(this), filter: { type: 'select' }
                },
                {
                    field: 'grantPackageCode',
                    displayName: 'Grant Package Code',
                    enableColumnMenu: false,
                    enableCellEdit: true,
                    cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.grantPackageCodeId\" ng-change=\"MODEL_COL_FIELD = row.entity.grantPackageCodeId\" " +
                        "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: this.getGrantPackageCodeListOptions.bind(this),
                    filter: { type: 'select' }
                }
            ],
            data: []
        };

        columnDefsCapTableAnalytics = [
            {
                field: 'awardType',
                displayName: 'Award Type',
                enableColumnMenu: false,
                enableCellEdit: true,
                editableCellTemplate: 'ui-grid/dropdownEditor',
                editDropdownOptionsFunction: this.getAwardTypeOptions.bind(this),
                filter: { type: 'select' }
            },
            {
                field: 'grantDate',
                displayName: 'Grant Date',
                filterCellFiltered: true,
                enableColumnMenu: false,
                cellFilter: 'date:"MM/dd/yyyy"',
                type: 'date',
                enableCellEdit: true,
                cellClass: 'grid-align-center',
                editableCellTemplate:
                    '<div>' +
                    '<form name="inputForm">' +
                    '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="grantDate" input-name="grantDate" no-button="true">' +
                    '</date-picker-inline-edit>' +
                    '</form>' +
                    '</div>'
            },
            {
                field: 'asOfDate',
                displayName: 'As Of Date',
                filterCellFiltered: true,
                enableColumnMenu: false,
                cellFilter: 'date:"MM/dd/yyyy"',
                type: 'date',
                enableCellEdit: true,
                cellClass: 'grid-align-center',
                editableCellTemplate:
                    '<div>' +
                    '<form name="inputForm">' +
                    '<date-picker-inline-edit date-model="MODEL_COL_FIELD" input-id="asOfDate" input-name="asOfDate" no-button="true">' +
                    '</date-picker-inline-edit>' +
                    '</form>' +
                    '</div>'
            },
            { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: true },
            { field: 'analyticsPerfFactor', displayName: 'Analytics Performance Factor', enableColumnMenu: false, enableCellEdit: true },
            { field: 'expectedVestFactor', displayName: 'Expense Performance Factor', enableColumnMenu: false, enableCellEdit: true },
            { field: 'performanceFactor', displayName: 'EPS Performance Factor', enableColumnMenu: false, enableCellEdit: true },
            {
                field: 'flag',
                displayName: 'Perf. Flag',
                enableColumnMenu: false,
                enableCellEdit: true,
                editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                    "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.flag\" ng-change=\"MODEL_COL_FIELD=row.entity.flag.value\"" +
                    "ng-options=\"field as field.value CUSTOM_FILTERS " +
                    "for field in editDropdownOptionsArray\">" +
                    "</select>" +
                    "</form>" +
                    "</div>",
                editDropdownOptionsFunction: this.getPerfFlags.bind(this),
                filter: { type: 'select' }
            },
            {
                field: 'planName',
                displayName: 'Plan',
                enableColumnMenu: false,
                enableCellEdit: true,
                editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                    "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.plan\" ng-change=\"MODEL_COL_FIELD=row.entity.plan\"" +
                    "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                    "for field in editDropdownOptionsArray\">" +
                    "</select>" +
                    "</form>" +
                    "</div>",
                editDropdownOptionsFunction: this.getPlanListOptions.bind(this), filter: { type: 'select' }
            },
            {
                field: 'grantPackageCode',
                displayName: 'Grant Package Code',
                enableColumnMenu: false,
                enableCellEdit: true,
                cellFilter: 'emptySelectFilter',
                editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                    "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.grantPackageCodeId\" ng-change=\"MODEL_COL_FIELD = row.entity.grantPackageCodeId\" " +
                    "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                    "for field in editDropdownOptionsArray\">" +
                    "</select>" +
                    "</form>" +
                    "</div>",
                editDropdownOptionsFunction: this.getGrantPackageCodeListOptions.bind(this),
                filter: { type: 'select' }
            }
        ]
    }

    angular.module('settings.accounting').controller('settingsPerfSettingsController', SettingsPerfSettingsController);
})();