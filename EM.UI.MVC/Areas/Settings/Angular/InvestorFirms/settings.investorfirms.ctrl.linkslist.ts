namespace Settings.InvestorFirms {
    class InvestorFirmsLinksListController {
        public static readonly $inject = ["investorFirmsService", "uiAlertsService", "uiGridConstants"];

        public readonly actionList = [];
        public readonly columnDefinitions: uiGrid.IColumnDef[];
        public readonly dataSourcePromise: ng.IPromise<void | InvestorFirmLinksDto[]>;
        public readonly pageName = "Investor Firm Links";

        constructor(investorFirmsService: InvestorFirmsService, uiAlertsService: uic.UiAlertsService,
            uiGridConstants: uiGrid.IUiGridConstants) {
            this.columnDefinitions = this.createColumnDefinitions(uiGridConstants);
            this.dataSourcePromise = investorFirmsService.getInvestorFirmLinks()
                .catch((error: any) => {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                });
        }

        private createColumnDefinitions(constants: uiGrid.IUiGridConstants): uiGrid.IColumnDef[] {
            return [
                {
                    displayName: "INVESTOR FIRM NAME",
                    field: "investorFirmName",
                    name: "investorFirmName",
                    type: "string",
                    visible: true
                },
                {
                    displayName: "INVESTOR COMPANY NAME",
                    field: "investorCompanyName",
                    name: "investorCompanyName",
                    type: "string",
                    visible: true
                },
                {
                    displayName: "LINK STATUS",
                    field: "status",
                    name: "status",
                    sort: { direction: constants.ASC, priority: 0 },
                    type: "string",
                    visible: true
                },
                {
                    displayName: "CREATED BY",
                    field: "linkCreatedBy",
                    name: "linkCreatedBy",
                    type: "string",
                    visible: true
                },
                {
                    cellClass: "grid-align-center",
                    cellFilter: "date: 'MM/dd/yyyy'",
                    displayName: "CREATED",
                    field: "linkCreated",
                    headerCellClass: "grid-align-center",
                    name: "linkCreated",
                    type: "date",
                    visible: true
                },
                {
                    displayName: "LAST MODIFIED BY",
                    field: "linkModifiedBy",
                    name: "linkModifiedBy",
                    type: "string",
                    visible: true
                },
                {
                    cellClass: "grid-align-center",
                    cellFilter: "date: 'MM/dd/yyyy'",
                    displayName: "LAST MODIFIED",
                    field: "linkModified",
                    headerCellClass: "grid-align-center",
                    name: "linkModified",
                    type: "date",
                    visible: true
                }
            ];
        }
    }

    InvestorFirms.Module.controller("investorFirmsLinksListController", InvestorFirmsLinksListController);
}
