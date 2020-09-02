namespace admin.grants {
    (() => {
        "use strict";

        angular.module("admin.grants").controller("adminGrantsPerformanceCashAccrued", [
            "$scope", "grantService", ($scope, grantService) =>
                new PerformanceCashAccruedController($scope, grantService)
        ])
    })();

    class PerformanceCashAccruedController implements ng.IController {

        gridOptions: uiGrid.IGridOptions;

        constructor(
            private $scope: ng.IScope,
            private grantService: IGrantService) {

            this.gridOptions = {
                enableCellEdit: false,
                enableColumnMenus: false,
                columnDefs: [
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("id"),
                        displayName: "Dividend Equivalent ID​",
                        type: "number",
                        cellClass: 'grid-align-center',
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("recordDate"),
                        displayName: "Record Date",
                        type: "date",
                        cellFilter: "date: MM/dd/yyyy",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("paymentDate"),
                        displayName: "Payment Date",
                        type: "date",
                        cellFilter: "date: MM/dd/yyyy",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("vestDate"),
                        displayName: "Vest Date​",
                        type: "date",
                        cellFilter: "date: MM/dd/yyyy",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("targetCash"),
                        displayName: "Target Cash​",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("actualPerformanceFactor"),
                        displayName: "Actual Perf Factor",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("cancelledCash"),
                        displayName: "Cancelled Cash",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("incrementalCash"),
                        displayName: "Incremental Cash",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividendEquivalentCashAccruedDTO>("earnedCash"),
                        displayName: "Earned Cash",
                        type: "number",
                        minWidth: 100
                    }
                ]
            };

            this.setGridData();

            this.$scope.$on("grantDataReady", () => this.setGridData());
        }


        setGridData = (): void => {
            if (this.grantService.grant.dividendEquivalentsCashAccrued) {
                this.gridOptions.data = this.grantService.grant.dividendEquivalentsCashAccrued;
            }
        }
    }
}