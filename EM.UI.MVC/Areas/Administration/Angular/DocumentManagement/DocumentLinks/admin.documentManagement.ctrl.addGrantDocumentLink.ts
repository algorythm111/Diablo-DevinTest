namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantLinkController', [
            "$uibModalInstance",
            ( $uibModalInstance) =>
                new DocumentManagementAddGrantLinkController( $uibModalInstance)]);

        class DocumentManagementAddGrantLinkController implements ng.IController {
            vm: {
                grantSelectedRows: admin.grants.IGrant[]
            };
            actions: {
                closeModal: () => void,
                addSelectedGrants: () => void,
            };

            constructor(
                private $uibModalInstance: any) {

                this.actions = {
                    addSelectedGrants: this.addSelectedGrants.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    grantSelectedRows: [],
                }
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedGrants() {
                this.$uibModalInstance.close(this.vm.grantSelectedRows);
            };

        }
    })();
}