namespace settings.plans {

    class SettingsPlanListController implements ng.IController {

        showErrorMsg = false;
        spinnerStatus = { active: true };
        refreshAfterDelDirFn = null;
        // selected plans
        selectedPlans: IStockIncentivePlan[] = [];

        // data to be passed into the list page directive
        datasource = { data: [] };

        // the grid will use this url and tack on the 'id' property of the row entity on the end to get to a detail page
        detailRelativeUrl = '/em/Settings/Plan/Detail/';

        // Data load
        datasourcePromise = this.planService.getPlanList(this.capTableAnalyticsEnabled);

        // name of the page to be passed into the list page directive
        pageName = 'Plans';

        // column definitions to be passed into the list page directive
        columnDefs: uiGrid.IColumnDef[] = [
            { field: 'planName', displayName: 'PLAN NAME', visible: true },
            { field: 'sequenceNumber', displayName: 'ID #', type: 'number', visible: true },
            { field: 'security.securityName', name: 'securityName', displayName: 'SECURITY NAME', visible: true, filter: { type: 'select' } },
            { field: 'effectiveDate', cellFilter: 'date:\'MM/dd/yyyy\'', type: 'date', displayName: 'EFFECTIVE DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'currentReserveShares', displayName: 'CURRENT RESERVE SHARES', type: 'number', visible: true, cellFilter: this.planSvc.formatShareNumber(), filterCellFiltered: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },            
            { field: 'planExpirationYears', displayName: 'PLAN EXPIRATION (YEARS)', type: 'number', visible: false },
            { field: 'pricingModel', displayName: 'PRICING MODEL', visible: false },
            { field: 'preAdoptionExpenseAllocation', displayName: 'PRE-ADOPTION EXPENSE ALLOCATION', visible: false },
            { field: 'postAdoptionExpenseAllocationNonPerformanceAwards', displayName: 'POST-ADOPTION EXPENSE ALLOCATION (NON-PERF)', visible: false },
            { field: 'postAdoptionExpenseAllocationPerformanceAwards', displayName: 'POST-ADOPTION EXPENSE ALLOCATION (PERF)', visible: false },
            { field: 'grantLifeModel', displayName: 'GRANT LIFE MODEL', visible: false },
            { field: 'straightLineExpensingMethod', displayName: 'STRAIGHT LINE EXPENSING METHOD', visible: false },
            { field: 'calculateVolatilityDynamically', displayName: 'CALCULATE VOLATILITY DYNAMICALLY', visible: false },
            { field: 'volatilityLookbackYears ', displayName: 'VOLATILITY LOOKBACK YEARS', type: 'number', visible: false },
            { field: 'companyPlanId', displayName: 'COMPANY PLAN ID', visible: false },
            { field: 'computeFairValueForPerformanceAwardsAsOf ', displayName: 'COMPUTE FAIR VALUE PERF AWARDS AS OF', visible: false },
            { field: 'amortizeExpenseAsOf', displayName: 'AMORTIZE EXPENSE AS OF', visible: false },
            { field: 'approvedByShareholders', displayName: 'APPROVED BY SHAREHOLDERS', visible: false },
            { field: 'grantDateMarketPriceType', displayName: 'GRANT DATE MARKET PRICE TYPE', visible: false },
            { field: 'defaultGrantActionSetup', displayName: 'DEFAULT GRANT ACTION SETUP', visible: false },
            { field: 'participateInEarnings', displayName: 'PARTICIPATE IN EARNINGS', visible: false },
            { field: 'sharePrecision', displayName: 'SHARE PRECISION', visible: false },
        ];

        // action list to be passed into the list page directive
        actionList: uic.types.ICallbackAction[] = [
            {
                displayName: 'NEW PLAN',
                action: () => this.newPlan(),
                safeForReadOnly: false
            },
            {
                displayName: 'NEW PROPOSED PLAN',
                action: () => this.newProposedPlan(),
                hide: () => !this.capTableAnalyticsEnabled,
                safeForReadOnly: this.roleId == this.roleEnum.Stock_Option_Admin && this.securityLevel == 1
            },
            {
                displayName: 'CONVERT PROPOSED PLAN',
                action: () => this.convertProposedPlan(),
                hide: () => !this.capTableAnalyticsEnabled,
                disabled: () => this.selectedPlans.length === 0 || !_.any(this.selectedPlans, plan => plan.isProposed),
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: () => this.deletePlan(),
                disabled: () => this.selectedPlans.length === 0,
                safeForReadOnly: false
            }
        ];

        get clickFn() {
            return (entity: IStockIncentivePlan) => {
                const detailRelativeUrl = this.detailRelativeUrl + entity.id;
                const url = entity.isProposed ? detailRelativeUrl + '?proposed=true' : detailRelativeUrl;
                window.location.href = url
            }
        }

        get planService() {
            return this.planSvc;
        }

        get profile() {
            return this.profileState.storage  as UserProfileLocalStorage;
        }

        get roleId() {
            return this.profile.roleId;
        }

        get capTableAnalyticsEnabled() {
            return this.profile.capTableAnalyticsEnabled;
        }
        get securityLevel() {
            return this.profile.securityLevel;
        }

        static readonly $inject = ['planSvc', '$confirm', 'uiAlertsService', '$scope', '$q', 'profileState', 'roleEnum'];
        constructor(
            private planSvc: PlanService,
            private $confirm, 
            private uiAlertsService: IUiAlertsService,
            private $scope: ng.IScope,
            private $q: ng.IQService,
            private profileState,
            private roleEnum: RoleEnum
        ) {
            if (this.capTableAnalyticsEnabled) {
                this.columnDefs.push({ field: 'isProposed', displayName: 'PROPOSED', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true });
            }
            setTimeout(function () { currentContext.set('SETTINGS.PLANS') }, 10);
        }

        // functions MUST appear above the action list due to hoisting issues
        newPlan() {
            // redirect to the MVC controller
            window.location.href = '/em/Settings/Plan/Detail';
        }

        newProposedPlan() {
            window.location.href = '/em/Settings/Plan/Detail?proposed=true';
        }

        convertProposedPlan() {
            this.$confirm({ text: 'Converting proposed plan is permanent and cannot be undone. Continue?' }, { size: 'sm' })
                .then(() => {
                    this.spinnerStatus.active = true;
                    this.uiAlertsService.clearAlerts();
                    const promises = this.selectedPlans
                        .filter(plan => plan.isProposed)
                        .map(plan => this.planSvc.convertProposedPlan(plan));

                    this.$q.all(promises)
                        .then(results => this.onConverted(results))
                        .catch((err) => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(err);
                            this.spinnerStatus.active = false;
                        });
            });
        }

