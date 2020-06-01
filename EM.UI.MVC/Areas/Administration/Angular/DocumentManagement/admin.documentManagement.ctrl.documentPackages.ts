namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentPackagesController', [
            "admin.documentManagement.documentPackages.documentPackageService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "$q",
            "uiAlertsService",
            (documentPackageService, enumDetailLookup, $q, uiAlertsService) => new DocumentPackagesController(documentPackageService, enumDetailLookup, $q, uiAlertsService)]);

        class DocumentPackagesController implements ng.IController {
            vm: {
                columndefs: settings.company.contacts.IColumnDefinition[];
                detailRelativeUrl: string;
                filterOptions: ng.IPromise<settings.company.contacts.IServerFilter[]>;
                actionList: settings.company.contacts.ICallbackAction[];
                spinnerStatus: {
                    active: boolean
                };
            };
            actions: {
                dataPager: (pageSize: number, pageNum: number, asOfDat: Date, filters: documentPackages.IPackagetDtoFilter, sort: settings.company.dtos.ISort) => documentPackages.IPackageDto[];
            }

            constructor(private documentPackageService: documentPackages.IDocumentPackageService,
                private enumDetailLookup: documentPackages.IEnumDetailsProvider,
                $q: ng.IQService,
                private uiAlertsService: any) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTPACKAGES");

                let defer = $q.defer<settings.company.contacts.IServerFilter[]>();
                this.vm = {
                    columndefs: [
                        { displayName: "NAME", field: "name", visible: true },
                        { displayName: "PACKAGE TYPE", field: "packageTypeDetails.description", visible: true, filter: { type: "select" } },
                        { displayName: "# OF TEMPLATE DOCS", field: "templateDocumentCounts", visible: true, type: "number" },
                        { displayName: "STATUS", field: "statusDetails.description", visible: true, filter: { type: "select" } },
                        { displayName: "TOTAL COMPLETED", field: "totalCompleted", visible: true, type: "number" },
                        { displayName: "TOTAL RELEASED", field: "totalReleased", visible: true, type: "number" },
                        { displayName: "TOTAL ERRORS", field: "totalErrors", visible: true, type: "number" },
                        { displayName: "EFFECTIVE DATE", field: "effectiveDate", cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                        { displayName: "LINKED TYPE", field: "linkedTypeDetails.description", visible: true, filter: { type: "select" } }
                    ],
                    detailRelativeUrl: "/em/Administration/DocumentManagement/Index#/DocumentPackages/Detail/",
                    filterOptions: defer.promise,
                    actionList: [],
                    spinnerStatus: {
                        active: false
                    }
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
                        value: _.values(enumDetailLookup.PackageLinkedTypeLookup).map(p => p.description)
                    }
                ]);

                this.actions = {
                    dataPager: this.dataPager.bind(this)
                };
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
                    linkedType: filters["linkedTypeDetails.description"]?.map(l => _.values(this.enumDetailLookup.PackageLinkedTypeLookup).find(p => p.description == l).enum),
                    name: filters["name"],
                    packageType: filters["packageTypeDetails.description"]?.map(t => _.values(this.enumDetailLookup.PackageTypeLookup).find(p => p.description == t).enum),
                    status: filters["statusDetails.description"]?.map(s => _.values(this.enumDetailLookup.PackageStatusLookup).find(p => p.description == s).enum),
                    templateDocumentCounts: filters["templateDocumentCounts"],
                    totalCompleted: filters["totalCompleted"],
                    totalErrors: filters["totalErrors"],
                    totalReleased: filters["totalReleased"],
                    effectiveDate: filters["effectiveDate"]
                };
            }

            private cleanupSort(sort: any): settings.company.dtos.ISort {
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

        }
    })();
}