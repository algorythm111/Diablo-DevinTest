namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddEquityHolderLinkController', [
            "docMgmtSvc",
            "$uibModalInstance",
            "$q",
            "uiAlertsService",
            "validationService",
            (docMgmtSvc, $uibModalInstance, $q, uiAlertsService, validationService) =>
                new DocumentManagementAddEquityHolderDocumentLinkController(docMgmtSvc, $uibModalInstance,  $q, uiAlertsService, validationService)]);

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
                private uiAlertsService: IUiAlertsService,
                private validationService: any) {

                this.actions = {
                    addSelectedEquityholders: this.addSelectedEquityholders.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    participantSelectedRows : [],
                }
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedEquityholders() {
                this.$uibModalInstance.close(this.vm.participantSelectedRows);
            };

        }
    })();
}