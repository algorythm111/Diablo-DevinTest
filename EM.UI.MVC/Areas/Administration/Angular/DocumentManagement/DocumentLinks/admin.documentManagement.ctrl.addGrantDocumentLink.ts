namespace admin.documentManagement {
    class DocumentManagementAddGrantLinkController implements ng.IController {
        public selectedRows: admin.grants.IGrant[] = [];

        static readonly $inject = [
            "$uibModalInstance",
            "maxCount"
        ];

        constructor(
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            public maxCount: number
        ) { }

        public closeModal() {
            this.$uibModalInstance.close();
        }

        public addGrants() {
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddGrantLinkController', DocumentManagementAddGrantLinkController);

    })();
}