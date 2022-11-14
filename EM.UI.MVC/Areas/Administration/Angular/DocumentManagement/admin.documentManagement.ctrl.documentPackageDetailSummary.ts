namespace admin.documentManagement {
    (function () {
        type listViewProps = 'name' | 'datapager' | 'columndefs' | 'spinnerstatus' | 'serverfilterpromise' | 'actionlist' | 'selectedrows' | 'callingDataPager' | 'onclickfunc';
        class DocumentPackageDetailSummaryController implements ng.IController {
            vm: {
                package: documentPackages.IPackageDto;
                loading: boolean;
                linkedEquityHolder: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedEquityHolderSummaryDto>, listViewProps>;
                linkedGrants: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedGrantSummaryDto>, listViewProps>;
                linkedPlans: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedPlanSummaryDto>, listViewProps>;
                linkedGrantPackageCodes: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>, listViewProps>;
                linkedDistributionGroups: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedDistributionGroupSummaryDto>, listViewProps>;
                linkedTransactions: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedTransactionSummaryDto>, listViewProps>;
                linkedSeedCapitalAcceptanceGrantPackageCodes: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto>, listViewProps>;
                linkedNones: Pick<uic.types.IListPageViewModel<documentEnvelopes.ILinkedRecipientSummaryDto>, listViewProps>;
                departments: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                experienceGroups: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                jobTitles: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                subsidiaries: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>;
                callingLinkedEquityHolderDataPagerCallback: () => void;
                callingLinkedGrantDataPagerCallback: () => void;
                callingLinkedPlansDataPagerCallback: () => void;
                callingLinkedGrantPackageCodesDataPagerCallback: () => void;
                callingLinkedDistributionGroupDataPagerCallback: () => void;
                callingLinkedTransactionDataPagerCallback: () => void;
                callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPagerCallback: () => void;
                callingLinkedNoneDataPagerCallback: () => void;
            };

            public static readonly $inject = [
                "setActions",
                "admin.documentManagement.documentPackages.documentPackageService",
                "package",
                "settings.utilities.lookups.services.lookupService",
                "$q",
                "admin.part.services.enumProvider",
                "admin.documentManagement.documentEnvelopes.enumProvider",
                "admin.transactions.services.enumProvider",
                "uiAlertsService",
                "$state",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                "$uibModal",
                "$scope",
                "admin.grants.services.enumDetailLookup",
            ];

            constructor(
                setActions: (actions: uic.types.ICallbackAction[]) => void,
                private documentPackageService: documentPackages.IDocumentPackageService,
                private existingPackage: documentPackages.IPackageDto,
                private lookupSvc: settings.utilities.lookups.services.ILookupService,
                private $q: ng.IQService,
                private equityHolderEnumProvider: admin.part.services.IEnumProvider,
                private envelopeEnumProvider: documentEnvelopes.IEnumProvider,
                private transactionEnumProvider: admin.transactions.services.IEnumProvider,
                private alertService: uic.UiAlertsService,
                private $state: ng.ui.IStateService,
                private documentEnvelopeService: documentEnvelopes.IDocumentEnvelopeService,
                private $uibModal: ng.ui.bootstrap.IModalService,
                private $scope: ng.IScope,
                private grantEnumProvider: admin.grants.services.IEnumDetailProvider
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
                    linkedGrantPackageCodes: null,
                    callingLinkedGrantPackageCodesDataPagerCallback: null,
                    linkedDistributionGroups: null,
                    callingLinkedDistributionGroupDataPagerCallback: null,
                    linkedTransactions: null,
                    callingLinkedTransactionDataPagerCallback: null,
                    linkedSeedCapitalAcceptanceGrantPackageCodes: null,
                    callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPagerCallback: null,
                    linkedNones: null,
                    callingLinkedNoneDataPagerCallback: null
                };


                let summaryPromise = documentPackageService.getPackageSummary(existingPackage.id)
                    .then(p => {
                        this.vm.package = p.data;

                        $q.all(this.getVmPromises())
                            .finally(() => this.vm.loading = false);
                    });
            }

            private getVmPromises(): ng.IPromise<void>[] {
                var preResolved = this.$q.defer<void>();
                preResolved.resolve();

                if (this.existingPackage.packageTypeDetails.enum === admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance) {
                    if (this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes) {
                        return [this.documentEnvelopeService.getLinkedSeedCapitalAcceptanceGrantPackageCodeSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addSeedCapitalAcceptanceGrantPackageCodeListViewModel();
                                }
                            })
                        ];
                    }
                } else {
                    let eqhPromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedEquityHolders ?
                        this.documentEnvelopeService.getLinkedEquityHolderSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addEquityHolderListViewModel();
                                }
                            }) : preResolved.promise;

                    let grantPromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedGrants ?
                        this.documentEnvelopeService.getLinkedGrantSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addGrantListViewModel();
                                }
                            }) : preResolved.promise;

                    let plansPromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedPlans ?
                        this.documentEnvelopeService.getLinkedPlanSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addPlanListViewModel();
                                }
                            }) : preResolved.promise;

                    let gpcPromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedGrantPackageCodes ?
                        this.documentEnvelopeService.getLinkedGrantPackageCodeSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addGrantPackageCodesListViewModel();
                                }
                            }) : preResolved.promise;

                    let distGroupPromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedDistributionGroups ?
                        this.documentEnvelopeService.getLinkedDistributionGroupSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addDistributionGroupListViewModel();
                                }
                            }) : preResolved.promise;

                    let transactionPromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedTransactions ?
                        this.documentEnvelopeService.getLinkedTransactionSummaries(this.existingPackage.id, 1, 1, null, null)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addTransactionListViewModel();
                                }
                            }) : preResolved.promise;

                    let linkedNonePromise = this.vm.package.linkedTypeDetails?.enum === admin.documentManagement.recipients.RecipientDynamicType.LinkedNone ?
                        this.documentEnvelopeService.getLinkedNoneSummaries(this.existingPackage.id)
                            .then(r => {
                                if (r.data.length > 0) {
                                    this.addLinkedNoneListViewModel();
                                }
                            }) : preResolved.promise;

                    return [eqhPromise, grantPromise, plansPromise, gpcPromise, distGroupPromise, transactionPromise, linkedNonePromise];
                }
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
                            disabled: () => !this.vm.linkedEquityHolder.selectedrows.length
                                || this.vm.linkedEquityHolder.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedEquityHolder.selectedrows, this.vm.linkedEquityHolder.spinnerstatus).then(() => this.vm.callingLinkedEquityHolderDataPagerCallback()),
                            disabled: () => !this.vm.linkedEquityHolder.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedEquityHolder.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("envelopeCode"), visible: true, type: "numberStr" },
                        { displayName: "NAME", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("displayName"), visible: true },
                        { displayName: "PARTICIPANT ID", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("equityHolderCode"), visible: true },
                        {
                            displayName: "RELATIONSHIP", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("relationshipToCompanyEnumDetail") + "." +
                                nameof<IEnumDetail<admin.part.services.EquityHolderRelationship>>("description"),
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: "PARTICIPANT STATUS", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("equityHolderStatusEnumDetail") + "." +
                                nameof<IEnumDetail<admin.part.services.EquityHolderStatus>>("description"),
                            visible: true, filter: { type: "select" }
                        },
                        { displayName: "HIRE DATE", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("hireDate"), cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                        { displayName: "TERMINATION DATE", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("terminationDate"), cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                        { displayName: "JOB TITLE", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("jobTitle"), visible: false, filter: { type: "select" } },
                        { displayName: "DEPARTMENT", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("department"), visible: false, filter: { type: "select" } },
                        { displayName: "EXPERIENCE GROUP", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("experienceGroup"), visible: false, filter: { type: "select" } },
                        { displayName: "SUBSIDIARY", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("subsidiary"), visible: false, filter: { type: "select" } },
                        {
                            displayName: "STATUS", field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("statusEnumDetail") + "." +
                                nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>('statusDate'),
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                    ],
                    serverfilterpromise: this.$q.all([
                        this.vm.departments,
                        this.vm.jobTitles,
                        this.vm.experienceGroups,
                        this.vm.subsidiaries
                    ]).then(p => {
                        return [
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("department"),
                                value: p[0].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("jobTitle"),
                                value: p[1].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("experienceGroup"),
                                value: p[2].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("subsidiary"),
                                value: p[3].data.lookupValues.map(lv => lv.value)
                            },
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("relationshipToCompanyEnumDetail") + "." + nameof<IEnumDetail<admin.part.services.EquityHolderRelationship>>("description"),
                                value: _.values(this.equityHolderEnumProvider.equityHolderRelationship).map(e => e.description)
                            },
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("equityHolderStatusEnumDetail") + "." + nameof<IEnumDetail<admin.part.services.EquityHolderStatus>>("description"),
                                value: _.values(this.equityHolderEnumProvider.equityHolderStatus).map(e => e.description)
                            },
                            {
                                id: nameof<documentEnvelopes.ILinkedEquityHolderSummaryDto>("statusEnumDetail") + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                                value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                            }
                        ];
                    }),
                    spinnerstatus: { active: false },
                    datapager: this.equityHolderDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedEquityHolderDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedEquityHolderEnvelopeValidations(this.existingPackage.id, e.entityId), this.vm.linkedEquityHolder.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedEquityHolderSummaries(this.existingPackage.id, 1, 1, {
                                department: undefined,
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                equityHolderStatus: undefined,
                                experienceGroup: undefined,
                                hireDate: undefined,
                                jobTitle: undefined,
                                relationshipToCompany: undefined,
                                status: undefined,
                                statusDate: undefined,
                                subsidiary: undefined,
                                terminationDate: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId],
                                linkType: [e.linkTypeEnumDetail.enum],
                            }, null), this.vm.linkedEquityHolder.spinnerstatus)
                };
            }

            private equityHolderDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedEquityHolderSummaryDto[]> {
                this.vm.linkedEquityHolder.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedEquityHolderSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedEquityHolderFilter(filters),
                    this.getLinkedEquityHolderSort(sort));
                promise
                    .then(r => r.data.forEach(d => {
                        d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                    }))
                    .finally(() => {
                        this.vm.linkedEquityHolder.spinnerstatus.active = false;
                    });

                return promise;
            }

            private getLinkedEquityHolderFilter(filters: any): documentEnvelopes.ILinkedEquityHolderSummaryFilter {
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
                    envelopeCode: filters['envelopeCode'],
                    entityId: undefined,
                    envelopeId: undefined,
                    linkType: undefined,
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
                this.documentEnvelopeService.releaseEquityHolderEnvelopes(this.vm.package.id, this.vm.linkedEquityHolder.selectedrows)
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
                            disabled: () => !this.vm.linkedGrants.selectedrows.length
                                || this.vm.linkedGrants.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedGrants.selectedrows, this.vm.linkedGrants.spinnerstatus).then(() => this.vm.callingLinkedGrantDataPagerCallback()),
                            disabled: () => !this.vm.linkedGrants.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedGrants.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("envelopeCode"), visible: true, type: "numberStr", },
                        { displayName: "NAME", field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("displayName"), visible: true },
                        { displayName: "PARTICIPANT ID", field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("equityHolderCode"), visible: true },
                        { displayName: "GRANT NUMBER", field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("grantNumber"), visible: true },
                        { displayName: 'GRANT TYPE', field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantType'), visible: true, filter: { type: 'select' }, },
                        { displayName: 'GRANT DATE', field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: 'GRANT STATUS', field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantStatus'), visible: true, filter: { type: 'select' }, },
                        { displayName: "PLAN", field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("planName"), visible: false },
                        { displayName: 'GRANT PACKAGE CODE', field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantPackageCode'), visible: true, filter: { type: 'select' } },
                        {
                            displayName: "STATUS", field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("statusEnumDetail") + "." +
                                nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('statusDate'),
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                    ],
                    serverfilterpromise: this.$q.all([gpcPromise])
                        .then(r => {
                            return [
                                {
                                    id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("statusEnumDetail") + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                                    value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                                },
                                {
                                    id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("grantType"),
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
                                    id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("grantPackageCode"),
                                    value: r[0].data.lookupValues.map(lv => lv.value)
                                },
                                {
                                    id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("grantStatus"),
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
                    callingDataPager: this.callingLinkedGrantDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedGrantEnvelopeValidations(this.existingPackage.id, e.entityId, e.linkTypeEnumDetail.enum), this.vm.linkedGrants.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedGrantSummaries(this.existingPackage.id, 1, 1, {
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                grantDate: undefined,
                                grantNumber: undefined,
                                grantPackageCode: undefined,
                                grantStatus: undefined,
                                grantType: undefined,
                                linkType: [e.linkTypeEnumDetail.enum],
                                planId: undefined,
                                planName: undefined,
                                status: undefined,
                                statusDate: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId]
                            }, null), this.vm.linkedGrants.spinnerstatus)
                };
            }

            private grantDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedGrantSummaryDto[]> {
                this.vm.linkedGrants.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedGrantSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedGrantsFilter(filters),
                    this.getLinkedGrantsSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.grantDate = d.grantDate == null ? null : new Date(d.grantDate);
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                }));
                promise.finally(() => {
                    this.vm.linkedGrants.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedGrantsFilter(filters: any): documentEnvelopes.ILinkedGrantSummaryFilter {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    displayName: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('displayName')],
                    equityHolderCode: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('equityHolderCode')],
                    status: _.values(this.envelopeEnumProvider.envelopeStatus).filter(s => {
                        let f = filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('statusEnumDetail') + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>('description')];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    statusDate: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('statusDate')],
                    grantDate: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantDate')],
                    grantNumber: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantNumber')],
                    grantStatus: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantStatus')],
                    grantType: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantType')],
                    planId: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('planId')],
                    planName: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('planName')],
                    envelopeCode: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('envelopeCode')],
                    grantPackageCode: filters[nameof<documentEnvelopes.ILinkedGrantSummaryDto>('grantPackageCode')],
                    entityId: undefined,
                    envelopeId: undefined,
                    linkType: undefined,
                };
            }

            private getLinkedGrantsSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                if (sort.sortColumn == nameof<documentEnvelopes.ILinkedGrantSummaryDto>('statusEnumDetail') + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>('description')) {
                    return {
                        sortColumn: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('status'),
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
                this.documentEnvelopeService.releaseGrantEnvelopes(this.vm.package.id, this.vm.linkedGrants.selectedrows)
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

            // Plans
            private addPlanListViewModel() {
                let defer = this.$q.defer<uic.types.IListPageServerFilter[]>();
                defer.resolve([
                    {
                        id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("statusEnumDetail") + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                        value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                    },
                    {
                        id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("grantType"),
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
                        id: nameof<documentEnvelopes.ILinkedGrantSummaryDto>("grantStatus"),
                        value: _.sortBy([
                            admin.grants.GrantStatus.Active,
                            admin.grants.GrantStatus.Inactive,
                            admin.grants.GrantStatus.Pending,
                            admin.grants.GrantStatus.Repriced,
                        ], gs => gs)
                    }
                ]);

                this.vm.linkedPlans = {
                    actionlist: [
                        {
                            action: this.releaseSelectedPlans.bind(this),
                            disabled: () => !this.vm.linkedPlans.selectedrows.length
                                || this.vm.linkedPlans.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedPlans.selectedrows, this.vm.linkedPlans.spinnerstatus).then(() => this.vm.callingLinkedPlansDataPagerCallback()),
                            disabled: () => !this.vm.linkedPlans.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedPlans.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    callingDataPager: this.callingLinkedPlanDataPager.bind(this),
                    columndefs:
                        this.existingPackage.packageType === documentPackages.PackageType.ExerciseAgreement ? [
                            { displayName: "ENVELOPE CODE", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("envelopeCode"), visible: true, type: "numberStr" },
                            { displayName: "PLAN ID", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("planSequenceNumber"), visible: true },
                            { displayName: "PLAN", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("planName"), visible: true },
                            { displayName: "NAME", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("displayName"), visible: true },
                            { displayName: "PARTICIPANT ID", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("equityHolderCode"), visible: true },
                            { displayName: "GRANT NUMBER", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("grantNumber"), visible: true },
                            { displayName: 'GRANT DATE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { displayName: 'GRANT TYPE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantType'), visible: false, filter: { type: 'select' } },
                            { displayName: 'GRANT STATUS', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantStatus'), visible: false, filter: { type: 'select' } },
                            { displayName: "EVENT TYPE", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("transactionType"), visible: true },
                            { displayName: 'EVENT DATE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                            { displayName: 'EVENT STATUS', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionStatus'), visible: true },
                            { displayName: 'EVENT SHARES', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionShares'), visible: true },
                            { displayName: 'EXERCISE SEQUENCE NUMBER', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionSequenceNumber'), visible: true },
                            {
                                displayName: "STATUS", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("statusEnumDetail") + "." +
                                    nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                                visible: true, filter: { type: "select" }
                            },
                            {
                                displayName: 'STATUS DATE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('statusDate'),
                                visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                            },
                        ] :
                            [
                                { displayName: "ENVELOPE CODE", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("envelopeCode"), visible: true, type: "numberStr" },
                                { displayName: "PLAN ID", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("sequenceNumber"), visible: true },
                                { displayName: "PLAN", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("planName"), visible: true },
                                { displayName: "NAME", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("displayName"), visible: true },
                                { displayName: "PARTICIPANT ID", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("equityHolderCode"), visible: true },
                                { displayName: "GRANT NUMBER", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("grantNumber"), visible: true },
                                { displayName: 'GRANT DATE', field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                                { displayName: 'GRANT TYPE', field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantType'), visible: false, filter: { type: 'select' } },
                                { displayName: 'GRANT STATUS', field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantStatus'), visible: false, filter: { type: 'select' } },

                                {
                                    displayName: "STATUS", field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>("statusEnumDetail") + "." +
                                        nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                                    visible: true, filter: { type: "select" }
                                },
                                {
                                    displayName: 'STATUS DATE', field: nameof<documentEnvelopes.ILinkedPlanSummaryDto>('statusDate'),
                                    visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                                },
                            ],
                    datapager: this.planDatapager.bind(this),
                    name: "Signature Documents",
                    serverfilterpromise: defer.promise,
                    spinnerstatus: {
                        active: true
                    },
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedPlanEnvelopeValidations(this.existingPackage.id, e.entityId, e.linkTypeEnumDetail.enum), this.vm.linkedPlans.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedPlanSummaries(this.existingPackage.id, 1, 1, {
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                grantDate: undefined,
                                grantNumber: undefined,
                                grantPackageCode: undefined,
                                grantStatus: undefined,
                                grantType: undefined,
                                planId: undefined,
                                planName: undefined,
                                status: undefined,
                                statusDate: undefined,
                                sequenceNumber: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId],
                                linkType: [e.linkTypeEnumDetail.enum],
                            }, null), this.vm.linkedPlans.spinnerstatus)
                };

                this.vm.linkedPlans.columndefs.forEach(x => {
                    if (["EVENT TYPE", "EVENT DATE", "EVENT STATUS", "EVENT SHARES", "EXERCISE SEQUENCE NUMBER"].includes(x.displayName)) {
                        if (this.existingPackage.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement) {
                            x.visible = true;
                        }
                        else {
                            x.visible = false;
                        }
                    }

                    if (x.displayName === "PLAN ID" && this.existingPackage.packageType === admin.documentManagement.documentPackages.PackageType.ExerciseAgreement) {
                        x.visible = false;
                    }
                });
            }

            private planDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedPlanSummaryDto[]> {
                this.vm.linkedPlans.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedPlanSummaries(this.existingPackage.id, pageSize, pageNum,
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

            private getLinkedPlansFilter(filters: any): documentEnvelopes.ILinkedPlanSummaryFilter {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    displayName: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('displayName')],
                    equityHolderCode: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('equityHolderCode')],
                    status: _.values(this.envelopeEnumProvider.envelopeStatus).filter(s => {
                        let f = filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('statusEnumDetail') + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>('description')];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    statusDate: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('statusDate')],
                    grantDate: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantDate')],
                    grantNumber: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantNumber')],
                    grantStatus: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantStatus')],
                    grantType: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantType')],
                    planId: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('planId')],
                    planName: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('planName')],
                    sequenceNumber: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('sequenceNumber')],
                    envelopeCode: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('envelopeCode')],
                    grantPackageCode: filters[nameof<documentEnvelopes.ILinkedPlanSummaryDto>('grantPackageCode')],
                    entityId: undefined,
                    envelopeId: undefined,
                    linkType: undefined,
                };
            }

            private getLinkedPlansSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                if (sort.sortColumn == nameof<documentEnvelopes.ILinkedPlanSummaryDto>('statusEnumDetail') + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>('description')) {
                    return {
                        sortColumn: nameof<documentEnvelopes.ILinkedPlanSummaryDto>('status'),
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
                this.documentEnvelopeService.releasePlanEnvelopes(this.vm.package.id, this.vm.linkedPlans.selectedrows)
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

            // Grant Package Codes
            private addGrantPackageCodesListViewModel() {
                let gpcPromise = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode);

                this.vm.linkedGrantPackageCodes = {
                    actionlist: [
                        {
                            action: this.releaseSelectedGrantPackageCodes.bind(this),
                            disabled: () => !this.vm.linkedGrantPackageCodes.selectedrows.length
                                || this.vm.linkedGrantPackageCodes.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedGrantPackageCodes.selectedrows, this.vm.linkedGrantPackageCodes.spinnerstatus).then(() => this.vm.callingLinkedGrantPackageCodesDataPagerCallback()),
                            disabled: () => !this.vm.linkedGrantPackageCodes.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedGrantPackageCodes.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs:
                        this.existingPackage.packageType === documentPackages.PackageType.ExerciseAgreement ? [{ displayName: "ENVELOPE CODE", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("envelopeCode"), visible: true, type: "numberStr", },
                        { displayName: 'GRANT PACKAGE CODE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantPackageCode'), visible: true, filter: { type: 'select' } },
                        { displayName: "NAME", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("displayName"), visible: true },
                        { displayName: "PARTICIPANT ID", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("equityHolderCode"), visible: true },
                        { displayName: "GRANT NUMBER", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("grantNumber"), visible: true },
                        { displayName: 'GRANT TYPE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantType'), visible: true, filter: { type: 'select' }, },
                        { displayName: 'GRANT DATE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: 'GRANT STATUS', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('grantStatus'), visible: true, filter: { type: 'select' }, },
                        { displayName: "EVENT TYPE", field: nameOfChain<documentEnvelopes.ILinkedTransactionSummaryDto>(null).prop('transactionTypeDetail').chain('description').name, visible: true },
                        { displayName: 'EVENT DATE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: 'EVENT STATUS', field: nameOfChain<documentEnvelopes.ILinkedTransactionSummaryDto>(null).prop('transactionStatusDetail').chain('description').name, visible: true },
                        { displayName: 'EVENT SHARES', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionShares'), visible: true },
                        { displayName: 'EXERCISE SEQUENCE NUMBER', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('transactionSequenceNumber'), visible: true },
                        { displayName: "PLAN", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("planName"), visible: false },
                        {
                            displayName: "STATUS", field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("statusEnumDetail") + "." +
                                nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>('statusDate'),
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                        ] :
                            [
                                { displayName: "ENVELOPE CODE", field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("envelopeCode"), visible: true, type: "numberStr", },
                                { displayName: 'GRANT PACKAGE CODE', field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantPackageCode'), visible: true, filter: { type: 'select' } },
                                { displayName: "NAME", field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("displayName"), visible: true },
                                { displayName: "PARTICIPANT ID", field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("equityHolderCode"), visible: true },
                                { displayName: "GRANT NUMBER", field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("grantNumber"), visible: true },
                                { displayName: 'GRANT TYPE', field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantType'), visible: true, filter: { type: 'select' }, },
                                { displayName: 'GRANT DATE', field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantDate'), visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                                { displayName: 'GRANT STATUS', field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantStatus'), visible: true, filter: { type: 'select' }, },
                                { displayName: "PLAN", field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("planName"), visible: false },
                                {
                                    displayName: "STATUS", field: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("statusEnumDetail") + "." +
                                        nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                                    visible: true, filter: { type: "select" }
                                },
                                {
                                    displayName: 'STATUS DATE', field: nameof<documentEnvelopes.ILinkedGrantSummaryDto>('statusDate'),
                                    visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                                },
                            ],
                    serverfilterpromise: this.$q.all([gpcPromise])
                        .then(r => {
                            return [
                                {
                                    id: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("statusEnumDetail") + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                                    value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                                },
                                {
                                    id: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("grantType"),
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
                                    id: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("grantPackageCode"),
                                    value: r[0].data.lookupValues.map(lv => lv.value)
                                },
                                {
                                    id: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>("grantStatus"),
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
                    datapager: this.grantPackageCodeDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedGrantPackageCodesDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedGrantPackageCodeEnvelopeValidations(this.existingPackage.id, e.entityId, e.linkTypeEnumDetail.enum), this.vm.linkedGrantPackageCodes.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedGrantPackageCodeSummaries(this.existingPackage.id, 1, 1, {
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                grantDate: undefined,
                                grantNumber: undefined,
                                grantPackageCode: undefined,
                                grantStatus: undefined,
                                grantType: [e.grantType],
                                planId: undefined,
                                planName: undefined,
                                status: undefined,
                                statusDate: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId],
                                linkType: [e.linkTypeEnumDetail.enum],
                            }, null), this.vm.linkedGrantPackageCodes.spinnerstatus)
                };
            }

            private grantPackageCodeDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto[]> {
                this.vm.linkedGrantPackageCodes.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedGrantPackageCodeSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedGrantPackageCodesFilter(filters),
                    this.getLinkedGrantPackageCodesSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.grantDate = d.grantDate == null ? null : new Date(d.grantDate);
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                }));
                promise.finally(() => {
                    this.vm.linkedGrantPackageCodes.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedGrantPackageCodesFilter(filters: any): documentEnvelopes.ILinkedGrantPackageCodeSummaryFilter {
                if (filters === undefined || filters == null) {
                    return null;
                }

                return {
                    displayName: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('displayName')],
                    equityHolderCode: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('equityHolderCode')],
                    status: _.values(this.envelopeEnumProvider.envelopeStatus).filter(s => {
                        let f = filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('statusEnumDetail') + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>('description')];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    statusDate: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('statusDate')],
                    grantDate: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantDate')],
                    grantNumber: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantNumber')],
                    grantStatus: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantStatus')],
                    grantType: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantType')],
                    planId: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('planId')],
                    planName: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('planName')],
                    envelopeCode: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('envelopeCode')],
                    grantPackageCode: filters[nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('grantPackageCode')],
                    entityId: undefined,
                    envelopeId: undefined,
                    linkType: undefined,
                };
            }

            private getLinkedGrantPackageCodesSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                if (sort.sortColumn == nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('statusEnumDetail') + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>('description')) {
                    return {
                        sortColumn: nameof<documentEnvelopes.ILinkedGrantPackageCodeSummaryDto>('status'),
                        sortDescending: sort.sortDescending
                    };
                }

                return {
                    sortDescending: sort.sortDescending,
                    sortColumn: sort.sortColumn
                }
            }

            private releaseSelectedGrantPackageCodes() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedGrantPackageCodes.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedGrantPackageCodes.spinnerstatus.active = true;
                this.documentEnvelopeService.releaseGrantPackageCodeEnvelopes(this.vm.package.id, this.vm.linkedGrantPackageCodes.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedGrantPackageCodesDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedGrantPackageCodes.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedGrantPackageCodesDataPager(fn: () => void) {
                this.vm.callingLinkedGrantPackageCodesDataPagerCallback = fn;
            }

            // Distribution Groups
            private addDistributionGroupListViewModel() {
                this.vm.jobTitles = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.JobTitle);

                this.vm.linkedDistributionGroups = {
                    actionlist: [
                        {
                            action: this.releaseSelectedDistributionGroups.bind(this),
                            disabled: () => !this.vm.linkedDistributionGroups.selectedrows.length
                                || this.vm.linkedDistributionGroups.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedDistributionGroups.selectedrows, this.vm.linkedDistributionGroups.spinnerstatus).then(() => this.vm.callingLinkedDistributionGroupDataPagerCallback()),
                            disabled: () => !this.vm.linkedDistributionGroups.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedDistributionGroups.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('envelopeCode').name, visible: true, type: "numberStr", },
                        { displayName: "NAME", field: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('displayName').name, visible: true },
                        { displayName: "COMPANY", field: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('companyName').name, visible: true },
                        { displayName: "TITLE", field: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('title').name, visible: true, type: 'string', filter: { type: 'select' } },
                        {
                            displayName: "STATUS", field: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('statusEnumDetail').chain('description').name,
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('statusDate').name,
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                    ],
                    serverfilterpromise: this.$q.all([this.vm.jobTitles])
                        .then(r => {
                            return [
                                {
                                    id: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('statusEnumDetail').chain('description').name,
                                    value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                                },
                                {
                                    id: nameOfChain(this.vm).prop('linkedDistributionGroups').prop('selectedrows').prop(0).prop('title').name,
                                    value: r[0].data.lookupValues.map(lv => lv.value)
                                },
                            ]
                        }),
                    spinnerstatus: { active: false },
                    datapager: this.distributionGroupsDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedDistributionGroupsDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedDistributionGroupEnvelopeValidations(this.existingPackage.id, e.entityId), this.vm.linkedDistributionGroups.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedDistributionGroupSummaries(this.existingPackage.id, 1, 1, {
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                status: undefined,
                                statusDate: undefined,
                                companyName: undefined,
                                title: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId],
                                linkType: [e.linkTypeEnumDetail.enum],
                            }, null), this.vm.linkedDistributionGroups.spinnerstatus)
                };
            }

            private distributionGroupsDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedDistributionGroupSummaryDto[]> {
                this.vm.linkedDistributionGroups.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedDistributionGroupSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedDistributionGroupsFilter(filters),
                    this.getLinkedDistributionGroupsSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                }));
                promise.finally(() => {
                    this.vm.linkedDistributionGroups.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedDistributionGroupsFilter(filters: any): documentEnvelopes.ILinkedDistributionGroupSummaryFilter {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    displayName: filters[nameof<documentEnvelopes.ILinkedDistributionGroupSummaryDto>('displayName')],
                    status: _.values(this.envelopeEnumProvider.envelopeStatus).filter(s => {
                        let f = filters[nameOfChain<documentEnvelopes.ILinkedDistributionGroupSummaryDto>().prop('statusEnumDetail').chain('description').name];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    statusDate: filters[nameof<documentEnvelopes.ILinkedDistributionGroupSummaryDto>('statusDate')],
                    envelopeCode: filters[nameof<documentEnvelopes.ILinkedDistributionGroupSummaryDto>('envelopeCode')],
                    companyName: filters[nameof<documentEnvelopes.ILinkedDistributionGroupSummaryDto>('companyName')],
                    entityId: undefined,
                    equityHolderCode: undefined,
                    title: filters[nameof<documentEnvelopes.ILinkedDistributionGroupSummaryDto>('title')],
                    envelopeId: undefined,
                    linkType: undefined,
                };
            }

            private getLinkedDistributionGroupsSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                if (sort.sortColumn === nameOfChain<documentEnvelopes.ILinkedDistributionGroupSummaryDto>().prop('statusEnumDetail').chain('description').name) {
                    return {
                        sortColumn: nameOfChain<documentEnvelopes.ILinkedDistributionGroupSummaryDto>().prop('status').name,
                        sortDescending: sort.sortDescending
                    };
                }

                return {
                    sortDescending: sort.sortDescending,
                    sortColumn: sort.sortColumn
                }
            }

            private releaseSelectedDistributionGroups() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedDistributionGroups.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedDistributionGroups.spinnerstatus.active = true;
                this.documentEnvelopeService.releaseDistributionGroupEnvelopes(this.vm.package.id, this.vm.linkedDistributionGroups.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedDistributionGroupDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedDistributionGroups.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedDistributionGroupsDataPager(fn: () => void) {
                this.vm.callingLinkedDistributionGroupDataPagerCallback = fn;
            }

            // Transactions
            private addTransactionListViewModel() {
                let defer = this.$q.defer<uic.types.IListPageServerFilter[]>();
                defer.resolve([
                    {
                        id: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("statusEnumDetail") + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                        value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                    },
                    {
                        id: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("grantType"),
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
                            admin.grants.AwardType.CPSUM,
                            admin.grants.AwardType.PIU
                        ], at => at),
                    },
                    {
                        id: nameof<documentEnvelopes.ILinkedTransactionSummaryDto>("grantStatus"),
                        value: _.sortBy([
                            admin.grants.GrantStatus.Active,
                            admin.grants.GrantStatus.Inactive,
                            admin.grants.GrantStatus.Pending,
                            admin.grants.GrantStatus.Repriced,
                        ], gs => gs)
                    },
                    {
                        id: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionTypeDetail").chain('description').name,
                        value: _.sortBy(_.values(this.transactionEnumProvider.transactionTypes).map(x => x.description), x => x)
                    },
                    {
                        id: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('transactionStatusDetail').chain('description').name,
                        value: _.sortBy(_.values(this.transactionEnumProvider.transactionStatuses).map(x => x.description), x => x)
                    }
                ]);

                this.vm.linkedTransactions = {
                    actionlist: [
                        {
                            action: this.releaseSelectedTransactions.bind(this),
                            disabled: () => !this.vm.linkedTransactions.selectedrows.length
                                || this.vm.linkedTransactions.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedTransactions.selectedrows, this.vm.linkedTransactions.spinnerstatus).then(() => this.vm.callingLinkedTransactionDataPagerCallback()),
                            disabled: () => !this.vm.linkedTransactions.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedTransactions.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('envelopeCode').name, visible: true, type: "numberStr", },
                        { displayName: "NAME", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('displayName').name, visible: true },
                        { displayName: "PARTICIPANT ID", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("equityHolderCode").name, visible: true },
                        { displayName: "GRANT NUMBER", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("grantNumber").name, visible: true },
                        { displayName: 'GRANT TYPE', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('grantType').name, visible: true, filter: { type: 'select' }, },
                        { displayName: 'GRANT DATE', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('grantDate').name, visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: "EVENT TYPE", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionTypeDetail").chain('description').name, visible: true, filter: { type: "select" } },
                        { displayName: 'EVENT STATUS', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('transactionStatusDetail').chain('description').name, visible: true, filter: { type: "select" } },
                        { displayName: 'EVENT DATE', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('transactionDate').name, visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        { displayName: 'EVENT SHARES', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('transactionShares').name, visible: true, type: "number" },
                        { displayName: "PLAN", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("planName").name, visible: false },
                        { displayName: 'GRANT PACKAGE CODE', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('grantPackageCode').name, visible: false, filter: { type: 'select' } },
                        {
                            displayName: "STATUS", field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name,
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop('statusDate').name,
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                    ],
                    serverfilterpromise: defer.promise,
                    spinnerstatus: { active: false },
                    datapager: this.transactionDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedTransactionDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedTransactionEnvelopeValidations(this.existingPackage.id, e.entityId, e.linkTypeEnumDetail.enum), this.vm.linkedTransactions.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedTransactionSummaries(this.existingPackage.id, 1, 1, {
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                grantDate: undefined,
                                grantNumber: undefined,
                                grantPackageCode: undefined,
                                grantStatus: undefined,
                                grantType: undefined,
                                planId: undefined,
                                planName: undefined,
                                status: undefined,
                                statusDate: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId],
                                transactionDate: undefined,
                                transactionSequenceNumber: undefined,
                                transactionShares: undefined,
                                transactionStatus: undefined,
                                transactionType: undefined,
                                linkType: [e.linkTypeEnumDetail.enum],
                            }, null), this.vm.linkedTransactions.spinnerstatus)
                };
            }

            private transactionDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedTransactionSummaryDto[]> {
                this.vm.linkedTransactions.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedTransactionSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedTransactionsFilter(filters),
                    this.getLinkedTransactionsSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                    d.grantDate = new Date(d.grantDate);
                    d.transactionDate = d.transactionDate == null ? null : new Date(d.transactionDate);
                }));
                promise.finally(() => {
                    this.vm.linkedTransactions.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedTransactionsFilter(filters: any): documentEnvelopes.ILinkedTransactionSummaryFilterDto {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    displayName: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("displayName").name],
                    equityHolderCode: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("equityHolderCode").name],
                    status: this.enumFilter(this.envelopeEnumProvider.envelopeStatus, filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name]),
                    statusDate: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("statusDate").name],
                    envelopeId: undefined,
                    entityId: undefined,
                    envelopeCode: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("envelopeCode").name],
                    transactionDate: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionDate").name],
                    transactionSequenceNumber: undefined,
                    transactionShares: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionShares").name],
                    transactionStatus: this.enumFilter(this.transactionEnumProvider.transactionStatuses, filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionStatusDetail").chain('description').name]),
                    transactionType: this.enumFilter(this.transactionEnumProvider.transactionTypes, filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionTypeDetail").chain('description').name]),
                    grantDate: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("grantDate").name],
                    grantNumber: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("grantNumber").name],
                    grantPackageCode: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("grantPackageCode").name],
                    grantStatus: undefined,
                    grantType: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("grantType").name],
                    planId: undefined,
                    planName: filters[nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("planName").name],
                    linkType: undefined,
                };
            }

            private getLinkedTransactionsSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                if (sort.sortColumn == nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("status").name,
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionStatusDetail").chain('description').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionStatus").name,
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionTypeDetail").chain('description').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('linkedTransactions').prop('selectedrows').prop(0).prop("transactionType").name,
                        sortDescending: sort.sortDescending
                    };
                }

                return {
                    sortDescending: sort.sortDescending,
                    sortColumn: sort.sortColumn
                }
            }

            private releaseSelectedTransactions() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedTransactions.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedTransactions.spinnerstatus.active = true;
                this.documentEnvelopeService.releaseTransactionEnvelopes(this.vm.package.id, this.vm.linkedTransactions.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedTransactionDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedTransactions.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedTransactionDataPager(fn: () => void) {
                this.vm.callingLinkedTransactionDataPagerCallback = fn;
            }

            // Seed Capital Acceptance - Grant Package Code
            private addSeedCapitalAcceptanceGrantPackageCodeListViewModel() {
                let gpcPromise: ng.IPromise<uic.types.IListPageServerFilter[]> = this.lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.GrantPackageCode)
                    .then(r => {
                        return [
                            {
                                id: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('grantPackageCode').name,
                                value: r.data.lookupValues.map(x => x.value)
                            },
                            {
                                id: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('grantActionSetupDetail').chain('description').name,
                                value: _.values(this.grantEnumProvider.grantActionSetup).map(x => x.description)
                            },
                            {
                                id: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('statusEnumDetail').chain('description').name,
                                value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                            },
                        ];
                    });

                this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes = {
                    actionlist: [
                        {
                            action: this.releaseSelectedSeedCapitalAcceptanceGrantPackageCodes.bind(this),
                            disabled: () => !this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.selectedrows.length
                                || this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.selectedrows, this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus).then(() => this.vm.callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPagerCallback()),
                            disabled: () => !this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('envelopeCode').name, visible: true, type: "numberStr", },
                        { displayName: 'GRANT PACKAGE CODE', field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('grantPackageCode').name, visible: true, filter: { type: 'select' } },
                        { displayName: 'GRANT ACTION SETUP', field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('grantActionSetupDetail').chain('description').name, visible: true, filter: { type: 'select' } },
                        { displayName: "NAME", field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('displayName').name, visible: true },
                        { displayName: "PARTICIPANT ID", field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("equityHolderCode").name, visible: true },
                        { displayName: 'SEED CAPITAL ID', field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('debtIdNumber').name, visible: true, type: "number" },
                        { displayName: "SECURITY NAME", field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('securityName').name, visible: true },
                        {
                            displayName: 'ISSUE DATE', field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('issueDate').name,
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                        { displayName: 'PRINCIPAL ISSUED', field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('debtIssued').name, visible: true, type: "number" },
                        { displayName: "COVNERSION SECURITY", field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('conversionSecurityName').name, visible: false },
                        {
                            displayName: "STATUS", field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name,
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop('statusDate').name,
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                    ],
                    serverfilterpromise: gpcPromise,
                    spinnerstatus: { active: false },
                    datapager: this.SeedCapitalAcceptanceGrantPackageCodeDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(this.existingPackage.id, e.entityId), this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus) :
                            this.goToEnvelopeDetailPromise(this.documentEnvelopeService.getLinkedSeedCapitalAcceptanceGrantPackageCodeSummaries(this.existingPackage.id, 1, 1, {
                                displayName: undefined,
                                envelopeCode: undefined,
                                equityHolderCode: undefined,
                                grantPackageCode: undefined,
                                status: undefined,
                                statusDate: undefined,
                                entityId: undefined,
                                envelopeId: [e.envelopeId],
                                conversionSecurityName: undefined,
                                debtIdNumber: undefined,
                                debtIssued: undefined,
                                grantActionSetup: undefined,
                                issueDate: undefined,
                                securityName: undefined,
                                linkType: [e.linkTypeEnumDetail.enum],
                            }, null), this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus)
                };
            }

            private SeedCapitalAcceptanceGrantPackageCodeDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryDto[]> {
                this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedSeedCapitalAcceptanceGrantPackageCodeSummaries(this.existingPackage.id, pageSize, pageNum,
                    this.getLinkedSeedCapitalAcceptanceGrantPackageCodesFilter(filters),
                    this.getLinkedSeedCapitalAcceptanceGrantPackageCodesSort(sort));
                promise.then(r => r.data.forEach(d => {
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                    d.issueDate = d.issueDate == null ? null : new Date(d.issueDate);
                }));
                promise.finally(() => {
                    this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus.active = false;
                });

                return promise;
            }

            private getLinkedSeedCapitalAcceptanceGrantPackageCodesFilter(filters: any): documentEnvelopes.ILinkedSeedCapitalAcceptanceGrantPackageCodeSummaryFilterDto {
                if (filters === undefined || filters == null) {
                    return null;
                }
                return {
                    displayName: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("displayName").name],
                    equityHolderCode: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("equityHolderCode").name],
                    status: this.enumFilter(this.envelopeEnumProvider.envelopeStatus, filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name]),
                    statusDate: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("statusDate").name],
                    envelopeId: undefined,
                    entityId: undefined,
                    envelopeCode: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("envelopeCode").name],
                    conversionSecurityName: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("conversionSecurityName").name],
                    debtIssued: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("debtIssued").name],
                    grantActionSetup: this.enumFilter(this.grantEnumProvider.grantActionSetup, filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("grantActionSetupDetail").chain('description').name]),
                    issueDate: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("issueDate").name],
                    securityName: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("securityName").name],
                    debtIdNumber: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("debtIdNumber").name],
                    grantPackageCode: filters[nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("grantPackageCode").name],
                    linkType: undefined,
                };
            }

            private getLinkedSeedCapitalAcceptanceGrantPackageCodesSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                if (sort.sortColumn == nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("status").name,
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("grantActionSetupDetail").chain('description').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('linkedSeedCapitalAcceptanceGrantPackageCodes').prop('selectedrows').prop(0).prop("grantActionSetup").name,
                        sortDescending: sort.sortDescending
                    };
                }

                return {
                    sortDescending: sort.sortDescending,
                    sortColumn: sort.sortColumn
                }
            }

            private releaseSelectedSeedCapitalAcceptanceGrantPackageCodes() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus.active = true;
                this.documentEnvelopeService.releaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(this.vm.package.id, this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.selectedrows)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedSeedCapitalAcceptanceGrantPackageCodes.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPager(fn: () => void) {
                this.vm.callingLinkedSeedCapitalAcceptanceGrantPackageCodeDataPagerCallback = fn;
            }

            // Linked None
            private addLinkedNoneListViewModel() {
                let defer = this.$q.defer<uic.types.IListPageServerFilter[]>();
                defer.resolve([
                    {
                        id: nameof<documentEnvelopes.ILinkedRecipientSummaryDto>("statusEnumDetail") + "." + nameof<IEnumDetail<documentEnvelopes.EnvelopeStatus>>("description"),
                        value: _.values(this.envelopeEnumProvider.envelopeStatus).map(e => e.description)
                    },
                ]);

                this.vm.linkedNones = {
                    actionlist: [
                        {
                            action: this.releaseSelectedLinkedNones.bind(this),
                            disabled: () => !this.vm.linkedNones.selectedrows.length
                                || this.vm.linkedNones.spinnerstatus.active,
                            displayName: "RELEASE SELECTED"
                        },
                        {
                            action: () => this.voidEnvelopes(this.vm.linkedNones.selectedrows, this.vm.linkedNones.spinnerstatus).then(() => this.vm.callingLinkedNoneDataPagerCallback()),
                            disabled: () => !this.vm.linkedNones.selectedrows.some(x => x.envelopeId > 0)
                                || this.vm.linkedNones.spinnerstatus.active,
                            displayName: "VOID SELECTED ENVELOPES"
                        }
                    ],
                    selectedrows: [],
                    columndefs: [
                        { displayName: "ENVELOPE CODE", field: nameOfChain(this.vm).prop('linkedNones').prop('selectedrows').prop(0).prop('envelopeCode').name, visible: true, type: "numberStr", },
                        {
                            displayName: "STATUS", field: nameOfChain(this.vm).prop('linkedNones').prop('selectedrows').prop(0).prop("statusEnumDetail").chain('description').name,
                            visible: true, filter: { type: "select" }
                        },
                        {
                            displayName: 'STATUS DATE', field: nameOfChain(this.vm).prop('linkedNones').prop('selectedrows').prop(0).prop('statusDate').name,
                            visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
                        },
                    ],
                    serverfilterpromise: defer.promise,
                    spinnerstatus: { active: false },
                    datapager: this.LinkedNoneDatapager.bind(this),
                    name: "Signature Documents",
                    callingDataPager: this.callingLinkedLinkedNoneDataPager.bind(this),
                    onclickfunc: e =>
                        e.envelopeId === undefined || e.envelopeId === null ?
                            this.showEnvelopeValidation(this.documentEnvelopeService.getLinkedNoneEnvelopeValidations(this.existingPackage.id), this.vm.linkedNones.spinnerstatus) :
                            this.documentEnvelopeService.getLinkedNoneSummaries(this.existingPackage.id).then(x => {
                                this.goToEnvelopeDetail(x.data.filter(d => d.envelopeId == e.envelopeId)[0]);
                            })
                };
            }

            private LinkedNoneDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort): ng.IHttpPromise<documentEnvelopes.ILinkedRecipientSummaryDto[]> {
                this.vm.linkedNones.spinnerstatus.active = true;
                let promise = this.documentEnvelopeService.getLinkedNoneSummaries(this.existingPackage.id);
                promise.then(r => r.data.forEach(d => {
                    d.statusDate = d.statusDate == null ? null : new Date(d.statusDate);
                }));
                promise.finally(() => {
                    this.vm.linkedNones.spinnerstatus.active = false;
                });

                return promise;
            }

            private releaseSelectedLinkedNones() {
                this.alertService.clearAlerts();
                let c: number = this.vm.linkedNones.selectedrows.length;
                if (c > 200) {
                    this.alertService.addNewAlert({
                        message: "You have selected " + c + " items. Only 200 can be released at a time.",
                        type: "warning"
                    });
                    return;
                }

                this.vm.linkedNones.spinnerstatus.active = true;
                this.documentEnvelopeService.releaseLinkedNoneEnvelopes(this.vm.package.id)
                    .then(r => this.handleReleaseCallback(r, this.vm.callingLinkedNoneDataPagerCallback))
                    .catch(() => {
                        this.vm.linkedNones.spinnerstatus.active = false;
                        this.alertService.addNewAlert({
                            message: "Error Releasing Documents",
                            type: "danger",
                        });
                    });
            }

            private callingLinkedLinkedNoneDataPager(fn: () => void) {
                this.vm.callingLinkedNoneDataPagerCallback = fn;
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

            private showEnvelopeValidation(
                validationPromise: ng.IHttpPromise<documentEnvelopes.IEnvelopeValidationDto[]>,
                spinner: { active: boolean; }
            ) {
                spinner.active = true;
                validationPromise.then(vrs => {
                    this.$uibModal.open({
                        controllerAs: "modalCtrl",
                        controller: ["$uibModalInstance", ($uibModalInstance) => new ValidationResultController($uibModalInstance, vrs.data)],
                        templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/Modals/Templates/admin.documentManagement.modals.templates.envelopeValidationResults.html',
                        size: "xl",
                        backdrop: "static",
                    })
                })
                    .finally(() => spinner.active = false);
            }

            private goToEnvelopeDetailPromise(
                envelopePromise: ng.IHttpPromise<documentEnvelopes.ILinkedRecipientSummaryDto[]>,
                spinner: { active: boolean; }
            ) {
                spinner.active = true;
                envelopePromise
                    .then(d => {
                        this.goToEnvelopeDetail(d.data[0]);
                    })
                    .finally(() => spinner.active = false);
            }

            private goToEnvelopeDetail(envelope: documentEnvelopes.ILinkedRecipientSummaryDto) {
                if (envelope !== undefined && envelope !== null) {
                    this.$state.go("EnvelopeDetail", { envelopeId: envelope.envelopeId })
                }
            }

            private voidEnvelopes(envelopes: documentEnvelopes.ILinkedRecipientSummaryDto[], spinner: { active: boolean }) {
                const envelopeIds = envelopes.filter(e => e.envelopeId > 0).map(e => e.envelopeId);
                return this.$uibModal.open({
                    controllerAs: "modalCtrl",
                    controller: ["$uibModalInstance", ($uibModalInstance) => new VoidReasonController($uibModalInstance, envelopeIds.length)],
                    templateUrl: '/em/Areas/Administration/Angular/DocumentManagement/Modals/Templates/admin.documentManagement.modals.templates.voidReason.html',
                    size: "sm",
                    backdrop: "static",
                }).result.then(reason => {
                    spinner.active = true;
                    return this.documentEnvelopeService.voidEnvelopes(this.existingPackage.id, reason, envelopeIds)
                        .then(r => {
                            if (r?.data?.successful && angular.isArray(r.data.createdIds)) {
                                const message = r.data.createdIds.length == 1
                                    ? 'Envelope voided'
                                    : `${r.data.createdIds.length} envelopes voided`
                                this.alertService.success(message);
                            } else {
                                this.alertService.danger(r.data.errors[0]);
                            }
                        })
                        .catch(() => this.alertService.danger("Error voiding envelopes"))
                        .finally(() => spinner.active = false);
                });
            }

            private enumFilter<TEnum>(enums: { [key: string]: IEnumDetail<TEnum> }, selectedDescriptions: string[]) {
                return _.values(enums).filter(s => {
                    return selectedDescriptions !== undefined && selectedDescriptions !== null && selectedDescriptions.indexOf(s.description) >= 0;
                }).map(s => s.enum)
            }
        }

        class VoidReasonController implements ng.IController {
            public readonly title: string;
            public readonly okText: string;
            public readonly placeholder: string;
            public reason: string;

            constructor(
                private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
                count: number
            ) {
                this.title = count > 1 ? 'Void envelopes' : 'Void envelope';
                this.okText = count > 1 ? `VOID ${count} ENVELOPES` : 'VOID ENVELOPE';
                this.placeholder = count > 1 ? 'Enter reason for voiding envelopes...' : 'Enter reason for voiding envelope...';
            }

            ok() {
                this.$uibModalInstance.close(this.reason);
            }

            cancel() {
                this.$uibModalInstance.dismiss();
            }
        }

        class ValidationResultController implements ng.IController {
            vm: {
                validationResults: uiGrid.IGridOptionsOf<documentEnvelopes.IEnvelopeValidationDto>;
                okAction: () => void;
            };

            constructor(
                $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
                validationResults: documentEnvelopes.IEnvelopeValidationDto[]
            ) {
                const data = [...validationResults];
                data.forEach(x => x.isCheckboxRemoved = true);
                this.vm = {
                    validationResults: {
                        columnDefs: [
                            {
                                displayName: "RECIPIENT",
                                field: nameOfChain(validationResults).prop(0).prop("displayName").name,
                                type: "string",
                                width: "*",
                                enableColumnMenu: false,
                                enableCellEdit: false,
                            },
                            {
                                displayName: "RECIPIENT ROLE",
                                field: nameOfChain(validationResults).prop(0).prop("recipientRole").name,
                                type: "string",
                                filter: { type: "select" },
                                width: "*",
                                enableColumnMenu: false,
                                enableCellEdit: false,
                            },
                            {
                                displayName: "ISSUE",
                                field: nameOfChain(validationResults).prop(0).prop("validationMessage").name,
                                type: "string",
                                width: "60%",
                                enableColumnMenu: false,
                                enableCellEdit: false,
                            },
                        ],
                        enableRowHeaderSelection: false,
                        enableFullRowSelection: false,
                        enableRowSelection: false,
                        data: data.sort((vr1, vr2) =>
                            // sort first by sign order, then by recipient index
                            vr1.signOrder < vr2.signOrder ?
                                -1 :
                                (vr1.signOrder == vr2.signOrder ? vr1.recipientIndex < vr2.recipientIndex ? -1 : 1 : 1)
                        )
                    },
                    okAction: () => $uibModalInstance.close()
                }
            }
        }

        angular.module("admin.documentManagement")
            .controller("adminDocumentPackageDetailSummaryController", DocumentPackageDetailSummaryController);
    })();
}

