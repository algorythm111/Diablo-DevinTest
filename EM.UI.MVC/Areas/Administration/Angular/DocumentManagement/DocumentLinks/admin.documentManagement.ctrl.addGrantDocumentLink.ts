namespace admin.documentManagement {
    class DocumentManagementAddGrantLinkController implements ng.IController {
        public selectedRows: admin.grants.IGrant[] = [];
        public excludedIds: Array<number>;

        static readonly $inject = [
            "$uibModalInstance",
            "maxCount",
            "packageLinks"
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            public readonly maxCount: number,
            private readonly packageLinks: Array<any>,
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);
        }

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