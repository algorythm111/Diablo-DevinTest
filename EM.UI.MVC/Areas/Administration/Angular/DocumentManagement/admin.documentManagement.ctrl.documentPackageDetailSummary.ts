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
                                    { displayName: "Name", field: "displayName", visible: true },
                                    { displayName: "Participant Id", field: "equityHolderCode", visible: true },
                                    { displayName: "Relationship", field: "relationshipToCompany", visible: true },
                                    { displayName: "Participant Status", field: "equityHolderStatus", visible: true },
                                    { displayName: "Hire Date", field: "hireDate", visible: true },
                                    { displayName: "Termination Date", field: "terminationDate", visible: true },
                                    { displayName: "Job Title", field: "jobTitle", visible: false },
                                    { displayName: "Department", field: "department", visible: false },
                                    { displayName: "Experience Group", field: "experienceGroup", visible: false },
                                    { displayName: "Subsidiary", field: "subsidiary", visible: false },
                                ],
                                serverfilterpromise: $q.all([
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Department),
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.JobTitle),
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.ExperienceGroup),
                                    lookupSvc.getlookupListByCategoryId(settings.utilities.lookups.services.LookupCategories.Subsidiary)
                                ])
                                    .then(p => [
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
                                    ]),
                                spinnerstatus: { active: true },
                                datapager: this.equityHolderDatapager.bind(this),
                                name: "Linked Participants"
                            }
                        }
                    });
            }

            private equityHolderDatapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: settings.company.dtos.ISort): ng.IHttpPromise<documentPackages.ILinkedEquityHolderSummaryDto[]> {
                let promise = this.documentPackageService.getLinkedEquityHolderSummaries(this.existingPackage.id, 1, 1, filters, sort);
                promise.then(p => this.vm.linkedEquityHolder.spinnerstatus.active = false);

                return promise;
            }
        }
    })();
}

