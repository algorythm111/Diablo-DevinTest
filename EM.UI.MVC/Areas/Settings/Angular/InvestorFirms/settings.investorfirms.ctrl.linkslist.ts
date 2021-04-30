namespace Settings.InvestorFirms {
    class InvestorFirmsLinksListController implements ng.IController {
        public static readonly $inject = ["$q", "investorFirmsService"];

        public readonly columnDefinitions: ListPageColumnDefinition[] = [
            { displayName: "ID", field: "id", visible: false },
            { displayName: "INVESTOR FIRM NAME", field: "investorFirmName", visible: true },
            { displayName: "LINK STATUS", field: "status", visible: true },
            { displayName: "CREATED BY", field: "linkCreatedBy", visible: true },
            { displayName: "LAST MODIFIED BY", field: "linkModifiedBy", visible: true },
            { displayName: "LAST MODIFIED", field: "linkModified", visible: true }
        ];
        public readonly pageName = "Investor Firm Links";
        public readonly spinnerStatus = {
            active: false
        };

        constructor(private readonly $q: angular.IQService,
            private readonly investorFirmsService: InvestorFirmsService) {
            this.initialize();
        }

        public get investorFirmLinks(): InvestorFirmLinksDto[] {
            return this.investorFirmsService.investorFirmLinks;
        }

        private async initialize(): Promise<void> {
            console.log("InvestorFirmsLinksListController.initialize");

            this.spinnerStatus.active = true;

            try {
                await this.investorFirmsService.getInvestorFirmLinks();
            } catch (error) {
                // TODO
                console.error(error);
            } finally {
                this.spinnerStatus.active = false;
            }
        }
    }

    InvestorFirms.Module.controller("investorFirmsLinksListController", InvestorFirmsLinksListController);
}
