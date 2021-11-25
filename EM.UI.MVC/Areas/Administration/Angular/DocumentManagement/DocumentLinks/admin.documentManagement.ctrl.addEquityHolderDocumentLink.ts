namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddEquityHolderLinkController', [
            "docMgmtSvc",
            "$uibModalInstance",
            "$q",
            "uiAlertsService",
            "validationService",
            "maxCount",
            (docMgmtSvc, $uibModalInstance, $q, uiAlertsService, validationService, maxCount) =>
                new DocumentManagementAddEquityHolderDocumentLinkController(docMgmtSvc, $uibModalInstance, $q, uiAlertsService, validationService, maxCount)]);

        class DocumentManagementAddEquityHolderDocumentLinkController implements ng.IController {
            vm: {
                participantSelectedRows: []
            };
            actions: {
                closeModal: () => void,
                addSelectedEquityholders: () => void,
            };

            constructor(
                private docMgmtSvc: IDocumentManagementService,
                private $uibModalInstance: any,
                private $q: ng.IQService,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: any,
                private maxCount: number) {

                this.actions = {
                    addSelectedEquityholders: this.addSelectedEquityholders.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    participantSelectedRows: [],
                }
            }
            private closeModal() {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedEquityholders() {
                this.uiAlertsService.clearAlerts();
                if (this.maxCount !== null && this.vm.participantSelectedRows.length > this.maxCount) {
                    this.uiAlertsService.addNewAlert({
                        message: "Can only select " + this.maxCount + " Participant(s)",
                        type: "warning"
                    });
                    return;
                }
                this.$uibModalInstance.close(this.vm.participantSelectedRows);
            };

        }
    })();
}