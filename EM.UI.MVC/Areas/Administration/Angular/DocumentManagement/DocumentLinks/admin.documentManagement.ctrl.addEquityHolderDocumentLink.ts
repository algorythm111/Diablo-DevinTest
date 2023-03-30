namespace admin.documentManagement {
    class DocumentManagementAddEquityHolderDocumentLinkController implements ng.IController {
        public selectedRows: [];
        excludedIds: Array<number>;

        static readonly $inject = [
            "$uibModalInstance",
            "maxCount",
            "packageLinks",
        ];

        constructor(
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            public maxCount: number,
            private readonly packageLinks: Array<any>
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);
        }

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