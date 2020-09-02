namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentLibraryController', [
            "$q",
            "admin.documentManagement.documentPackages.documentPackageService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "admin.documentManagement.documentEnvelopes.enumProvider",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            ($q, documentPackageService, packageEnumDetailLookup, envelopeEnumDetailLookup, contactInfoDetailLookup) => new DocumentLibraryController($q, documentPackageService, packageEnumDetailLookup, envelopeEnumDetailLookup, contactInfoDetailLookup)]);

        class DocumentLibraryController implements ng.IController {
            vm: {
                listVm: Pick<uic.types.IListPageViewModel<documentPackages.IEnvelopeDocumentLibraryDto>, 'actionlist' | 'columndefs' | 'datapager' | 'serverfilterpromise' | 'spinnerstatus' | 'selectedrows'>
            }

            constructor($q: ng.IQService,
                private documentPackageService: documentPackages.IDocumentPackageService,
                private packageEnumDetailLookup: documentPackages.IEnumDetailsProvider,
                private envelopeEnumDetailLookup: documentEnvelopes.IEnumProvider,
                private contactInfoDetailLookup: recipients.IEnumDetailsProvider) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");

                let filterPromise = $q.defer<uic.types.IListPageServerFilter[]>();
                filterPromise.resolve([
                    {
                        id: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageTypeDetail').chain('description').name,
                        value: _.values(packageEnumDetailLookup.PackageTypeLookup).map(pt => pt.description)
                    },
                    {
                        id: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatusDetail').chain('description').name,
                        value: _.values(envelopeEnumDetailLookup.envelopeStatus).map(es => es.description)
                    }
                ]);

                this.vm = {
                    listVm: {
                        actionlist: [
                            {
                                action: () => { },
                                disabled: false,
                                displayName: "bleh",
                            },
                        ],
                        columndefs: [
                            { displayName: "DOCUMENT CODE", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('documentCode').name, type: "string" },
                            { displayName: "CATEGORY", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('category').name, type: "string" },
                            { displayName: "DOCUMENT NAME", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('documentFriendlyName').name, type: "string" },
                            { displayName: "ATTACHED TO", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('attachedTo').name, type: "string" },
                            { displayName: "PACKAGE TYPE", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageTypeDetail').chain('description').name, type: "string", filter: { type: "select" } },
                            { displayName: "PACKAGE NAME", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageName').name, type: "string" },
                            { displayName: "ENVELOPE CODE", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeCode').name, type: "string" },
                            { displayName: "ENVELOPE STATUS", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatusDetail').chain('description').name, type: "string", filter: { type: "select" } },
                            { displayName: "STATUS DATE", name: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatusDate').name, type: "date", cellFilter: "date: 'MM/dd/yyyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                        ],
                        datapager: this.datapager.bind(this),
                        selectedrows: [],
                        serverfilterpromise: filterPromise.promise,
                        spinnerstatus: {
                            active: false
                        }
                    }
                };
            }

            private datapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) {
                this.vm.listVm.spinnerstatus.active = true;
                let data = this.documentPackageService.getDocumentLibraryList(pageSize, pageNum, this.getFilter(filters), this.getSort(sort));
                data.then(r => r.data.forEach(d => {
                    d.envelopeStatusDate = new Date(d.envelopeStatusDate);
                }));
                data.finally(() => {
                    this.vm.listVm.spinnerstatus.active = false;
                })

                return data;
            }

            private getFilter(filter: any): documentPackages.IEnvelopeDocumentLibraryFilter {
                if (filter === undefined || filter === null) {
                    return null;
                }

                let attachedTos: string[][] = filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('attachedTo').name]?.map((s: string) => s.split(':').map(s1 => s1.trim()));
                let attachedTo = attachedTos !== undefined && attachedTos !== null && attachedTos.length > 0 ? attachedTos[0] : undefined;
                attachedTo = attachedTo !== undefined ? attachedTo.concat(attachedTo.map(at => _.values(this.contactInfoDetailLookup.RecipientLinkType).filter(f => f.description.toUpperCase().indexOf(at.toUpperCase()) >= 0)
                    .map(m => m.enum))
                    .reduce((r1, r2) => r1.concat(r2))) : undefined;

                return {
                    attachedIdentifier: attachedTo,
                    category: filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('category').name],
                    documentCode: filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('documentCode').name],
                    envelopeCode: filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeCode').name],
                    envelopeStatus: _.values(this.envelopeEnumDetailLookup.envelopeStatus).filter(s => {
                        let f = filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatus').name];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    envelopeStatusDate: filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatusDate').name],
                    documentFriendlyName: filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('documentFriendlyName').name],
                    packageName: filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageName').name],
                    packageType: _.values(this.packageEnumDetailLookup.PackageTypeLookup).filter(s => {
                        let f = filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageType').name];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                };
            }

            private getSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort === undefined || sort === null) {
                    return null;
                }

                return sort;
            }
        }
    })();
}