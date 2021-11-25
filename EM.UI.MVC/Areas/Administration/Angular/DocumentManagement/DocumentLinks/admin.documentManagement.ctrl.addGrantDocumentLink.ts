namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantLinkController', [
            "$uibModalInstance",
            "uiAlertsService",
            "maxCount",
            ($uibModalInstance, uiAlertsService, maxCount) =>
                new DocumentManagementAddGrantLinkController($uibModalInstance, uiAlertsService, maxCount)]);

        class DocumentManagementAddGrantLinkController implements ng.IController {
            vm: {
                grantSelectedRows: admin.grants.IGrant[]
            };
            actions: {
                closeModal: () => void,
                addSelectedGrants: () => void,
            };

            constructor(
                private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
                private uiAlertsService: uic.UiAlertsService,
                private maxCount: number) {

                this.actions = {
                    addSelectedGrants: this.addSelectedGrants.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    grantSelectedRows: [],
                }
            }
            private closeModal() {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedGrants() {
                this.uiAlertsService.clearAlerts();
                if (this.maxCount !== null && this.vm.grantSelectedRows.length > this.maxCount) {
                    this.uiAlertsService.addNewAlert({
                        message: "Can only select " + this.maxCount + " Grant(s)",
                        type: "warning"
                    });
                    return;
                }
                this.$uibModalInstance.close(this.vm.grantSelectedRows);
            };

        }
    })();
}