namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement").controller("adminDocumentPackageDetailSummaryController", [
            "setActions",
            "admin.documentManagement.documentPackages.documentPackageService",
            "package",
            "settings.utilities.lookups.services.lookupService",
            "$q",
            (setActions, documentPackageService, existingPackage, lookupSvc, $q) => new DocumentPackageDetailSummaryController(setActions, documentPackageService, existingPackage, lookupSvc, $q)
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
                $q: ng.IQService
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
                                    { displayName: "RELATIONSHIP", field: "relationshipToCompany", visible: true },
                                    { displayName: "PARTICIPANT STATUS", field: "equityHolderStatus", visible: true },
                                    { displayName: "HIRE DATE", field: "hireDate", visible: true },
                                    { displayName: "TERMINATION DATE", field: "terminationDate", visible: true },
                                    { displayName: "STAUTS", field: "status", visible: true },
                                    { displayName: "JOB TITLE", field: "jobTitle", visible: false, filter: { type: "select" } },
                                    { displayName: "DEPARTMENT", field: "department", visible: false, filter: { type: "select" } },
                                    { displayName: "EXPERIENCE GROUP", field: "experienceGroup", visible: false, filter: { type: "select" } },
                                    { displayName: "SUBSIDIARY", field: "subsidiary", visible: false, filter: { type: "select" } },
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
                                        }
                                    ];
                                }),
                                spinnerstatus: { active: false },
                                datapager: this.equityHolderDatapager.bind(this),
                                name: "Linked Participants"
                            }
                        }
                    });

                $q.all([summaryPromise, eqhPromise])
                    .finally(() => this.vm.loading = false);
            }

            private equityHolderDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort): ng.IHttpPromise<documentPackages.ILinkedEquityHolderSummaryDto[]> {
                this.vm.linkedEquityHolder.spinnerstatus.active = true;
                let promise = this.documentPackageService.getLinkedEquityHolderSummaries(this.existingPackage.id, pageSize, pageNum, filters, sort);
                promise.then(d => {
                    console.dir(d.data);
                })
                promise.finally(() => {
                    this.vm.linkedEquityHolder.spinnerstatus.active = false;
                });

                return promise;
            }
        }
    })();
}

