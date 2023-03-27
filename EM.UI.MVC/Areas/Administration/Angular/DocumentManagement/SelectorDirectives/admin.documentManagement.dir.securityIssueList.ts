namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module('admin.documentManagement.selectorDirectives')
            .directive('securityIssueSelectorList', [() => {
                return {
                    restrict: "E",
                    scope: {
                        selectedRows: "=",
                        onAddSelected: "&",
                        packageName: "=?",
                        packageLinks: "=?",
                        excludedIds: "=?",
                    },
                    templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/SelectorDirectives/admin.documentManagement.dir.securityIssueList.html",
                    controller: [
                        "$scope",
                        "$localStorage",
                        "$q",
                        "admin.documentManagement.selectorDirectives.directiveService",
                        SecurityIssueSelectorListDirective],
                    controllerAs: 'ctrl',
                };
            }]);

        class SecurityIssueSelectorListDirective implements ng.IController {

            columnDefs: uic.types.IListPageColumnDefinition[];
            actionList: uic.types.ICallbackAction[];

            constructor(
                private readonly $scope: any,
                readonly $localStorage: LocalStorageService,
                readonly $q: ng.IQService,
                private readonly directiveService: DirectiveService,
            ) {
                this.$scope.dataPager = this.dataPager.bind(this);

                const formatShareNumber = 'formatNumberLocale:' + $localStorage.userProfileLocal.sharePrecision;
                this.columnDefs =
                    [
                        { field: "registeredOwner.displayName", displayName: "NAME", visible: true },
                        { field: "registeredOwner.equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                        { field: "certificateNumber", displayName: "CERTIFICATE NUMBER", visible: true },
                        { field: "issueType", displayName: "ISSUE TYPE", filter: { type: "select" }, visible: true },
                        { field: "issueDate", displayName: "ISSUE DATE", cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: true },
                        { field: "sharePrice", displayName: "ISSUE PRICE", type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', visible: true },
                        { field: "sharesIssued", displayName: "SHARES ISSUED", type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: formatShareNumber },
                        { field: "security.displaySecurityName", displayName: "SECURITY", visible: true },
                        { field: "issueStatus", displayName: "STATUS", filter: { type: "select" }, visible: true },
                        {
                            field: "packageName",
                            displayName: "Linked To Package",
                            cellTemplate: '<div class="ui-grid-cell-contents"><a ng-if="!row.entity.isLinkedToThisPackage" ng-href="/em/Administration/DocumentManagement/DocumentPackageDetails/{{row.entity.packageId}}">{{COL_FIELD}}</a><span ng-if="row.entity.isLinkedToThisPackage">{{COL_FIELD}}</span></div>',
                            visible: true,
                        }
                    ];

                this.actionList = [
                    {
                        displayName: "Add Selected",
                        action: this.$scope.onAddSelected.bind(this),
                        disabled: () => !this.$scope.selectedRows?.length,
                    }];

                const fixedIssueTypes = ['Stock Sale', 'Option Exercise', 'Warrant Exercise', 'Option Repurchase', 'SAR Exercise', 'Restricted Stock', 'Purchase', 'Dividend', 'Transferred Shares'];
                const fixedStatuses = ["Active", "Cancelled", "Repurchased", "Transferred", "Split"];

                const defer = $q.defer();
                defer.resolve([
                    { id: 'issueType', value: fixedIssueTypes },
                    { id: "issueStatus", value: fixedStatuses }
                ]);
                this.$scope.serverFilters = defer.promise;
            }

            private dataPager(pageSize: number, pageNum: number, asOfDate: Date, filters: uic.types.IFilters, sort: uic.types.ISort) {
                return this.directiveService.getSecurityTransactions(pageSize, pageNum, filters, sort)
                    .then(results => {
                        results.data.forEach(x => {
                            x.isLinkedToThisPackage = !x.packageId && !!this.$scope.packageLinks?.some(y => y.entityId === x.id);
                            x.isCheckboxRemoved = !!x.packageId || x.isLinkedToThisPackage;
                            if (x.isLinkedToThisPackage) {
                                x.packageName = this.$scope.packageName ? `${this.$scope.packageName} (this package)` : '(this package)';
                            }
                        });
                        return results;
                    });
            }
        }

    })();
}