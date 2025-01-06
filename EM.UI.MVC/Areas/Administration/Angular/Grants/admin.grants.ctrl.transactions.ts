(() => {
    class AdminGrantsTransactionsController {

        // accordion controls
        exerciseSection = { open: true };
        taxEventSection = { open: true };
        securitySection = { open: true };
        dividendSection = { open: true };
        piuRepurchaseSection = { open: true };
        isoddSection = { open: true };
        transferSection = { open: true };
        toggleAllText = "Collapse All";

        static readonly $inject = ["grantService"];

        constructor(public readonly grantService: GrantService) {
        }

        toggleAll() {
            if (this.toggleAllText === "Collapse All") {
                this.exerciseSection.open = false;
                this.taxEventSection.open = false;
                this.securitySection.open = false;
                this.dividendSection.open = false;
                this.piuRepurchaseSection.open = false;
                this.isoddSection.open = false;
                this.transferSection.open = false;
                this.toggleAllText = "Expand All";
            } else {
                this.exerciseSection.open = true;
                this.taxEventSection.open = true;
                this.securitySection.open = true;
                this.dividendSection.open = true;
                this.piuRepurchaseSection.open = true;
                this.isoddSection.open = true;
                this.transferSection.open = true;
                this.toggleAllText = "Collapse All";
            }
        }
    }

    angular.module('admin.grants').controller('adminGrantsTransactionsController', AdminGrantsTransactionsController);

})();