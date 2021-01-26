namespace admin.analytics {

    class AdminAnalyticsOutcomeScenariosController implements ng.IController {

        public isLoaded: boolean = true;
        public pageName: string = 'Outcome Scenarios';
        public spinnerStatus = { active: true };
        public selectedItems: OutcomeScenario[] = [];

        public actionList: uicomponents.IActionDropdownItem[] = [
            {
                displayName: 'New Scenario',
                action: () => this.newScenario(),
                safeForReadOnly: false
            },
            {
                displayName: 'New PIU Scenario',
                action: () => this.newPIUScenario(),
                hide: () => !this.piuScenarioAvailable,
                disabled: () => !this.piuScenarioAvailable,
                safeForReadOnly: false
            },
            {
                displayName: 'Modify Scenario',
                disabled: () => !this.selectedItems || this.selectedItems.length !== 1,
                action: () => this.onModifyScenario(),
                safeForReadOnly: false
            },
            {
                displayName: 'Execute Outcome Scenario',
                action: () => this.modalOutcomeScenarios(),
                safeForReadOnly: false
            },
            {
                displayName: 'Break Point Analyzer',
                action: () => this.breakPointAnalyzer(),
                safeForReadOnly: false
            },
            {
                displayName: 'Fully Diluted Cap Table',
                action: () => this.modalFullyDiluted(),
                safeForReadOnly: false
            },
            {
                displayName: 'Terms & Conditions',
                action: () => this.modalTermsConditions(),
                safeForReadOnly: false
            },
            {
                displayName: 'PIU Exit Table-Summary',
                action: () => this.modalPIUExitTableSummary(),
                safeForReadOnly: false
            },
            {
                displayName: 'PIU Exit Table-Detail',
                action: () => this.modalPIUExitTableDetail(),
                safeForReadOnly: false
            },
            {
                displayName: 'Personal Outcome Analysis',
                action: () => this.modalPersonalOutcomeAnalysis(),
                safeForReadOnly: false
            },
            {
                displayName: 'Delete Selected',
                action: () => this.deleteSelected(),
                disabled: () => !this.selectedItems || this.selectedItems.length <= 0,
                safeForReadOnly: false
            }
        ];

        public columnDefs: uiGrid.IColumnDef[];

        public dataSourcePromise = this.analyticsSvc.getOutcomeScenarios();

        public static readonly $inject = [
            'analyticsSvc',
            'analyticsGatewaySvc',
            '$scope',
            '$location',
            '$uibModal',
            '$log',
            '$localStorage',
            'uiAlertsService',
            '$q',
            '$confirm',
            '$state'
        ];

        constructor(
            private analyticsSvc: AdminAnalyticsService,
            private analyticsGatewaySvc: AnalyticsGatewayService,
            private $scope: ng.IScope,
            private $location: ng.ILocationService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $log,
            private $localStorage: LocalStorageService,
            private uiAlertsService,
            private $q: ng.IQService,
            private $confirm,
            private $state
        ) {
            this.initColumnDefs();
            uiAlertsService.clearAlerts();
        }

        get onclickFunc() {
            return (scenario: OutcomeScenario) => {
                this.modifyScenario(scenario);
            }
        }

        get piuScenarioAvailable() {
            return this.$localStorage['userProfileLocal'].showPIU;
        }

        public newScenario() {
            this.analyticsSvc.navigateToOutcomeScenarioCreatePage();
        }

        public newPIUScenario() {
            this.analyticsSvc.navigateToOutcomeScenarioCreatePage(OutcomeScenarioType.PIU);
        }

        public onModifyScenario() {
            const scenario = this.selectedItems[0];
            if (scenario) {
                this.modifyScenario(scenario);
            }
        }

        public breakPointAnalyzer() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Break Point Analyzer',
                    reportCode: 'Break_Point_Analyzer',
                    filterCodes: ['ReportDateRange', 'ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public modalFullyDiluted() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Fully Diluted Capitalization Table - Detail',
                    reportCode: 'CAP_TAB_FUL_DTL',
                    filterCodes: ['ReportDateRange', 'ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public modalOutcomeScenarios() {
            this.openExecuteOutcomeScenarioModal({
                data: () => ({
                    title: 'Execute Outcome Scenario',
                    reportCode: 'Outcome_Scenarios',
                    filterCodes: ['ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public modalPIUExitTableSummary() {
            this.openReportModal({
                data: () => ({
                    title: 'PIU Exit Table-Summary',
                    reportCode: 'PIU_EXIT_TABLE_SUMMARY',
                    filterCodes: ['ReportDateRange', 'ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public modalPIUExitTableDetail() {
            this.openReportModal({
                data: () => ({
                    title: 'PIU Exit Table-Detail',
                    reportCode: 'PIU_EXIT_TABLE_DETAIL',
                    filterCodes: ['ReportDateRange', 'ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public modalTermsConditions() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Terms & Conditions',
                    reportCode: 'SEC_TERMS_CONDTS',
                    filterCodes: ['ReportDateRange', 'ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public modalPersonalOutcomeAnalysis() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Personal Outcome Analysis',
                    reportCode: 'Personal_Outcome_Analysis',
                    filterCodes: ['OutcomeScenario', 'Participants', 'ShowOwnershipWithZeroProceeds', 'ReportType'],
                    isInteractive: false
                } as IAnalyticsReportModal)
            });
        }

        public deleteSelected() {
            this.$confirm({ text: "Selected Outcome Scenario(s) will be deleted. This cannot be reversed." }, { size: "sm" })
                .then(() => {
                    var outcomeScenarioIds = this.selectedItems.map(o => o.scenarioId);
                    var deletePromise = this.analyticsSvc.deleteOutcomeScenario(outcomeScenarioIds);
                    this.uiAlertsService.clearAlerts();
                    this.spinnerStatus.active = true;
                    var alert = {
                        type: "info",
                        message: "Deleting " + this.selectedItems.length + " Outcome Scenarios."
                    };
                    this.uiAlertsService.addNewAlert(alert);
                    deletePromise.then((result) => {
                        this.uiAlertsService.clearAlerts();
                        var alert = {
                            type: "success",
                            message: "Outcome Scenarios Deleted Successfully"
                        };
                        this.uiAlertsService.addNewAlert(alert);
                        this.$state.reload();
                    });
                    deletePromise.catch((response) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(response);
                    });
                    deletePromise.finally(() => {
                        this.spinnerStatus.active = false;
                    });
                });
        }

        private openReportModal(resolve: any) {
            return this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Analytics/Reports/admin.analytics.report.modal.tmpl.html',
                controller: 'AdminAnalyticsReportModalController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'sm',
                resolve: { ...resolve }
            })
        }

        private openExecuteOutcomeScenarioModal(resolve: any) {
            return this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Analytics/OutcomeScenario/ExecuteOutcomeScenario/admin.analytics.tmpl.execute-outcome-scenario.html',
                controller: 'AdminAnalyticsExecuteOutcomeScenarioModalController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'sm',
                resolve: { ...resolve }
            })
        }

        private modifyScenario(scenario: OutcomeScenario) {
            if (scenario) {
                this.analyticsSvc.navigateToOutcomeScenarioEditPage(scenario);
            }
        }

        private initColumnDefs() {
            const colDefs: uiGrid.IColumnDef[] = [
                { field: 'name', displayName: 'SCENARIO NAME', visible: true },
                { field: 'enterpriseValue', displayName: 'ENTERPRISE VALUE', cellFilter: 'customCurrency', visible: true },
                { field: 'exitDate', displayName: 'EXIT DATE', visible: true },
                { field: 'createUser', displayName: 'CREATED BY', visible: true },
                { field: 'createDate', displayName: 'CREATED DATE', enableColumnMenu: false, cellFilter: 'date: MM/dd/yyyy', enableCellEdit: false, visible: true },
            ];
            if (this.piuScenarioAvailable) {
                colDefs.push(
                    { field: 'investorBuyInValue', displayName: 'INVESTOR BUY-IN VALUE', cellFilter: 'customCurrency:6', visible: false } as uiGrid.IColumnDef,
                    { field: 'scenarioTypeName', displayName: 'SCENARIO TYPE', filter: { type: 'select' }, visible: false } as uiGrid.IColumnDef,
                )
            }
            this.columnDefs = colDefs;
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsOutcomeScenariosController', AdminAnalyticsOutcomeScenariosController);
    })();

}
