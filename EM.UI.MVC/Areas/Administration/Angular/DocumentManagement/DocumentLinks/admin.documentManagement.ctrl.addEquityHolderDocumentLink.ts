namespace admin.documentManagement {
    class DocumentManagementAddEquityHolderDocumentLinkController implements ng.IController {
        public selectedRows: [];

        static readonly $inject = [
            "$uibModalInstance",
            "uiAlertsService",
            "maxCount",
        ];

        constructor(
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private uiAlertsService: uic.UiAlertsService,
            public maxCount: number
        ) { }

        public closeModal() {
            this.uiAlertsService.clearAlerts();
            this.$uibModalInstance.close();
        }

        public addEquityHolders() {
            this.uiAlertsService.clearAlerts();
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddEquityHolderLinkController', DocumentManagementAddEquityHolderDocumentLinkController);

    })();
}