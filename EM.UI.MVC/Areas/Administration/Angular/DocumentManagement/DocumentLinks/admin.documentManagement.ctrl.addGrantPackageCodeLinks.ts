namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantPackageCodeLinkController', [
            "$uibModalInstance",
            "settings.utilities.lookups.services.lookupService",
            "$q",
            "docMgmtSvc",
            "uiAlertsService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "packageId",
            "packageType",
            ($uibModalInstance, lookupSvc, $q, docMgmtSvc, uiAlertsService, enumDetailLookup, packageId, packageType) =>
                new DocumentManagementAddGrantPackageCodeController($uibModalInstance, lookupSvc, $q, docMgmtSvc, uiAlertsService, enumDetailLookup, packageId, packageType)]);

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
                private $q: ng.IQService,
                private docMgmtSvc: IDocumentManagementService,
                private uiAlertsService: IUiAlertsService,
                private enumDetailLookup: admin.documentManagement.documentPackages.IEnumDetailsProvider,
                private packageId: number,
                private packageType: string) {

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

                if (this.packageId == null) {
                    this.packageId = 0;
                }

                var grantPackageCodePromise = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode)
                    .then(results => this.vm.gridOptions.data = results.data.lookupValues);
                this.$q.all([grantPackageCodePromise])
                    .finally(() => this.vm.spinner = false);
            }
            private closeModal() {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedGrantPacakgeCodes() {
                if (this.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement || this.packageType === admin.documentManagement.documentPackages.PackageType.GrantAcceptance) {
                    // This will convert package type to backend enum value 
                    let packageTypeInt = this.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement ? 2 : 3;
                    this.docMgmtSvc.validateLinkedGrantPackageCodes(this.packageId, packageTypeInt, this.vm.selectedRows)
                        .then(result => {
                            this.uiAlertsService.clearAlerts();                       
                            if (result.data.length === 0) {
                                this.$uibModalInstance.close(this.vm.selectedRows);
                            }else {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "The following Grant Package Code(s) are already linked to an existing " + this.enumDetailLookup.PackageTypeLookup[this.packageType].description + ": " + result.data.join(', ')
                                });
                            }
                        })
                        .catch(error => {
                            this.uiAlertsService.createErrorAlert("Error validating grant package codes link(s)");
                        });
                } else {
                    this.$uibModalInstance.close(this.vm.selectedRows);
                }
            };

        }
    })();
}