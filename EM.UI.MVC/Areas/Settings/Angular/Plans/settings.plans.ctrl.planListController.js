(function () {
    angular.module("settings.plans")
    .controller("settingsPlanListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["planSvc", "$confirm", "uiAlertsService","$scope","$q", "profileState"];
    function ctrlFn(planSvc, $confirm, uiAlertsService, $scope, $q, profileState) {
        var me = this;
        me.planService = planSvc;
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.refreshAfterDelDirFn = null;
        // selected plans
        me.selectedPlans = [];
        me.profile = profileState.storage;
        me.roleId = me.profile.roleId;

        setTimeout(function () { currentContext.set("SETTINGS.PLANS") }, 10);

        // data to be passed into the list page directive
        me.datasource = { data:[]};

        // name of the page to be passed into the list page directive
        me.pageName = "Plans";

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'planName', displayName: 'PLAN NAME', visible: true },
            { field: 'sequenceNumber', displayName: 'ID #', type: 'number', visible: true },
            { field: 'security.securityName', name: 'securityName', displayName: 'SECURITY NAME', visible: true, filter: { type: 'select' } },
            { field: 'effectiveDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'EFFECTIVE DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'currentReserveShares', displayName: 'CURRENT RESERVE SHARES', type: 'number', visible: true, cellFilter: planSvc.formatShareNumber(), filterCellFiltered: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },
            { field: 'planExpirationYears', displayName: 'PLAN EXPIRATION (YEARS)', type: 'number', visible: false },
            { field: 'pricingModel', displayName: 'PRICING MODEL', visible: false },
            { field: 'preAdoptionExpenseAllocation', displayName: 'PRE-ADOPTION EXPENSE ALLOCATION', visible: false },
            { field: 'postAdoptionExpenseAllocationNonPerformanceAwards', displayName: 'POST-ADOPTION EXPENSE ALLOCATION (NON-PERF)', visible: false },
            { field: 'postAdoptionExpenseAllocationPerformanceAwards', displayName: 'POST-ADOPTION EXPENSE ALLOCATION (PERF)', visible: false },
            { field: 'grantLifeModel', displayName: 'GRANT LIFE MODEL', visible: false },
            { field: 'straightLineExpensingMethod', displayName: 'STRAIGHT LINE EXPENSING METHOD', visible: false },
            { field: 'calculateVolatilityDynamically', displayName: 'CALCULATE VOLATILITY DYNAMICALLY', visible: false },
            { field: 'volatilityLookbackYears ', displayName: 'VOLATILITY LOOKBACK YEARS', type: 'number', visible: false },
            { field: 'calculateSharesGrantedFromSalary ', displayName: 'CALC SHARES GRANTED FROM SALARY', visible: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', type: 'number' },
            { field: 'ruleForSharesGrantedFromSalary ', displayName: 'RULE FOR SHARES CALC FROM SALARY', visible: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', type: 'number' },
            { field: 'companyPlanId', displayName: 'COMPANY PLAN ID', visible: false },
            { field: 'computeFairValueForPerformanceAwardsAsOf ', displayName: 'COMPUTE FAIR VALUE PERF AWARDS AS OF', visible: false },
            { field: 'amortizeExpenseAsOf', displayName: 'AMORTIZE EXPENSE AS OF', visible: false },
            { field: 'approvedByShareholders', displayName: 'APPROVED BY SHAREHOLDERS', visible: false },
            { field: 'grantDateMarketPriceType', displayName: 'GRANT DATE MARKET PRICE TYPE', visible: false },
            { field: 'defaultGrantActionSetup', displayName: 'DEFAULT GRANT ACTION SETUP', visible: false },
            { field: 'participateInEarnings', displayName: 'PARTICIPATE IN EARNINGS', visible: false }

        ];

        // functions MUST appear above the action list due to hoisting issues
        me.newPlan = function () {
            // redirect to the MVC controller
            window.location.href = '/em/Settings/Plan/Detail';
        }

        me.deletePlan = function () {
            $confirm({ text: 'Deleting a Plan is permanent and cannot be undone. Associated data may also be permanently deleted. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + me.selectedPlans.length + ' plan(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                me.selectedPlans.forEach(function (plan) {

                    promises.push(planSvc.deletePlan(plan.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === me.selectedPlans.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' plan(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all plan(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    // reload the user profile to update max share precision for the session
                    profileState.reload(true);

                    me.refreshAfterDelDirFn();

                    me.spinnerStatus.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.spinnerStatus.active = false;

                });
            });

        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'New Plan',
                action: me.newPlan,
                safeForReadOnly: false
            },
            {
                displayName: 'DELETE SELECTED',
                action: me.deletePlan,
                disabled: true,
                safeForReadOnly: false
            }
        ];

        $scope.$watch("ctrl.selectedPlans", function () {
            me.actionList.forEach(function (item) {
                if (item.displayName === 'DELETE SELECTED') {
                    item.disabled = me.selectedPlans.length === 0;
                }
            });
        });

        // the grid will use this url and tack on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Settings/Plan/Detail/';

        // Data load
        var dataPromise = me.planService.getPlanList();
        me.datasourcePromise = dataPromise;
    }
})();