namespace admin.documentManagement {
    class DocumentManagementAddEquityHolderDocumentLinkController implements ng.IController {
        public selectedRows: [];

        static readonly $inject = [
            "$uibModalInstance",
            "maxCount",
        ];

        constructor(
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            public maxCount: number
        ) { }

        public closeModal() {
            this.$uibModalInstance.close();
        }

        public addEquityHolders() {
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddEquityHolderLinkController', DocumentManagementAddEquityHolderDocumentLinkController);

    })();
}