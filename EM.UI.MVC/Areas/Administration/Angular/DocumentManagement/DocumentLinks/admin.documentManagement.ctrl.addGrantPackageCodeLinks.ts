namespace admin.documentManagement {
    (function () {
        angular.module('admin.documentManagement').controller('adminDocMgmtAddGrantPackageCodeLinkController', [
            "$uibModalInstance",
            "settings.utilities.lookups.services.lookupService",
            "docMgmtSvc",
            "uiAlertsService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "packageId",
            "packageType",
            "validationService",
            ($uibModalInstance, lookupSvc, docMgmtSvc, uiAlertsService, enumDetailLookup, packageId, packageType, validationService) =>
                new DocumentManagementAddGrantPackageCodeController($uibModalInstance, lookupSvc, docMgmtSvc, uiAlertsService, enumDetailLookup, packageId, packageType, validationService)]);

        class DocumentManagementAddGrantPackageCodeController implements ng.IController {
            listVm: settings.company.contacts.ICompanyContactListVM = null;
            vm: {
                newCodeActionList: uic.types.ICallbackAction[],
                selectedRows: settings.utilities.lookups.services.ILookupValueDto[],
                gridOptions: uiGrid.IGridOptionsOf<any>,
                spinner: boolean,
                newLookupCategoryValue: settings.utilities.lookups.services.ILookupCategoryValueDto,
                isNewGrantPackageCode: boolean,
                lookupDetailForm: ng.IFormController;
            };
            actions: {
                closeModal: () => void,
                addSelectedGrantPacakgeCodes: () => void,
                selectRowsCallback: (callback: { fn: (data: any[]) => void; }) => void,
                selectRows: (data: any[]) => void,
                onIsNewGrantPackageCodeChange: () => void
            };

            constructor(
                private $uibModalInstance: any,
                private lookupSvc: settings.utilities.lookups.services.ILookupService,
                private docMgmtSvc: DocumentManagementService,
                private uiAlertsService: uic.UiAlertsService,
                private enumDetailLookup: admin.documentManagement.documentPackages.IEnumDetailsProvider,
                private packageId: number,
                private packageType: string,
                private validationService: any
            ) {

                this.actions = {
                    closeModal: this.closeModal.bind(this),
                    addSelectedGrantPacakgeCodes: this.addSelectedGrantPacakgeCodes.bind(this),
                    selectRowsCallback: this.selectRowsCallback.bind(this),
                    selectRows: null,
                    onIsNewGrantPackageCodeChange: this.onIsNewGrantPackageCodeChange.bind(this)
                }

                this.vm = {
                    newCodeActionList: [
                        {
                            displayName: "SAVE",
                            action: this.saveNewCode.bind(this),
                            disabled: false
                        }
                    ],
                    selectedRows: [],
                    gridOptions: {
                        columnDefs: [
                            { field: 'value', displayName: 'GRANT PACKAGE CODE', enableColumnMenu: false },
                            { field: 'description', displayName: 'GRANT PACKAGE CODE DESCRIPTION', enableColumnMenu: false }
                        ],
                        data: null
                    },
                    spinner: true,
                    newLookupCategoryValue: this.newLookupCategoryValueDto(),
                    isNewGrantPackageCode: false,
                    lookupDetailForm: null
                };

                if (this.packageId == null) {
                    this.packageId = 0;
                }

                this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode)
                    .then(results => this.vm.gridOptions.data = results.data.lookupValues)
                    .finally(() => this.vm.spinner = false);
            }

            public get isAddSelectedDisabled() {
                return !this.vm.selectedRows?.length;
            }

            private closeModal() {
                this.uiAlertsService.clearAlerts();
                this.$uibModalInstance.close();
            }

            private addSelectedGrantPacakgeCodes() {
                this.uiAlertsService.clearAlerts();
                if (this.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement ||
                    this.packageType === admin.documentManagement.documentPackages.PackageType.GrantAcceptance ||
                    this.packageType === admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance) {
                    this.docMgmtSvc.validateLinkedGrantPackageCodes(this.packageId, this.packageType, this.vm.selectedRows)
                        .then(result => {
                            if (result.data.length === 0) {
                                this.$uibModalInstance.close(this.vm.selectedRows);
                            } else {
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

            private saveNewCode() {
                this.uiAlertsService.clearAlerts();
                this.validationService.setFormDirty(this.vm.lookupDetailForm);
                if (this.vm.lookupDetailForm.$valid) {
                    this.uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Saving..."
                    });
                    this.vm.spinner = true;
                    return this.lookupSvc.saveLookupChanges(this.vm.newLookupCategoryValue)
                        .then(saveResult => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.addNewAlert({
                                type: "success",
                                message: "Created grant package code"
                            });
                            this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode)
                                .then(results => {
                                    this.vm.gridOptions.data = results.data.lookupValues;
                                    let idsToSelect = !saveResult || !saveResult.createdIds || saveResult.createdIds.length <= 0 ?
                                        this.vm.selectedRows.map(sr => sr.id) :
                                        this.vm.selectedRows.map(sr => sr.id).concat(saveResult.createdIds);
                                    if (idsToSelect.length > 0) {
                                        this.actions.selectRows(results.data.lookupValues.filter(lv => idsToSelect.indexOf(lv.id) > -1));
                                    }
                                }).finally(() => this.vm.spinner = false);
                            this.vm.isNewGrantPackageCode = false;
                            this.vm.newLookupCategoryValue = this.newLookupCategoryValueDto();
                        }).catch((invalid: { data: ISaveResult }) => { // invalid here represents the response from server
                            this.uiAlertsService.clearAlerts();
                            if (!invalid || !invalid.data || !invalid.data.errors || invalid.data.errors.length <= 0) {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "Failed to create grant package code"
                                });
                            } else {
                                invalid.data.errors.forEach(errorMessage => {
                                    this.uiAlertsService.addNewAlert({
                                        type: "danger",
                                        message: errorMessage
                                    });
                                });
                            }
                            this.vm.spinner = false;
                        });
                } else {

                }
            }

            private selectRowsCallback(callback: (data: any[]) => void) {
                this.actions.selectRows = callback;
            }

            private onIsNewGrantPackageCodeChange() {
                this.uiAlertsService.clearAlerts();
            }

            private newLookupCategoryValueDto(): settings.utilities.lookups.services.ILookupCategoryValueDto {
                return {
                    category: null,
                    description: null,
                    id: settings.utilities.lookups.services.LookupCategories.GrantPackageCode,
                    lookupValueId: null,
                    parentLookupValue: null,
                    parentLookupValueId: null,
                    value: null
                }
            }
        }
    })();
}