namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentPackagesController', [
            "admin.documentManagement.documentPackages.documentPackageService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "$q",
            "$state",
            "uiAlertsService",
            "$window",
            "deleteService",
            (documentPackageService, enumDetailLookup, recipientEnumDetailLookup, $q, $state, uiAlertsService, $window, deleteService) =>
                new DocumentPackagesController(documentPackageService, enumDetailLookup, recipientEnumDetailLookup, $q, $state, uiAlertsService, $window, deleteService)]);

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
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: documentPackages.IPackagetDtoFilter, sort: uic.types.ISort) => documentPackages.IPackageDto[];
                refreshAfterDelFn: (fn: () => void) => void;
                reloadData: (idsNotToDelete: number[]) => void;
            }

            constructor(private documentPackageService: documentPackages.IDocumentPackageService,
                private enumDetailLookup: documentPackages.IEnumDetailsProvider,
                private recipientEnumDetailLookup: recipients.IEnumDetailsProvider,
                private $q: ng.IQService,
                private $state: IStateService,
                private uiAlertsService: uic.UiAlertsService,
                private $window: ng.IWindowService,
                private deleteService: util.interfaces.IDeleteService) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES");

                let defer = $q.defer<uic.types.IListPageServerFilter[]>();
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
                            filter: { type: "select" },
                            cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>'
                        },
                        { displayName: "PACKAGE STATUS", field: "statusDetails.description", visible: true, filter: { type: "select" } },
                        { displayName: "TOTAL RELEASED", field: "totalReleased", visible: true, type: "number" },
                        { displayName: "TOTAL COMPLETED", field: "totalCompleted", visible: true, type: "number" },
                        { displayName: "TOTAL ERRORS", field: "totalErrors", visible: true, type: "number" },
                        { displayName: "EFFECTIVE DATE", field: "effectiveDate", type: "date", cellFilter: "date: 'MM/dd/yyyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        {
                            displayName: "LINK TYPE",
                            field: "linkedTypeDetails.description",
                            visible: true,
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
                            displayName: "NEW PACKAGE"
                        },
                        {
                            action: this.cloneSelected.bind(this),
                            disabled: false,
                            displayName: "CLONE SELECTED"
                        },
                        {
                            action: this.deleteSelected.bind(this),
                            disabled: false,
                            displayName: "DELETE SELECTED"
                        }
                    ],
                    spinnerStatus: {
                        active: false
                    },
                    saveResults: null,
                    dontDeleteIds: null
                }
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

                this.actions = {
                    dataPager: this.dataPager.bind(this),
                    refreshAfterDelFn: this.attachReloadFunction.bind(this),
                    reloadData: null
                };
            }

            public dataTransformer(data: documentPackages.IPackageDto[]) {
                return data.map(x => {
                    let packageDto = { ...x };
                    if (packageDto.publicToParticipantPortal && !packageDto.linkedTypeDetails) {
                        packageDto.linkedTypeDetails = { description: "All Portal Users", enum: null };
                    }
                    return packageDto;
                });
            }

            dataPager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: any): ng.IHttpPromise<documentPackages.IPackageDto[]> {
                // list page requires data property. Assumes data is coming directly from server without any data manipulation.
                this.vm.spinnerStatus.active = true;
                this.uiAlertsService.clearAlerts();
                var get = this.documentPackageService.getPackages(pageSize, pageNum, this.cleanupFilter(filters), this.cleanupSort(sort));
                get.catch(() => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        type: "danger",
                        message: "Unable to retrieve document packages."
                    });
                });

                get.finally(() => this.vm.spinnerStatus.active = false);
                return get;
            }

            private cleanupFilter(filters: any): documentPackages.IPackagetDtoFilter {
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

            private cleanupSort(sort: any): uic.types.ISort {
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
                    let errorList = [];
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        type: "info",
                        message: "Cloning " + this.vm.selectedPackages.length + " packages."
                    });
                    let packageCount = this.vm.selectedPackages.length;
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
                        this.uiAlertsService.clearAlerts();
                        if (successCount === packageCount) {
                            this.uiAlertsService.addNewAlert({
                                type: "success",
                                message: "Successfully cloned package(s)."
                            });
                            this.$state.reload();
                        }
                        else {
                            let failString = "";
                            errorList.forEach(name => {
                                failString = failString + "'" + name + "', ";
                            });
                            this.uiAlertsService.addNewAlert({
                                type: "warning",
                                message: "Not all packages successfully cloned. Following package(s) failed: " + failString.substring(0, failString.length > 1 ? failString.length - 2 : failString.length) + "."
                            });
                        }
                    });

                }
            }

            private deleteSelected(): void {
                this.vm.saveResults = [];
                this.vm.dontDeleteIds = [];
                this.deleteService.confirmAndDelete("Deleting these packages cannot be undone.  Continue?",
                    "sm",
                    this.vm.selectedPackages,
                    "Delete Packages",
                    { reloadData: () => this.actions.reloadData(this.vm.dontDeleteIds) },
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
                            .forEach(e => {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: e
                                });
                            });
                    }
                );
            }

            private deletePackage(id: number): ng.IPromise<util.interfaces.ISaveResult> {
                let promise = this.documentPackageService.deletePackage(id);
                promise.then(r => {
                    this.vm.saveResults.push(r);
                    if (!r.successful) {
                        this.vm.dontDeleteIds.push(id);
                    }
                });
                return promise;
            }

            private attachReloadFunction(fn: () => void): void {
                this.actions.reloadData = fn;
            }
        }
    })();
}