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
                        field: nameof<IDividentEquivalentCashAccruedDTO>("id"),
                        displayName: "Dividend Equivalent ID​",
                        type: "number",
                        cellClass: 'grid-align-center',
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("recordDate"),
                        displayName: "Record Date",
                        type: "date",
                        cellFilter: "date: MM/dd/yyyy",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("paymentDate"),
                        displayName: "Payment Date",
                        type: "date",
                        cellFilter: "date: MM/dd/yyyy",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("vestDate"),
                        displayName: "Vest Date​",
                        type: "date",
                        cellFilter: "date: MM/dd/yyyy",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("targetCash"),
                        displayName: "Target Cash​",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("actualPerformanceFactor"),
                        displayName: "Actual Perf Factor",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("cancelledCash"),
                        displayName: "Cancelled Cash",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("incrementalCash"),
                        displayName: "Incremental Cash",
                        type: "number",
                        minWidth: 100
                    },
                    {
                        field: nameof<IDividentEquivalentCashAccruedDTO>("earnedCash"),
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
            if (this.grantService.grant.dividentEquivalentsCashAccrued) {
                this.gridOptions.data = this.grantService.grant.dividentEquivalentsCashAccrued;
            }
        }
    }
}