namespace admin.documentManagement {
    class DocumentPackagesController implements ng.IController {
        vm: {
            columndefs: uic.types.IListPageColumnDefinition[];
            detailRelativeUrl: string;
            filterOptions: ng.IPromise<uic.types.IListPageServerFilter[]>;
            actionList: uic.types.ICallbackAction[];
            selectedPackages: documentPackages.IPackageDto[];
            spinnerStatus: {
                active: boolean
            };
            saveResults: util.interfaces.ISaveResult[]
            dontDeleteIds: number[];
        };

        private gridApi: uiGrid.IGridApi;
        private reloadData: (idsNotToDelete: number[]) => void;

        public static readonly $inject = [
            "admin.documentManagement.documentPackages.documentPackageService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "$q",
            "$state",
            "uiAlertsService",
            "$window",
            "deleteService",
            "$scope",
        ];

        constructor(
            private documentPackageService: documentPackages.DocumentPackageService,
            private enumDetailLookup: documentPackages.IEnumDetailsProvider,
            private recipientEnumDetailLookup: recipients.IEnumDetailsProvider,
            private $q: ng.IQService,
            private $state: IStateService,
            private uiAlertsService: uic.UiAlertsService,
            private $window: ng.IWindowService,
            private deleteService: util.interfaces.IDeleteService,
            private readonly $scope,
        ) {
            currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES");

            const defer = this.$q.defer<uic.types.IListPageServerFilter[]>();
            this.vm = {
                columndefs: [
                    {
                        displayName: "PACKAGE NAME",
                        field: "name",
                        visible: true,
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>'
                    },
                    {
                        displayName: "PACKAGE TYPE",
                        field: "packageTypeDetails.description",
                        visible: true,
                        width: 255,
                        filter: { type: "select" },
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>'
                    },
                    { displayName: "DOCUMENTS", field: "documentCount", visible: true, width: 116, filter: { type: "number" } },
                    { displayName: "PACKAGE STATUS", field: "statusDetails.description", visible: true, width: 155, filter: { type: "select" } },
                    { displayName: "RELEASED", field: "totalReleased", visible: true, width: 110, type: "number" },
                    { displayName: "COMPLETED", field: "totalCompleted", visible: true, width: 115, type: "number" },
                    { displayName: "ERRORS", field: "totalErrors", visible: true, width: 100, type: "number" },
                    { displayName: "EFFECTIVE DATE", field: "effectiveDate", visible: false, width: 155, type: "date", cellFilter: "companyDate", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    {
                        displayName: "LINK TYPE",
                        field: "linkedTypeDetails.description",
                        visible: true,
                        width: 180,
                        filter: { type: "select" },
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>'
                    }
                ],
                detailRelativeUrl: "/em/Administration/DocumentManagement/DocumentPackageDetails/",
                filterOptions: defer.promise,
                selectedPackages: [],
                actionList: [
                    {
                        action: this.createNew.bind(this),
                        disabled: false,
                        displayName: "NEW PACKAGE",
                        safeForReadOnly: false,
                    },
                    {
                        action: this.cloneSelected.bind(this),
                        disabled: () => !this.vm.selectedPackages?.length,
                        displayName: "CLONE SELECTED",
                        safeForReadOnly: false,
                    },
                    {
                        action: this.releaseSelected.bind(this),
                        disabled: () => !this.vm.selectedPackages?.some(this.isReleasablePackage),
                        displayName: "RELEASE SELECTED",
                        safeForReadOnly: false,
                    },
                    {
                        action: this.resendNotifications.bind(this),
                        disabled: () => !this.vm.selectedPackages?.some(x => x.totalReleased),
                        displayName: "RESEND NOTIFICATIONS",
                        safeForReadOnly: false,
                    },
                    {
                        action: this.deleteSelected.bind(this),
                        disabled: () => !this.vm.selectedPackages?.length,
                        displayName: "DELETE SELECTED",
                        safeForReadOnly: false,
                    }
                ],
                spinnerStatus: {
                    active: false
                },
                saveResults: null,
                dontDeleteIds: null
            };

            defer.resolve([
                {
                    id: "packageTypeDetails.description",
                    value: _.values(enumDetailLookup.PackageTypeLookup).map(p => p.description)
                },
                {
                    id: "statusDetails.description",
                    value: _.values(enumDetailLookup.PackageStatusLookup).map(p => p.description)
                },
                {
                    id: "linkedTypeDetails.description",
                    value: _.values(recipientEnumDetailLookup.RecepientDynamicTypeLookup).map(p => p.description)
                }
            ]);

            this.$scope.dataPager = this.dataPager.bind(this);
            this.$scope.dataTransformer = this.dataTransformer.bind(this);
            this.$scope.refreshAfterDelFn = this.attachReloadFunction.bind(this);
            this.$scope.onRegisterApi = this.onRegisterApi.bind(this);
        }

        private dataTransformer(data: documentPackages.IPackageDto[]) {
            return data.map(x => {
                const packageDto = { ...x };
                if (packageDto.publicToParticipantPortal && !packageDto.linkedTypeDetails) {
                    packageDto.linkedTypeDetails = { description: "All Portal Users", enum: null };
                }
                return packageDto;
            });
        }

        private dataPager(pageSize: number, pageNum: number, _: Date, filters: uic.types.IFilters, sort: uic.types.ISort) {
            // list page requires data property. Assumes data is coming directly from server without any data manipulation.
            this.vm.spinnerStatus.active = true;
            this.uiAlertsService.clearAlerts();
            var get = this.documentPackageService.getPackages(pageSize, pageNum, this.cleanupFilter(filters), this.cleanupSort(sort));
            get.catch(() => this.uiAlertsService.danger("Unable to retrieve document packages."));
            get.finally(() => this.vm.spinnerStatus.active = false);
            return get;
        }

        private cleanupFilter(filters: uic.types.IFilters): documentPackages.IPackagetDtoFilter {
            if (filters === undefined || filters == null) {
                return null;
            }

            // Values in enums are description and not enum values. Map back to enums
            return {
                linkedType: filters["linkedTypeDetails.description"]?.map(l => _.values(this.recipientEnumDetailLookup.RecepientDynamicTypeLookup).find(p => p.description == l).enum),
                name: filters["name"],
                packageType: filters["packageTypeDetails.description"]?.map(t => _.values(this.enumDetailLookup.PackageTypeLookup).find(p => p.description == t).enum),
                status: filters["statusDetails.description"]?.map(s => _.values(this.enumDetailLookup.PackageStatusLookup).find(p => p.description == s).enum),
                totalCompleted: filters["totalCompleted"],
                totalErrors: filters["totalErrors"],
                totalReleased: filters["totalReleased"],
                effectiveDate: filters["effectiveDate"]
            };
        }

        private cleanupSort(sort: uic.types.ISort): uic.types.ISort {
            if (sort === undefined || sort === null) {
                return null;
            }
            let sortColumn = sort.sortColumn;
            if (sortColumn === "packageTypeDetails.description") {
                sortColumn = "packageType";
            }
            if (sortColumn === "statusDetails.description") {
                sortColumn = "status";
            }
            if (sortColumn === "linkedTypeDetails.description") {
                sortColumn = "linkedType";
            }

            return {
                sortColumn: sortColumn,
                sortDescending: sort.sortDescending
            }
        }

        private createNew(): void {
            this.$window.location.href = this.vm.detailRelativeUrl;
        }

        public cloneSelected(): void {
            if (this.vm.selectedPackages.length > 0) {
                let successCount = 0;
                const errorList = [];
                this.uiAlertsService.info("Cloning " + this.vm.selectedPackages.length + " package(s)...");
                const packageCount = this.vm.selectedPackages.length;
                let promise: IPromise<util.interfaces.ISaveResult> = null;

                this.vm.selectedPackages.forEach(x => {
                    if (promise === null) {
                        promise = this.documentPackageService.clonePackage(x.id);
                        promise.then(result => {
                            if (result.successful) {
                                successCount++;
                            } else {
                                errorList.push(x.name);
                            }
                        })
                            .catch(err => {
                                errorList.push(x.name);
                            });
                    }
                    else {
                        promise = promise.finally(() => this.documentPackageService.clonePackage(x.id));
                        promise.then(result => {
                            if (result.successful) {
                                successCount++;
                            } else {
                                errorList.push(x.name);
                            }
                        })
                            .catch(err => {
                                errorList.push(x.name);
                            });
                    }
                });

                promise.finally(() => {
                    if (successCount === packageCount) {
                        this.uiAlertsService.success("Successfully cloned package(s).");
                        this.$state.reload();
                    }
                    else {
                        let failString = "";
                        errorList.forEach(name => {
                            failString = failString + "'" + name + "', ";
                        });
                        this.uiAlertsService.warning("Not all packages successfully cloned. Following package(s) failed: " + failString.substring(0, failString.length > 1 ? failString.length - 2 : failString.length) + ".");
                    }
                });

            }
        }

        private releaseSelected() {
            const ids = this.vm.selectedPackages?.filter(this.isReleasablePackage).map(x => x.id);
            if (!ids?.length) return;
            const message = ids.length === 1
                ? `Releasing ${ids.length} package...`
                : `Releasing ${ids.length} packages...`;
            this.uiAlertsService.info(message);
            this.vm.spinnerStatus.active = true;
            return this.documentPackageService.releasePackages(ids)
                .then(x => {
                    if (!x.successful) throw x;
                    const message = x.messages[0];
                    if (message) this.uiAlertsService.success(message);
                    this.gridApi?.selection.clearSelectedRows();
                })
                .catch(x => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(x);
                })
                .finally(() => this.vm.spinnerStatus.active = false);
        }

