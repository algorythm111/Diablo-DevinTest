namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module('admin.documentManagement.selectorDirectives').directive('securityIssueSelectorList', [() => {
            return {
                restrict: "E",
                scope: {
                    selectedRows: "=",
                    onAddSelected: "&",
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


        interface ISecurityIssueSelectorListDirectiveScope extends ng.IScope {
            onAddSelected: () => void,
            selectedRows: admin.Transactions.ISecurityIssue[],
            excludedIds: Array<number>,
        }

        class SecurityIssueSelectorListDirective implements ng.IController {

            vm: {
                columnDefs: uic.types.IListPageColumnDefinition[],
                actionList: uic.types.ICallbackAction[],
                serverFilters: any,
                dataPager: any;
            }

            actions: {
                getDataPager: () => void,
                dataTransformer: () => void,
                addSelectedSecurityIssues: () => void
            }

            constructor(
                private $scope: ISecurityIssueSelectorListDirectiveScope,
                $localStorage: LocalStorageService,
                private $q: ng.IQService,
                private directiveService: DirectiveService
            ) {

                let formatShareNumber = 'formatNumberLocale:' + $localStorage.userProfileLocal.sharePrecision;

                this.actions = {
                    getDataPager: this.getDataPager.bind(this),
                    dataTransformer: this.dataTransformer.bind(this),
                    addSelectedSecurityIssues: this.addSelectedSecurityIssues.bind(this),
                }

                this.vm = {
                    columnDefs:
                        [
                            { field: "registeredOwner.displayName", displayName: "NAME", visible: true },
                            { field: "registeredOwner.equityHolderCode", displayName: "PARTICIPANT ID", visible: true },
                            { field: "certificateNumber", displayName: "CERTIFICATE NUMBER", visible: true },
                            { field: "issueType", displayName: "ISSUE TYPE", filter: { type: "select" }, visible: true },
                            { field: "issueDate", displayName: "ISSUE DATE", cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: true },
                            { field: "sharePrice", displayName: "ISSUE PRICE", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', visible: true },
                            { field: "sharesIssued", displayName: "SHARES ISSUED", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: formatShareNumber },
                            { field: "security.displaySecurityName", displayName: "SECURITY", visible: true },
                            { field: "issueStatus", displayName: "STATUS", filter: { type: "select" }, visible: true }
                        ],
                    actionList: [
                        {
                            displayName: "Add Selected",
                            action: this.actions.addSelectedSecurityIssues,
                            disabled: () => !this.$scope.selectedRows?.length,
                        }],
                    serverFilters: null,
                    dataPager: null
                };

                var fixedIssueTypes = ['Stock Sale', 'Option Exercise', 'Warrant Exercise', 'Option Repurchase', 'SAR Exercise', 'Restricted Stock', 'Purchase', 'Dividend', 'Transferred Shares'];
                var fixedStatuses = ["Active", "Cancelled", "Repurchased", "Transferred", "Split"];
                var defer = $q.defer();
                var filterOptionsObj = [];
                var filter1 = { id: 'issueType', value: fixedIssueTypes };
                var statusFilters = { id: "issueStatus", value: fixedStatuses };
                filterOptionsObj.push(filter1, statusFilters);
                defer.resolve(filterOptionsObj);
                this.vm.serverFilters = defer.promise;
                this.vm.dataPager = this.actions.getDataPager();
            }

            private getDataPager() {
                return (pageSize, pageNum, asOfDate, filters, sort) => {
                    filters = filters || {};
                    filters["security.generatedStockCertLink"] = ["Y"];
                    var promise = this.directiveService.getSecurityTransactionsList(pageSize, pageNum, filters, sort);
                    return promise;
                }
            }

            private addSelectedSecurityIssues() {
                this.$scope.onAddSelected();
            };

            private dataTransformer(origData) {
                var newData = [];
                origData.forEach(row => {
                    if (row.issueType === "Purchase") {
                        row.certificateNumber = "Treasury";
                    } else if (row.security.certificatePrefix) {
                        row.certificateNumber = row.security.certificatePrefix + (angular.isDefined(row.certificateNumber) ? row.certificateNumber : "");
                    }
                    if (this.$scope.excludedIds?.indexOf(row.id) >= 0) {
                        row.isCheckboxRemoved = true;
                    }
                    newData.push(row);
                });
                return newData;
            }
        }

    })();
}