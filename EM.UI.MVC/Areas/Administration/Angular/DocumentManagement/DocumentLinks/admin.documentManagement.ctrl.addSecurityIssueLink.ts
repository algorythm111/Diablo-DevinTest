namespace admin.documentManagement {
    (function () {

        class DocumentManagementAddSecurityIssueLinkController implements ng.IController {

            selectedRows: Array<any> = [];

            static readonly $inject = [
                "$uibModalInstance",
                "packageName",
                "packageLinks",
            ];

            constructor(
                private readonly $uibModalInstance: any,
                public readonly packageName: any,
                public readonly packageLinks: any,
            ) {
            }

            public closeModal() {
                this.$uibModalInstance.close();
            }

            public addSelectedSecurityIssues() {
                this.$uibModalInstance.close(this.selectedRows);
            }
        }

        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddSecurityIssueLinkController', DocumentManagementAddSecurityIssueLinkController);

    })();
}