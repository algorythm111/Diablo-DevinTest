namespace admin.grants {
    (() => {
        "use strict";

        angular.module("admin.grants").controller("adminGrantsPiuRepurchaseEvents", [
            "$scope", "$uibModal", "grantService", "uiAlertsService",
            ($scope, $uibModal, grantService, uiAlertService) => new PiuRepurchaseController($scope, $uibModal, grantService, uiAlertService)
        ])
    })();

    class PiuRepurchaseController implements ng.IController {

        isInitialized: boolean;
        gridOptions: uiGrid.IGridOptions;

        constructor(
            private $scope: ng.IScope,
            private $uibModel: ng.ui.bootstrap.IModalService,
            private grantService: IGrantService,
            private uiAlertService: IUiAlertsService) {

            this.isInitialized = true;
            this.gridOptions = {
                enableCellEdit: false,
                enableColumnMenus: false,
                columnDefs: [
                    {
                        field: nameof<IPiuRepurchaseEventDTO>("transactionType"),
                        displayName: "Event Type",
                        type: "text",
                        minWidth: 250
                    }, {
                        field: nameof<IPiuRepurchaseEventDTO>("repurchaseDate"),
                        displayName: "Repurchase Date",
                        type: "date",
                        cellFilter: "date: 'MM/dd/yyyy'",
                        cellClass: "grid-align-center",
                        minWidth: 250
                    }, {
                        field: nameof<IPiuRepurchaseEventDTO>("scheduledDate"),
                        displayName: "Scheduled Date",
                        type: "date",
                        cellFilter: "date: 'MM/dd/yyyy'",
                        cellClass: "grid-align-center",
                        minWidth: 150
                    }
                ]
            };

            this.setGridData();

            this.$scope.$on("grantDataReady", () => this.setGridData());

            this.isInitialized = true;
        }

        showPiuRepurchaseDetail = (): void => {
            alert("show repurchase details...")
        }

        setGridData = (): void => {
            if (this.grantService.grant.piuRepurchaseEvents) {
                this.gridOptions.data = this.grantService.grant.piuRepurchaseEvents;
            }
        }
    }
}