        deletePlan() {
            (this.selectedPlans.filter(item => !item.isProposed).length > 0 ? 
                this.$confirm({ text: 'Deleting a Plan is permanent and cannot be undone. Associated data may also be permanently deleted. Continue?' }, { size: 'sm' }) :
                    this.$confirm({ text: 'Deleting a Proposed Plan is permanent and cannot be undone. Associated data may also be permanently deleted. Continue?' }, { size: 'sm' }))
            .then(() => this.onConfirmDeleting());
        }

        setRefreshAfterDelFn(directiveFn) {
            this.refreshAfterDelDirFn = directiveFn;
        };

        private onConfirmDeleting() {
            this.uiAlertsService.clearAlerts();
            this.spinnerStatus.active = true;

            const alert = {
                type: 'info',
                message: 'Deleting ' + this.selectedPlans.length + ' plan(s)...'
            } as IAlert;
            this.uiAlertsService.addNewAlert(alert);

            const promises = [];
            this.selectedPlans.forEach((plan: IStockIncentivePlan) => promises.push(this.planSvc.deletePlan(plan.id, plan.isProposed)));

            this.$q.all(promises)
            .then(
                results => this.onDeleted(results),
                (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.spinnerStatus.active = false;
            });
        }

        private onDeleted(results: ISaveResult[]) {
            const alert = { } as IAlert;
            let successfulCount = 0;

            results.forEach(result => {
                if (result.successful) successfulCount++;
            });

            if (successfulCount === this.selectedPlans.length) {
                alert.type = 'success';
                alert.message = 'Deleted ' + successfulCount + ' plan(s).';
            }
            else {
                alert.type = 'warning';
                alert.message = 'Unable to delete all plan(s).';
            }
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.addNewAlert(alert);

            // reload the user profile to update max share precision for the session
            this.profileState.reload(true);

            this.refreshAfterDelDirFn();

            this.spinnerStatus.active = false;
        }

        private onConverted(results: ISaveResult[]) {
            this.spinnerStatus.active = false;
            this.uiAlertsService.clearAlerts();

            const successfulCount = results.filter(x => x.successful).length;

            if (successfulCount) {
                this.uiAlertsService.addNewAlert({
                    type: 'success',
                    message: `Converted ${successfulCount} Proposed plan successfully`
                });
            }

            results.filter(x => !x.successful).forEach(result => {
                _.forEach(result.errors, error => this.uiAlertsService.createErrorAlert(error));
            });
            results.filter(x => !x.successfulWithWarnings).forEach(result => {
                this.uiAlertsService.createWarningAlerts(result.warnings);
            });

            // reload the user profile to update max share precision for the session
            this.profileState.reload(true);

            this.reloadData();

        }

        private reloadData() {
            window.location.reload();
        }
    }

    (function () {
        angular.module('settings.plans')
            .controller('settingsPlanListController', SettingsPlanListController);

    })();

}