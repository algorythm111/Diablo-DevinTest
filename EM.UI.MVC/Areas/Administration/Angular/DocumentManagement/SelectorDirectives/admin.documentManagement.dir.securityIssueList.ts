namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module('admin.documentManagement.selectorDirectives').directive('securityIssueSelectorList', [() => {
            return {
                restrict: "E",
                scope: {
                    selectedRows: "=",
                    onAddSelected: "&"
                },
                templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/SelectorDirectives/admin.documentManagement.dir.securityIssueList.html",
                controller: [
                    "$scope",
                    "$q",
                    "admin.documentManagement.selectorDirectives.directiveService",
                    ($scope, $q, directiveService) =>
                        new SecurityIssueSelectorListDirective($scope, $q, directiveService)],
                controllerAs: 'ctrl',
            };
        }]);


        interface ISecurityIssueSelectorListDirectiveScope extends ng.IScope {
            onAddSelected: () => void,
            selectedRows: admin.Transactions.ISecurityIssue[],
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
                addSelectedSecurityIssues: () => void,
                formatShareNumber: () => any

            }

            constructor(
                private $scope: ISecurityIssueSelectorListDirectiveScope,
                private $q: ng.IQService,
                private directiveService: IDirectiveService) {

                this.actions = {
                    getDataPager: this.getDataPager.bind(this),
                    dataTransformer: this.dataTransformer.bind(this),
                    addSelectedSecurityIssues: this.addSelectedSecurityIssues.bind(this),
                    formatShareNumber: this.formatShareNumber.bind(this)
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
                            { field: "sharesIssued", displayName: "SHARES ISSUED", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true, cellFilter: this.actions.formatShareNumber() },
                            { field: "security.displaySecurityName", displayName: "SECURITY", visible: true },
                            { field: "issueStatus", displayName: "STATUS", filter: { type: "select" }, visible: true },
                            { field: "certificateLocation", displayName: "CERTIFICATE LOCATION", visible: true }
                        ],
                    actionList: [
                        {
                            displayName: "Add Selected",
                            action: this.actions.addSelectedSecurityIssues,
                            disabled: false,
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
                    var promise = this.directiveService.getSecurityTransactionsList(pageSize, pageNum, filters, sort);
                    return promise;
                }
            }

            private addSelectedSecurityIssues() {
                this.$scope.onAddSelected();
            };

            private formatShareNumber() {
                //return 'formatNumberLocale:' + vm.sharePrecision;
                return 'formatNumberLocale:' + 0;
            }

            private dataTransformer(origData) {
                var newData = [];
                origData.forEach(function (row) {
                    if (row.issueType === "Purchase") {
                        row.certificateNumber = "Treasury";
                    } else if (row.security.certificatePrefix) {
                        row.certificateNumber = row.security.certificatePrefix + (angular.isDefined(row.certificateNumber) ? row.certificateNumber : "");
                    }
                    newData.push(row);
                });
                return newData;
            }
        }

    })();
}