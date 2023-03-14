namespace admin.documentManagement {
    class DocumentManagementAddGrantLinkController implements ng.IController {
        public selectedRows: admin.grants.IGrant[] = [];

        static readonly $inject = [
            "$uibModalInstance",
            "uiAlertsService",
            "maxCount"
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

        public addGrants() {
            this.uiAlertsService.clearAlerts();
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller('adminDocMgmtAddGrantLinkController', DocumentManagementAddGrantLinkController);

    })();
}