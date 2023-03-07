namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module('admin.documentManagement.selectorDirectives').directive('planSelectorList', [() => {
            return {
                restrict: "E",
                scope: {
                    selectedRows: "=",
                    onAddSelected: "&",
                    excludedIds: "=?"
                },
                templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/SelectorDirectives/admin.documentManagement.dir.plansList.html",
                controller: [
                    "$scope",
                    "uiGridConstants",
                    "$q",
                    "$sessionStorage",
                    "$localStorage",
                    "admin.documentManagement.selectorDirectives.directiveService",
                    PlanSelectorListDirective],
                controllerAs: 'ctrl',
            };
        }]);

        interface IPlansSelectorListDirectiveScope extends ng.IScope {
            onAddSelected: () => void,
            selectedRows: settings.plans.IPlan[],
            excludedIds: Array<number>,
            dataTransformer: any,
        }

        class PlanSelectorListDirective implements ng.IController {
            vm: {
                columnDefs: uic.types.IListPageColumnDefinition[],
                actionList: uic.types.ICallbackAction[],
                dataPromise: any;
            }

            constructor(
                private $scope: IPlansSelectorListDirectiveScope,
                private uiGridConstants: any,
                private $q: ng.IQService,
                private $sessionStorage: any,
                private $localStorage: any,
                private directiveService: DirectiveService
            ) {
                this.$scope.dataTransformer = this.dataTransformer.bind(this);

                this.vm = {
                    columnDefs:
                        [
                            { field: 'planName', displayName: 'PLAN NAME', visible: true },
                            { field: 'sequenceNumber', displayName: 'ID #', type: 'number', visible: true },
                            { field: 'security.securityName', displayName: 'SECURITY NAME', visible: true, filter: { type: 'select' } },
                            { field: 'effectiveDate', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', displayName: 'EFFECTIVE DATE', visible: true, filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { field: 'currentReserveShares', displayName: 'CURRENT RESERVE SHARES', type: 'number', visible: false, filterCellFiltered: false, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },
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
                            { field: 'sharePrecision', displayName: 'SHARE PRECISION', visible: false }
                        ],
                    actionList: [
                        {
                            displayName: "Add Selected",
                            action: this.addSelectedGrants.bind(this),
                            disabled: () => !this.$scope.selectedRows?.length,
                        }
                    ],
                    dataPromise: directiveService.getPlanList(),
                };
            }

            private dataTransformer(origData) {
                var newData = [];
                origData.forEach(item => {
                    // modify data here
                    if (this.$scope.excludedIds?.indexOf(item.id) >= 0) {
                        item.isCheckboxRemoved = true;
                    }

                    newData.push(item);
                });
                return newData;
            }

            private addSelectedGrants() {
                this.$scope.onAddSelected();
            }
        }
    })();
}