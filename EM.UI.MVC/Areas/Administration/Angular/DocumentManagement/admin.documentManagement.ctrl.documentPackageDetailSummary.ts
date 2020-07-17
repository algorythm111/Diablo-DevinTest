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
                linkedPlans: Pick<uic.types.IListPageViewModel<documentPackages.ILinkedPlanSummaryDto>,
                    'name' | 'datapager' | 'columndefs' | 'spinnerstatus' | 'serverfilterpromise' | 'actionlist' | 'selectedrows' | 'callingDataPager'>;
                departments: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                experienceGroups: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                jobTitles: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                subsidiaries: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                callingLinkedEquityHolderDataPagerCallback: () => void;
                callingLinkedGrantDataPagerCallback: () => void;
                callingLinkedPlansDataPagerCallback: () => void;
            };

            constructor(
                setActions: (actions: uic.types.ICallbackAction[]) => void,
                private documentPackageService: documentPackages.IDocumentPackageService,
                private existingPackage: documentPackages.IPackageDto,
                private lookupSvc: settings.utilities.lookups.services.ILookupService,
                private $q: ng.IQService,
                private equityHolderEnumProvider: admin.part.services.IEnumProvider,
                private envelopeEnumProvider: documentEnvelopes.IEnumProvider,
                private alertService: IUiAlertsService
            ) {

                setActions([]);

                this.vm = {
                    package: null,
                    loading: true,
                    departments: null,
                    experienceGroups: null,
                    jobTitles: null,
                    subsidiaries: null,

                    linkedEquityHolder: null,
                    callingLinkedEquityHolderDataPagerCallback: null,
                    linkedGrants: null,
                    callingLinkedGrantDataPagerCallback: null,
                    linkedPlans: null,
                    callingLinkedPlansDataPagerCallback: null,
                };

                var preResolved = $q.defer<void>();
                preResolved.resolve();

                let summaryPromise = documentPackageService.getPackageSummary(existingPackage.id)
                    .then(p => this.vm.package = p.data);

                let eqhPromise = existingPackage.linkedTypeDetails.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedEquityHolders ?
                    this.documentPackageService.getLinkedEquityHolderSummaries(existingPackage.id, 1, 1, null, null)
                        .then(r => {
                            if (r.data.length > 0) {
                                this.addEquityHolderListViewModel();
                            }
                        }) : preResolved.promise;

                let grantPromise = existingPackage.linkedTypeDetails.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedGrants ?
                    this.documentPackageService.getLinkedGrantSummaries(existingPackage.id, 1, 1, null, null)
                        .then(r => {
                            if (r.data.length > 0) {
                                this.addGrantListViewModel();
                            }
                        }) : preResolved.promise;

                let plansPromise = existingPackage.linkedTypeDetails.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedPlans ?
                    this.documentPackageService.getLinkedPlanSummaries(existingPackage.id, 1, 1, null, null)
                        .then(r => {
                            if (r.data.length > 0) {
                                this.addPlanListViewModel();
                            }
                        }) : preResolved.promise;

                $q.all([summaryPromise, eqhPromise, grantPromise, plansPromise])
                    .finally(() => this.vm.loading = false);
            }

            // Equity Holder
            private addEquityHolderListViewModel() {
                this.vm.departments = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Department);
                this.vm.experienceGroups = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.ExperienceGroup);
                this.vm.jobTitles = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.JobTitle);
                this.vm.subsidiaries = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Subsidiary);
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
                        { displayName: "ENVELOPE CODE", field: "envelopeCode", visible: true },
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
                    serverfilterpromise: this.$q.all([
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
                                value: _.values(this.equityHolderEnumProvider.equityHolderRelationship).map(e => e.description)
                            },
                            {
                                id: "equityHolderStatusEnumDetail.description",
                                value: _.values(this.equityHolderEnumProvider.equityHolderStatus).map(e => e.description)
                            },
                            {
                                id: "statusEnumDetail.description",
                                value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                            }
                        ];
                    }),
                    spinnerstatus: { active: false },
                    datapager: this.equityHolderDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedEquityHolderDataPager.bind(this)
                }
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
                    terminationDate: filters['terminationDate'],
                    envelopeCode: filters['envelopeCode']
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

            // Grants
            private addGrantListViewModel() {
                let gpcPromise = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode);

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
                        { displayName: "ENVELOPE CODE", field: "envelopeCode", visible: true },
                        { displayName: "NAME", field: "displayName", visible: true },
                        { displayName: "PARTICIPANT ID", field: "equityHolderCode", visible: true },
                        { displayName: "GRANT NUMBER", field: "awardNumber", visible: true },
                        { displayName: 'GRANT TYPE', field: 'awardType', visible: true, filter: { type: 'select' } },
                        { displayName: 'GRANT DATE', field: 'awardDate', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: 'GRANT STATUS', field: 'grantStatus', visible: true, filter: { type: 'select' } },
                        { displayName: "PLAN", field: "planName", visible: true },
                        { displayName: 'GRANT PACKAGE CODE', field: 'grantPackageCode', visible: false, filter: { type: 'select' } },
                        { displayName: "STATUS", field: "statusEnumDetail.description", visible: true, filter: { type: "select" } },
                        { displayName: 'STATUS DATE', field: 'statusDate', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    ],
                    serverfilterpromise: this.$q.all([gpcPromise])
                        .then(r => {
                            return [
                                {
                                    id: "statusEnumDetail.description",
                                    value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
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
                                },
                                {
                                    id: "grantStatus",
                                    value: _.sortBy([
                                        admin.grants.GrantStatus.Active,
                                        admin.grants.GrantStatus.Inactive,
                                        admin.grants.GrantStatus.Pending,
                                        admin.grants.GrantStatus.Repriced,
                                    ], gs => gs)
                                }
                            ]
                        }),
                    spinnerstatus: { active: false },
                    datapager: this.grantDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedGrantDataPager.bind(this)
                }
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
                    grantStatus: filters['grantStatus'],
                    awardType: filters['awardType'],
                    planName: filters['planName'],
                    envelopeCode: filters['envelopeCode']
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


            // Grants
            private addPlanListViewModel() {
                let defer = this.$q.defer<uic.types.IListPageServerFilter[]>();
                defer.resolve([
                    {
                        id: "statusEnumDetail.description",
                        value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                    },
                    {
                        id: "grantType",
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
                        id: "grantStatus",
                        value: _.sortBy([
                            admin.grants.GrantStatus.Active,
                            admin.grants.GrantStatus.Inactive,
                            admin.grants.GrantStatus.Pending,
                            admin.grants.GrantStatus.Repriced,
                        ], gs => gs)
                    }
                ])

                this.vm.linkedPlans = {
                    actionlist: [
                        {
                            action: this.releaseSelectedPlans.bind(this),
                            disabled: false,
                            displayName: "RELEASE SELECTED"
                        }
                    ],
                    selectedrows: [],
                    callingDataPager: this.callingLinkedPlanDataPager.bind(this),
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: "envelopeCode", visible: true },
                        { displayName: "PLAN ID", field: "sequenceNumber", visible: true },
                        { displayName: "PLAN NAME", field: "planName", visible: true },
                        { displayName: "NAME", field: "displayName", visible: true },
                        { displayName: "PARTICIPANT ID", field: "equityHolderCode", visible: true },
                        { displayName: "GRANT NUMBER", field: "grantNumber", visible: true },
                        { displayName: 'GRANT DATE', field: 'grantDate', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: 'GRANT TYPE', field: 'grantType', visible: false, filter: { type: 'select' } },
                        { displayName: 'GRANT STATUS', field: 'grantStatus', visible: false, filter: { type: 'select' } },
                        { displayName: "STATUS", field: "statusEnumDetail.description", visible: true, filter: { type: "select" } },
                        { displayName: 'STATUS DATE', field: 'statusDate', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                    ],
                    datapager: this.planDatapager.bind(this),
                    name: "Signature Documents",
                    serverfilterpromise: defer.promise,
                    spinnerstatus: {
                        active: true
                    }
                }
            }

            private planDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentPackages.ILinkedPlanSummaryDto[]> {
                this.vm.linkedPlans.spinnerstatus.active = true;
                let promise = this.documentPackageService.getLinkedPlanSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedPlansFilter(filters),
                    this.getLinkedPlansSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.grantDate = d.grantDate == null ? null : new Date(d.grantDate);
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                }));
                promise.finally(() => {
                    this.vm.linkedPlans.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedPlansFilter(filters: any): documentPackages.ILinkedPlanSummaryFilter {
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
                    grantDate: filters['grantDate'],
                    grantNumber: filters['grantNumber'],
                    grantStatus: filters['grantStatus'],
                    grantType: filters['grantType'],
                    planName: filters['planName'],
                    planId: filters['planId'],
                    sequenceNumber: filters['sequenceNumber'],
                    envelopeCode: filters['envelopeCode']
                };
            }

            private getLinkedPlansSort(sort: uic.types.ISort): uic.types.ISort {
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

            private releaseSelectedPlans() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedPlans.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedPlans.spinnerstatus.active = true;
                this.documentPackageService.releasePlanEnvelopes(this.vm.package.id, this.vm.linkedPlans.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedPlansDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedPlans.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedPlanDataPager(fn: () => void) {
                this.vm.callingLinkedPlansDataPagerCallback = fn;
            }

            // Common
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

