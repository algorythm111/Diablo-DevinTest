namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantPackageCodeLinkController', [
            "$uibModalInstance",
            "docMgmtSvc",
            "settings.utilities.lookups.services.lookupService",
            "$q",
            ($uibModalInstance, docMgmtSvc, lookupSvc, $q) =>
                new DocumentManagementAddGrantPackageCodeController($uibModalInstance, docMgmtSvc, lookupSvc, $q)]);

        class DocumentManagementAddGrantPackageCodeController implements ng.IController {
            vm: {
                selectedRows: any,
                grantPackageCodes: settings.utilities.lookups.services.ILookupValueDto[],
                gridOptions: selectorDirectives.IGridOptions
            };
            actions: {
                closeModal: () => void,
                addSelectedGrantPacakgeCodes: () => void,
            };

            constructor(
                private $uibModalInstance: any,
                private docMgmtSvc: IDocumentManagementService,
                private lookupSvc: settings.utilities.lookups.services.ILookupService,
                private $q: ng.IQService) {

                this.actions = {
                    addSelectedGrantPacakgeCodes: this.addSelectedGrantPacakgeCodes.bind(this),
                    closeModal: this.closeModal.bind(this),
                };
                this.vm = {
                    selectedRows: [],
                    grantPackageCodes: [],
                    gridOptions: {
                        columnDefs: [
                            { field: 'value', displayName: 'GRANT PACKAGE CODE', enableColumnMenu: false },
                            { field: 'description', displayName: 'GRANT PACKAGE CODE DESCRIPTION', enableColumnMenu: false }
                          ],
                    },
                }
                var grantPackageCodePromise = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode)
                    .then(results => this.vm.gridOptions.data  = results.data.lookupValues);
                this.$q.all([grantPackageCodePromise]);
                //this.vm.gridOptions.data = this.vm.grantPackageCodes;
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