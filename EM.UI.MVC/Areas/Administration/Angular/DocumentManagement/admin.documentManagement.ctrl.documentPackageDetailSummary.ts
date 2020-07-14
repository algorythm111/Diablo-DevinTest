namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailSummaryController", [
            "setActions",
            "admin.documentManagement.documentPackages.documentPackageService",
            "package",
            "settings.utilities.lookups.services.lookupService",
            "$q",
            "admin.part.services.enumProvider",
            "admin.documentManagement.documentEnvelopes.enumProvider",
            "uiAlertsService",
            (setActions, documentPackageService, existingPackage, lookupSvc, $q, equityHolderEnumProvider, envelopeEnumProvider, uiAlertsService) =>
                new DocumentPackageDetailSummaryController(setActions, documentPackageService, existingPackage, lookupSvc, $q, equityHolderEnumProvider, envelopeEnumProvider, uiAlertsService)
        ]);

        class DocumentPackageDetailSummaryController implements ng.IController {
            vm: {
                package: documentPackages.IPackageDto;
                loading: boolean;
                linkedEquityHolder: Pick<uic.types.IListPageViewModel<documentPackages.ILinkedEquityHolderSummaryDto>,
                    'name' | 'datapager' | 'columndefs' | 'spinnerstatus' | 'serverfilterpromise' | 'actionlist' | 'selectedrows' | 'callingDataPager'>;
                linkedGrants: Pick<uic.types.IListPageViewModel<documentPackages.ILinkedGrantSummaryDto>,
                    'name' | 'datapager' | 'columndefs' | 'spinnerstatus' | 'serverfilterpromise' | 'actionlist' | 'selectedrows' | 'callingDataPager'>;
                departments: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                experienceGroups: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                jobTitles: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                subsidiaries: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                callingLinkedEquityHolderDataPagerCallback: () => void;
                callingLinkedGrantDataPagerCallback: () => void;
            };

            constructor(
                setActions: (actions: uic.types.ICallbackAction[]) => void,
                private documentPackageService: documentPackages.IDocumentPackageService,
                private existingPackage: documentPackages.IPackageDto,
                lookupSvc: settings.utilities.lookups.services.ILookupService,
                $q: ng.IQService,
                private equityHolderEnumProvider: admin.part.services.IEnumProvider,
                private envelopeEnumProvider: documentEnvelopes.IEnumProvider,
                private alertService: IUiAlertsService
            ) {

                setActions([]);

                this.vm = {
                    package: null,
                    loading: true,
                    linkedEquityHolder: null,
                    departments: null,
                    experienceGroups: null,
                    jobTitles: null,
                    subsidiaries: null,
                    linkedGrants: null,
                    callingLinkedEquityHolderDataPagerCallback: null,
                    callingLinkedGrantDataPagerCallback: null
                };

                let summaryPromise = documentPackageService.getPackageSummary(existingPackage.id)
                    .then(p => this.vm.package = p.data);

                let eqhPromise = documentPackageService.getLinkedEquityHolderSummaries(existingPackage.id, 1, 1, null, null)
                    .then(r => {
                        if (r.data.length > 0) {
                            this.vm.departments = lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Department);
                            this.vm.experienceGroups = lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.ExperienceGroup);
                            this.vm.jobTitles = lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.JobTitle);
                            this.vm.subsidiaries = lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Subsidiary);
                            this.vm.linkedEquityHolder = {
                                actionlist: [
                                    {
                                        action: this.releaseSelectedEquityHolders.bind(this),
                                        disabled: false,
                                        displayName: "RELEASE SELECTED"
                                    }
                                ],
                                selectedrows: [],
                                columndefs: [
                                    { displayName: "NAME", field: "displayName", visible: true },
                                    { displayName: "PARTICIPANT ID", field: "equityHolderCode", visible: true },
                                    { displayName: "RELATIONSHIP", field: "relationshipToCompanyEnumDetail.description", visible: true, filter: { type: "select" } },
                                    { displayName: "PARTICIPANT STATUS", field: "equityHolderStatusEnumDetail.description", visible: true, filter: { type: "select" } },
                                    { displayName: "HIRE DATE", field: "hireDate", cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                                    { displayName: "TERMINATION DATE", field: "terminationDate", cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                                    { displayName: "JOB TITLE", field: "jobTitle", visible: false, filter: { type: "select" } },
                                    { displayName: "DEPARTMENT", field: "department", visible: false, filter: { type: "select" } },
                                    { displayName: "EXPERIENCE GROUP", field: "experienceGroup", visible: false, filter: { type: "select" } },
                                    { displayName: "SUBSIDIARY", field: "subsidiary", visible: false, filter: { type: "select" } },
                                    { displayName: "STATUS", field: "statusEnumDetail.description", visible: true, filter: { type: "select" } },
                                    { displayName: "STATUS DATE", field: "statusDate", cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                                ],
                                serverfilterpromise: $q.all([
                                    this.vm.departments,
                                    this.vm.jobTitles,
                                    this.vm.experienceGroups,
                                    this.vm.subsidiaries
                                ]).then(p => {
                                    return [
                                        {
                                            id: "department",
                                            value: p[0].data.lookupValues.map(lv => lv.value)
                                        },
                                        {
                                            id: "jobTitle",
                                            value: p[1].data.lookupValues.map(lv => lv.value)
                                        },
                                        {
                                            id: "experienceGroup",
                                            value: p[2].data.lookupValues.map(lv => lv.value)
                                        },
                                        {
                                            id: "subsidiary",
                                            value: p[3].data.lookupValues.map(lv => lv.value)
                                        },
                                        {
                                            id: "relationshipToCompanyEnumDetail.description",
                                            value: _.values(equityHolderEnumProvider.equityHolderRelationship).map(e => e.description)
                                        },
                                        {
                                            id: "equityHolderStatusEnumDetail.description",
                                            value: _.values(equityHolderEnumProvider.equityHolderStatus).map(e => e.description)
                                        },
                                        {
                                            id: "statusEnumDetail.description",
                                            value: _.values(envelopeEnumProvider.envelopeStatus).map(e => e.description)
                                        }
                                    ];
                                }),
                                spinnerstatus: { active: false },
                                datapager: this.equityHolderDatapager.bind(this),
                                name: "Signature Documents",
                                callingDataPager: this.callingLinkedEquityHolderDataPager.bind(this)
                            }
                        }
                    });

                let grantPromise = this.documentPackageService.getLinkedGrantSummaries(existingPackage.id, 1, 1, null, null)
                    .then(r => {
                        if (r.data.length > 0) {
                            let gpcPromise = lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode);

                            this.vm.linkedGrants = {
                                actionlist: [
                                    {
                                        action: this.releaseSelectedGrants.bind(this),
                                        disabled: false,
                                        displayName: "RELEASE SELECTED"
                                    }
                                ],
                                selectedrows: [],
                                columndefs: [
                                    { displayName: "NAME", field: "displayName", visible: true },
                                    { displayName: "PARTICIPANT ID", field: "equityHolderCode", visible: true },
                                    { displayName: "GRANT NUMBER", field: "awardNumber", visible: true },
                                    { displayName: 'GRANT TYPE', field: 'awardType', visible: true, filter: { type: 'select' } },
                                    { displayName: 'GRANT DATE', field: 'awardDate', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                                    { displayName: "PLAN", field: "planName", visible: true },
                                    { displayName: 'GRANT PACKAGE CODE', field: 'grantPackageCode', visible: false, filter: { type: 'select' } },
                                    { displayName: "STATUS", field: "statusEnumDetail.description", visible: true, filter: { type: "select" } },
                                    { displayName: 'STATUS DATE', field: 'statusDate', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                                ],
                                serverfilterpromise: $q.all([gpcPromise])
                                    .then(r => {
                                        return [
                                            {
                                                id: "statusEnumDetail.description",
                                                value: _.values(envelopeEnumProvider.envelopeStatus).map(e => e.description)
                                            },
                                            {
                                                id: "awardType",
                                                value: _.sortBy([
                                                    admin.grants.AwardType.ISO,
                                                    admin.grants.AwardType.NQSO,
                                                    admin.grants.AwardType.PNQ,
                                                    admin.grants.AwardType.CSAR,
                                                    admin.grants.AwardType.SSAR,
                                                    admin.grants.AwardType.RSA,
                                                    admin.grants.AwardType.RSU,
                                                    admin.grants.AwardType.RSP,
                                                    admin.grants.AwardType.CRSU,
                                                    admin.grants.AwardType.PSSM,
                                                    admin.grants.AwardType.PSSB,
                                                    admin.grants.AwardType.PSUM,
                                                    admin.grants.AwardType.PSUB,
                                                    admin.grants.AwardType.CPSUB,
                                                    admin.grants.AwardType.CPSUM
                                                ], at => at),
                                            },
                                            {
                                                id: "grantPackageCode",
                                                value: r[0].data.lookupValues.map(lv => lv.value)
                                            }
                                        ]
                                    }),
                                spinnerstatus: { active: false },
                                datapager: this.grantDatapager.bind(this),
                                name: "Signature Documents",
                                callingDataPager: this.callingLinkedGrantDataPager.bind(this)
                            }
                        }
                    })

                $q.all([summaryPromise, eqhPromise, grantPromise])
                    .finally(() => this.vm.loading = false);
            }

            private equityHolderDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentPackages.ILinkedEquityHolderSummaryDto[]> {
                this.vm.linkedEquityHolder.spinnerstatus.active = true;
                let promise = this.documentPackageService.getLinkedEquityHolderSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedEquityHolderFilter(filters),
                    this.getLinkedEquityHolderSort(sort));
                promise.finally(() => {
                    this.vm.linkedEquityHolder.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedEquityHolderFilter(filters: any): documentPackages.ILinkedEquityHolderSummaryFilter {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    department: filters['department'],
                    displayName: filters['displayName'],
                    equityHolderCode: filters['equityHolderCode'],
                    equityHolderStatus: _.values(this.equityHolderEnumProvider.equityHolderStatus).filter(s => {
                        let f = filters['equityHolderStatusEnumDetail.description'];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    experienceGroup: filters['experienceGroup'],
                    hireDate: filters['hireDate'],
                    jobTitle: filters['jobTitle'],
                    relationshipToCompany: _.values(this.equityHolderEnumProvider.equityHolderRelationship).filter(s => {
                        let f = filters['relationshipToCompanyEnumDetail.description'];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    status: _.values(this.envelopeEnumProvider.envelopeStatus).filter(s => {
                        let f = filters['statusEnumDetail.description'];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    statusDate: filters['statusDate'],
                    subsidiary: filters['subsidiary'],
                    terminationDate: filters['terminationDate']
                };
            }

            private getLinkedEquityHolderSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }
                if (sort.sortColumn == "equityHolderStatusEnumDetail.description") {
                    return {
                        sortColumn: "equityHolderStatus",
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == "relationshipToCompanyEnumDetail.description") {
                    return {
                        sortColumn: "relationshipToCompany",
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == "statusEnumDetail.description") {
                    return {
                        sortColumn: "status",
                        sortDescending: sort.sortDescending
                    };
                }

                return {
                    sortDescending: sort.sortDescending,
                    sortColumn: sort.sortColumn
                }
            }

            private releaseSelectedEquityHolders() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedEquityHolder.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }
                this.vm.linkedEquityHolder.spinnerstatus.active = true;
                this.documentPackageService.releaseEquityHolderEnvelopes(this.vm.package.id, this.vm.linkedEquityHolder.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedEquityHolderDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedEquityHolder.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedEquityHolderDataPager(fn: () => void) {
                this.vm.callingLinkedEquityHolderDataPagerCallback = fn;
            }

            private grantDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentPackages.ILinkedGrantSummaryDto[]> {
                this.vm.linkedGrants.spinnerstatus.active = true;
                let promise = this.documentPackageService.getLinkedGrantSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedGrantsFilter(filters),
                    this.getLinkedGrantsSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.awardDate = d.awardDate == null ? null : new Date(d.awardDate);
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                }));
                promise.finally(() => {
                    this.vm.linkedGrants.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedGrantsFilter(filters: any): documentPackages.ILinkedGrantSummaryFilter {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    displayName: filters['displayName'],
                    equityHolderCode: filters['equityHolderCode'],
                    status: _.values(this.envelopeEnumProvider.envelopeStatus).filter(s => {
                        let f = filters['statusEnumDetail.description'];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    statusDate: filters['statusDate'],
                    awardDate: filters['awardDate'],
                    awardNumber: filters['awardNumber'],
                    grantPackageCode: filters['grantPackageCode'],
                    awardStatus: filters['awardStatus'],
                    awardType: filters['awardType'],
                    planName: filters['planName']
                };
            }

            private getLinkedGrantsSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }
                if (sort.sortColumn == "statusEnumDetail.description") {
                    return {
                        sortColumn: "status",
                        sortDescending: sort.sortDescending
                    };
                }

                return {
                    sortDescending: sort.sortDescending,
                    sortColumn: sort.sortColumn
                }
            }

            private releaseSelectedGrants() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedGrants.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedGrants.spinnerstatus.active = true;
                this.documentPackageService.releaseGrantEnvelopes(this.vm.package.id, this.vm.linkedGrants.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedGrantDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedGrants.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedGrantDataPager(fn: () => void) {
                this.vm.callingLinkedGrantDataPagerCallback = fn;
            }

            private handleReleaseCallback(result: ISaveResult, fn: () => void): void {
                fn();
                result.messages.forEach(m => {
                    this.alertService.addNewAlert({
                        message: m,
                        type: "success",
                    });
                })
                result.warnings.forEach(m => {
                    this.alertService.addNewAlert({
                        message: m,
                        type: "warning",
                    });
                });
                this.vm.loading = true;
                this.documentPackageService.getPackageSummary(this.vm.package.id)
                    .then(p => {
                        this.vm.package = p.data;
                    })
                    .finally(() => this.vm.loading = false);
            }
        }
    })();
}

