namespace admin.documentManagement {

    class DocumentManagementAddGrantPackageCodeController implements ng.IController {

        newCodeActionList: uic.types.ICallbackAction[];
        selectedRows: settings.utilities.lookups.services.ILookupValueDto[] = [];
        gridOptions: uiGrid.IGridOptionsOf<any>;
        spinner: boolean;
        newLookupCategoryValue: settings.utilities.lookups.services.ILookupCategoryValueDto;
        isNewGrantPackageCode: boolean = false;
        lookupDetailForm: ng.IFormController = null;
        excludedIds: Array<number>;
        selectRows: (data: any[]) => void;

        static readonly $inject = [
            "$uibModalInstance",
            "settings.utilities.lookups.services.lookupService",
            "docMgmtSvc",
            "uiAlertsService",
            "validationService",
            "packageType",
            "packageLinks",
            "packageName",
        ];

        constructor(
            private readonly $uibModalInstance: any,
            private readonly lookupSvc: settings.utilities.lookups.services.LookupService,
            private readonly docMgmtSvc: DocumentManagementService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly validationService: ValidationService,
            private readonly packageType: documentPackages.PackageType,
            private readonly packageLinks: Array<any>,
            private readonly packageName: string
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);
            this.newCodeActionList = [
                {
                    displayName: "SAVE",
                    action: this.saveNewCode.bind(this),
                    disabled: () => this.spinner,
                }
            ];

            this.gridOptions = {
                columnDefs: [
                    {
                        field: 'value',
                        displayName: 'Grant Package Code'
                    },
                    {
                        field: 'description',
                        displayName: 'Grant Package Code Description'
                    },
                    {
                        field: 'packageName',
                        displayName: 'Linked To Package',
                        visible: this.packageType === documentPackages.PackageType.ExerciseAgreement
                            || this.packageType === documentPackages.PackageType.GrantAcceptance
                            || this.packageType === documentPackages.PackageType.SeedCapitalAcceptance,
                        cellTemplate: '<div class="ui-grid-cell-contents"><a ng-if="!row.entity.isLinkedToThisPackage" ng-href="/em/Administration/DocumentManagement/DocumentPackageDetails/{{row.entity.packageId}}">{{COL_FIELD}}</a><span ng-if="row.entity.isLinkedToThisPackage">{{COL_FIELD}}</span></div>'
                    },
                ],
                enableCellEdit: false,
                enableColumnMenus: false,
            };

            this.newLookupCategoryValue = this.newLookupCategoryValueDto();

            this.spinner = true;
            this.docMgmtSvc.getGrantPackageCodes(packageType)
                .finally(() => this.spinner = false)
                .then(results => {
                    this.gridOptions.data = results.data?.map(x => {
                        x.isLinkedToThisPackage = this.excludedIds.indexOf(x.id) >= 0;
                        x.isCheckboxRemoved = !!x.packageId || x.isLinkedToThisPackage;
                        if (x.isLinkedToThisPackage) {
                            x.packageName = this.packageName ? `${this.packageName} (this package)` : '(this package)';
                        }
                        return x;
                    });
                });
        }

        public get isAddSelectedDisabled() {
            return !this.selectedRows?.length || this.spinner;
        }

        public closeModal() {
            this.uiAlertsService.clearAlerts();
            this.$uibModalInstance.close();
        }

        public addSelectedGrantPacakgeCodes() {
            this.$uibModalInstance.close(this.selectedRows);
        }

        private saveNewCode() {
            this.uiAlertsService.clearAlerts();
            this.validationService.setFormDirty(this.lookupDetailForm);
            if (!this.lookupDetailForm.$valid) {
                return;
            }
            this.spinner = true;
            return this.lookupSvc.saveLookupChanges(this.newLookupCategoryValue)
                .then(saveResult => {
                    this.docMgmtSvc.getGrantPackageCodes(this.packageType)
                        .finally(() => this.spinner = false)
                        .then(results => {
                            this.gridOptions.data = results.data?.map(x => {
                                x.isLinkedToThisPackage = this.excludedIds.indexOf(x.id) >= 0;
                                x.isCheckboxRemoved = !!x.packageId || x.isLinkedToThisPackage;
                                if (x.isLinkedToThisPackage) {
                                    x.packageName = this.packageName ? `${this.packageName} (this package)` : '(this package)';
                                }
                                return x;
                            });
                            const idsToSelect = !saveResult?.createdIds?.length
                                ? this.selectedRows.map(sr => sr.id)
                                : this.selectedRows.map(sr => sr.id).concat(saveResult.createdIds);
                            if (idsToSelect.length) {
                                this.selectRows(results.data.filter(lv => idsToSelect.indexOf(lv.id) > -1));
                            }
                        });
                    this.isNewGrantPackageCode = false;
                    this.newLookupCategoryValue = this.newLookupCategoryValueDto();
                }).catch((invalid: { data: ISaveResult }) => { // invalid here represents the response from server
                    this.spinner = false;
                    this.uiAlertsService.clearAlerts();
                    if (!invalid || !invalid.data || !invalid.data.errors || invalid.data.errors.length <= 0) {
                        this.uiAlertsService.danger("Failed to create grant package code");
                    } else {
                        invalid.data.errors.forEach(errorMessage => {
                            this.uiAlertsService.addDanger(errorMessage);
                        });
                    }
                });
        }

        public selectRowsCallback(callback: (data: any[]) => void) {
            this.selectRows = callback;
        }

        public onIsNewGrantPackageCodeChange() {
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

    (function () {
        angular.module('admin.documentManagement').controller(
            'adminDocMgmtAddGrantPackageCodeLinkController', DocumentManagementAddGrantPackageCodeController);
    })();
}