namespace admin.grants {
    (() => {
        "use strict";

        angular.module("admin.grants").controller("adminGrantsPiuRepurchaseEvents", [
            "$scope", "$uibModal", "$localStorage", "grantService", "uiAlertsService",
            ($scope, $uibModal, $localStorage, grantService, uiAlertService) => new PiuRepurchaseController($scope, $uibModal, $localStorage, grantService, uiAlertService)
        ])
    })();

    class PiuRepurchaseController implements ng.IController {

        isInitialized: boolean;
        gridOptions: uiGrid.IGridOptions;
        selectedRepurchaseEvents: IPiuRepurchaseEventDTO[];
        safeForReadOnly: boolean;

        constructor(
            private $scope: ng.IScope,
            private $uibModel: ng.ui.bootstrap.IModalService,
            private $localStorage: { userProfileLocal: any },
            private grantService: IGrantService,
            private uiAlertService: IUiAlertsService) {

            this.isInitialized = false;
            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
            this.selectedRepurchaseEvents = [];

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
                    }, {
                        field: nameof<IPiuRepurchaseEventDTO>("sharesRepurchased"),
                        displayName: "Shares Repurchased",
                        type: "number",
                        cellFilter: this.grantService.formatShareNumber(),
                        cellClass: "grid-align-number-right",
                        minWidth: 100
                    }, {
                        field: `${nameof<IPiuRepurchaseEventDTO>("restrictedAward")}.${nameof<IRestrictedAwardDto>("grantPrice")}`,
                        displayName: "Grant Price",
                        type: "number",
                        cellFilter: "customCurrency",
                        cellClass: "grid-align-number-right",
                        minWidth: 100
                    }, {
                        field: nameof<IPiuRepurchaseEventDTO>("repurchasePrice"),
                        displayName: "Repurchase Price",
                        type: "number",
                        cellFilter: "customCurrency",
                        cellClass: "grid-align-number-right",
                        minWidth: 100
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

        deleteRepurchaseEvents = (): void => {
            alert("deleting " + this.selectedRepurchaseEvents.length + " events");
        }
    }
}