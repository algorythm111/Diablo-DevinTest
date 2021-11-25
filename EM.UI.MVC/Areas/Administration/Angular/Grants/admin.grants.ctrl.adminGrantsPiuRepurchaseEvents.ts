namespace admin.grants {
    (() => {
        "use strict";

        angular.module("admin.grants").controller("adminGrantsPiuRepurchaseEvents", [
            "$scope", "$q", "$localStorage", "$window", "$confirm", "grantService", "uiAlertsService",
            ($scope, $q, $localStorage, $window, $confirm, grantService, uiAlertService) =>
                new PiuRepurchaseController($scope, $q, $localStorage, $window, $confirm, grantService, uiAlertService)
        ])
    })();

    class PiuRepurchaseController implements ng.IController {

        isInitialized: boolean;
        gridOptions: uiGrid.IGridOptions;
        selectedRepurchaseEvents: IPiuRepurchaseEventDTO[];
        safeForReadOnly: boolean;

        constructor(
            private $scope: ng.IScope,
            private $q: ng.IQService,
            private $localStorage: { userProfileLocal: any },
            private $window: ng.IWindowService,
            private $confirm: IConfirmFactory,
            private grantService: IGrantService,
            private uiAlertService: uic.UiAlertsService) {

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
                        minWidth: 150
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

        showPiuRepurchaseDetail = (rowItem: IPiuRepurchaseEventDTO): void => {
            const url = `/em/Administration/Transactions/Index#/Transactions/TransactionDetails/${rowItem.id}/PiuRepurchaseEvent`;
            this.$window.open(url, "_self");
        }

        setGridData = (): void => {
            if (this.grantService.grant.piuRepurchaseEvents) {
                this.gridOptions.data = this.grantService.grant.piuRepurchaseEvents;
            }
        }

        deleteRepurchaseEvents = (): void => {
            this.uiAlertService.clearAlerts();

            this.$confirm({ text: "Deleting repurchase event(s). Continue?" }, { size: "sm" })
                .then(() => {
                    this.isInitialized = false;

                    let promises = this.selectedRepurchaseEvents.map(ev => this.grantService.deletePiuRepurchase(ev.id));
                    return this.$q.all(promises);
                })
                .then(results => {
                    let successCount = results.filter(r => r.successful === true).length;

                    if (successCount == this.selectedRepurchaseEvents.length) {
                        this.uiAlertService.addNewAlert({
                            type: "success",
                            message: "Deleted all selected repurchase events."
                        });
                    } else {
                        this.uiAlertService.addNewAlert({
                            type: "warning",
                            message: "Unable to delete all selected repurchase events."
                        });
                    }

                    this.grantService.isInitialized.initialized = false;
                    this.selectedRepurchaseEvents = [];
                    this.$scope.$emit("finishUpdatingInGrantsIndependentTab", true);
                })
                .finally(() => {
                    this.isInitialized = true;
                });
        }
    }
}