namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantPackageCodeLinkController', [
            "$uibModalInstance",
            "settings.utilities.lookups.services.lookupService",
            "$q",
            ($uibModalInstance, lookupSvc, $q) =>
                new DocumentManagementAddGrantPackageCodeController($uibModalInstance, lookupSvc, $q)]);

        class DocumentManagementAddGrantPackageCodeController implements ng.IController {
            vm: {
                selectedRows: any,
                gridOptions: selectorDirectives.IGridOptions,
                spinner: boolean
            };
            actions: {
                closeModal: () => void,
                addSelectedGrantPacakgeCodes: () => void,
            };

            constructor(
                private $uibModalInstance: any,
                private lookupSvc: settings.utilities.lookups.services.ILookupService,
                private $q: ng.IQService) {

                this.actions = {
                    addSelectedGrantPacakgeCodes: this.addSelectedGrantPacakgeCodes.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    selectedRows: [],
                    gridOptions: {
                        columnDefs: [
                            { field: 'value', displayName: 'GRANT PACKAGE CODE', enableColumnMenu: false },
                            { field: 'description', displayName: 'GRANT PACKAGE CODE DESCRIPTION', enableColumnMenu: false }
                          ],
                    },
                    spinner: true
                }
                var grantPackageCodePromise = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode)
                    .then(results => this.vm.gridOptions.data = results.data.lookupValues);
                this.$q.all([grantPackageCodePromise])
                    .finally(() => this.vm.spinner = false);
            }
            private closeModal() {
                this.$uibModalInstance.close();
            }

            private addSelectedGrantPacakgeCodes() {
                this.$uibModalInstance.close(this.vm.selectedRows);
            };

        }
    })();
}