namespace admin.analytics {

    class AdminAnalyticsOutcomeScenariosController implements ng.IController {

        public isLoaded: boolean = true;
        public pageName: string = 'Outcome Scenarios';
        public spinnerStatus = { active: true };
        public selectedItems: OutcomeScenario[] = [];

        public actionList: uic.types.ICallbackAction[] = [
            {
                displayName: 'New Scenario',
                action: () => this.newScenario(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin
            },
            {
                displayName: 'New PIU Scenario',
                action: () => this.newPIUScenario(),
                hide: () => !this.piuScenarioAvailable,
                disabled: () => !this.piuScenarioAvailable,
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin
            },
            {
                displayName: 'Modify Scenario',
                disabled: () => !this.selectedItems || this.selectedItems.length !== 1,
                action: () => this.onModifyScenario(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin
            },
            {
                displayName: 'Reports',
                action: () => this.reports(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin
            },
            {
                displayName: 'Delete Selected',
                action: () => this.deleteSelected(),
                disabled: () => !this.selectedItems || this.selectedItems.length <= 0,
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin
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
            '$state',
            'roleEnum'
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
            private $state,
            private roleEnum: RoleEnum
        ) {
            this.initColumnDefs();
            uiAlertsService.clearAlerts();
        }

        get userProfileLocal() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        get onclickFunc() {
            return (scenario: OutcomeScenario) => {
                this.modifyScenario(scenario);
            }
        }

        get piuScenarioAvailable() {
            return this.userProfileLocal.showPIU;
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

        public reports() {
            this.analyticsSvc.navigateToReportsPage();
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
                    { field: 'investorBuyInValue', displayName: 'INVESTOR BUY-IN VALUE PER SHARE', cellFilter: 'customCurrency:6', visible: false } as uiGrid.IColumnDef,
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
