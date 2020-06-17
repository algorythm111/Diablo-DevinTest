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
            (setActions, documentPackageService, existingPackage, lookupSvc, $q, equityHolderEnumProvider, envelopeEnumProvider) => new DocumentPackageDetailSummaryController(setActions, documentPackageService, existingPackage, lookupSvc, $q, equityHolderEnumProvider, envelopeEnumProvider)
        ]);

        class DocumentPackageDetailSummaryController implements ng.IController {
            vm: {
                package: documentPackages.IPackageDto;
                loading: boolean;
                linkedEquityHolder: Pick<uic.types.IListPageViewModel<documentPackages.ILinkedEquityHolderSummaryDto>,
                    'name' | 'datapager' | 'columndefs' | 'spinnerstatus' | 'serverfilterpromise'>;
            };

            constructor(
                setActions: (actions: uic.types.ICallbackAction[]) => void,
                private documentPackageService: documentPackages.IDocumentPackageService,
                private existingPackage: documentPackages.IPackageDto,
                lookupSvc: settings.utilities.lookups.services.ILookupService,
                $q: ng.IQService,
                equityHolderEnumProvider: admin.part.services.IEnumProvider,
                envelopeEnumProvider: documentEnvelopes.IEnumProvider
            ) {

                setActions([]);

                this.vm = {
                    package: null,
                    loading: true,
                    linkedEquityHolder: null
                };

                let summaryPromise = documentPackageService.getPackageSummary(existingPackage.id)
                    .then(p => this.vm.package = p.data);

                let eqhPromise = documentPackageService.getLinkedEquityHolderSummaries(existingPackage.id, 1, 1, null, null)
                    .then(r => {
                        if (r.data.length > 0) {
                            this.vm.linkedEquityHolder = {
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
                                    { displayName: "STATUS", field: "statusEnumDetail.description", visible: true },
                                    { displayName: "STATUS DATE", field: "statusDate", cellFilter: "datetimeformat", type: "date", filterCellFiltered: true, visible: true, cellClass: "grid-align-center", headerCellClass: "grid-align-center", filter: { type: "date" } },
                                ],
                                serverfilterpromise: $q.all([
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Department),
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.JobTitle),
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.ExperienceGroup),
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Subsidiary)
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
                                            id: "status",
                                            value: _.values(envelopeEnumProvider.envelopeStatus).map(e => e.description)
                                        }
                                    ];
                                }),
                                spinnerstatus: { active: false },
                                datapager: this.equityHolderDatapager.bind(this),
                                name: "Signature Documents"
                            }
                        }
                    });

                $q.all([summaryPromise, eqhPromise])
                    .finally(() => this.vm.loading = false);
            }

            private equityHolderDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort): ng.IHttpPromise<documentPackages.ILinkedEquityHolderSummaryDto[]> {
                this.vm.linkedEquityHolder.spinnerstatus.active = true;
                let promise = this.documentPackageService.getLinkedEquityHolderSummaries(this.existingPackage.id, pageSize, pageNum, filters, sort);
                promise.finally(() => {
                    this.vm.linkedEquityHolder.spinnerstatus.active = false;
                });

                return promise;
            }
        }
    })();
}