        private resendNotifications() {
            const packageIds = this.vm.selectedPackages?.filter(x => x.totalReleased).map(x => x.id);
            if (!packageIds?.length) return;
            const message = packageIds.length === 1
                ? `Sending reminder communications for ${packageIds.length} package...`
                : `Sending reminder communications for ${packageIds.length} packages...`;
            this.uiAlertsService.info(message);
            this.vm.spinnerStatus.active = true;
            return this.documentPackageService.remindPackages(packageIds)
                .then(saveResult => {
                    if (!saveResult?.successful) throw saveResult;
                    this.uiAlertsService.clearAlerts();
                    if (saveResult.messages[0]) this.uiAlertsService.addSuccess(saveResult.messages[0]);
                    if (saveResult.errors[0]) this.uiAlertsService.addDanger(saveResult.errors[0]);
                    this.gridApi?.selection.clearSelectedRows();
                }).catch(x => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(x);
                }).finally(() => this.vm.spinnerStatus.active = false);
        }

        private deleteSelected(): void {
            this.vm.saveResults = [];
            this.vm.dontDeleteIds = [];
            this.deleteService.confirmAndDelete("Deleting these packages cannot be undone. Continue?",
                "sm",
                this.vm.selectedPackages,
                "package(s)..",
                { reloadData: () => this.reloadData(this.vm.dontDeleteIds) },
                true,
                this.uiAlertsService,
                this.deletePackage.bind(this),
                null,
                (b) => {
                    this.vm.saveResults.map(r => r.errors)
                        .reduce((p, c, i) => {
                            c.forEach(c1 => {
                                if (!p.find(p1 => p1 === c1)) {
                                    p.push(c1)
                                }
                            });
                            return p;
                        })
                        .forEach(e => this.uiAlertsService.danger(e));
                }
            );
        }

        private deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult> {
            const promise = this.documentPackageService.deletePackage(id);
            promise.then(r => {
                this.vm.saveResults.push(r);
                if (!r.successful) {
                    this.vm.dontDeleteIds.push(id);
                }
            });
            return promise;
        }

        private attachReloadFunction(fn: () => void): void {
            this.reloadData = fn;
        }

        private onRegisterApi(gridApi: uiGrid.IGridApi) {
            this.gridApi = gridApi;
        }

        private isReleasablePackage(packageBase: documentPackages.IPackageDto) {
            return (packageBase.packageType === documentPackages.PackageType.GrantAcceptance
                || packageBase.packageType === documentPackages.PackageType.SeedCapitalAcceptance
                || packageBase.packageType === documentPackages.PackageType.ExerciseAgreement
                || packageBase.packageType === documentPackages.PackageType.Signature)
                && !!packageBase.linkedType;
        }
    }

    (() => {
        angular.module('admin.documentManagement')
            .controller('adminDocumentPackagesController', DocumentPackagesController);
    })();
}