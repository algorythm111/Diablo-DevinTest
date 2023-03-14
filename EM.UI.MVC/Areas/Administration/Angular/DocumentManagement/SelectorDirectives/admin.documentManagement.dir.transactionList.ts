namespace admin.documentManagement.selectorDirectives {
    (function () {
        angular.module('admin.documentManagement.selectorDirectives').directive('transactionSelectorList', [
            () => {
                return {
                    restrict: "E",
                    scope: {
                        selectedRows: "=",
                        onAddSelected: "&",
                        rowselectionlimit: "=?"
                    },
                    templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/SelectorDirectives/admin.documentManagement.dir.transactionList.html",
                    controller: [
                        "$scope",
                        "$localStorage",
                        "admin.documentManagement.selectorDirectives.directiveService",
                        ($scope, $localStorage, directiveService) => new TransactionSelectorListDirective($scope, $localStorage, directiveService)
                    ],
                    controllerAs: 'ctrl'
                }
            }
        ])

        interface TransactionSelectorListDirectiveScope extends ng.IScope {
            onAddSelected: () => void,
            selectedRows: admin.Transactions.ITransactionEvent[],
        }

        class TransactionSelectorListDirective implements ng.IController {
            vm: {
                listVm: Pick<uic.types.IListPageViewModel<admin.Transactions.ITransactionEvent>, 'actionlist' | 'columndefs' | 'datapager'>
            };

            constructor(
                $scope: TransactionSelectorListDirectiveScope,
                $localStorage: LocalStorageService,
                directiveService: DirectiveService
            ) {
                let formatShareNumber = 'formatNumberLocale:' + $localStorage.userProfileLocal.sharePrecision;
                this.vm = {
                    listVm: {
                        actionlist: [
                            {
                                displayName: "Add Selected",
                                action: () => $scope.onAddSelected(),
                                disabled: () => !$scope.selectedRows?.length
                            }
                        ],
                        columndefs: [
                            { field: nameOfChain($scope).prop('selectedRows').prop(0).prop('equityHolder').chain('displayName').name, displayName: 'NAME', visible: true },
                            { field: nameOfChain($scope).prop('selectedRows').prop(0).prop('equityHolder').chain('equityHolderCode').name, displayName: 'PARTICIPANT ID', visible: true },
                            { field: nameOfChain($scope).prop('selectedRows').prop(0).prop('grantNumber').name, displayName: 'GRANT NUMBER', visible: true },
                            { field: nameOfChain($scope).prop('selectedRows').prop(0).prop('awardType').name, displayName: 'GRANT TYPE', filter: { type: 'select' }, visible: true },
                            {
                                field: nameOfChain($scope).prop('selectedRows').prop(0).prop('grantDate').name, displayName: 'GRANT DATE', type: 'date', cellFilter: 'date:"MM/dd/yyyy"',
                                filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                            {
                                field: nameOfChain($scope).prop('selectedRows').prop(0).prop('sharesGranted').name, displayName: 'SHARES GRANTED', cellFilter: formatShareNumber,
                                cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true
                            },
                            { field: nameOfChain($scope).prop('selectedRows').prop(0).prop('transactionType').name, minWidth: 200, displayName: 'EVENT TYPE', filter: { type: 'select' }, visible: true },
                            { field: nameOfChain($scope).prop('selectedRows').prop(0).prop('exerciseStatus').name, displayName: 'EVENT STATUS', filter: { type: 'select' }, visible: true },
                            {
                                field: nameOfChain($scope).prop('selectedRows').prop(0).prop('eventDate').name, displayName: 'EVENT DATE', cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true,
                                visible: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                            {
                                field: nameOfChain($scope).prop('selectedRows').prop(0).prop('eventShares').name, displayName: 'EVENT SHARES', cellFilter: formatShareNumber,
                                cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', visible: true
                            },
                        ],
                        datapager: (pageSize, pageNum, asOfDate, filters, sort) => directiveService.getTransactionEvents(pageSize, pageNum, asOfDate, filters, sort)
                    }
                }
            }
        }
    })();
}