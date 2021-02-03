namespace admin.documentManagement {
    (function () {
        'use strict';

        angular.module('admin.documentManagement').controller('adminDocumentLibraryController', [
            "$q",
            "admin.documentManagement.documentPackages.documentPackageService",
            "admin.documentmanagement.documentPackages.enumDetailLookup",
            "admin.documentManagement.documentEnvelopes.enumProvider",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
            "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
            "downloadFileSvc",
            "quickViewFileSvc",
            "$window",
            "$scope",
            "admin.grants.services.enumDetailLookup",
            ($q, documentPackageService, packageEnumDetailLookup, envelopeEnumDetailLookup, contactInfoDetailLookup, documentEnvelopeService, downloadFileSvc, quickViewFileSvc, $window, $scope, grantEnumDetailLookup) =>
                new DocumentLibraryController($q, documentPackageService, packageEnumDetailLookup, envelopeEnumDetailLookup, contactInfoDetailLookup, documentEnvelopeService, downloadFileSvc, quickViewFileSvc, $window, $scope, grantEnumDetailLookup)]);

        interface IEnvelopeDocumentLibraryDtoVm {
            id: number;
            packageId: number;
            envelopeId: number;
            packageType: string;
            documentCode: string;
            category: string;
            documentFriendlyName: string;
            attachedTo: string;
            packageName: string;
            envelopeCode: string;
            envelopeStatus: string;
            envelopeStatusDate: string;
            packageTypeEnum: documentPackages.PackageType;
        }

        class DocumentLibraryController implements ng.IController {
            vm: {
                listVm: Pick<uic.types.IListPageDataViewModel<documentPackages.IEnvelopeDocumentLibraryDto, IEnvelopeDocumentLibraryDtoVm>,
                    'actionlist' | 'columndefs' | 'datapager' | 'serverfilterpromise' | 'spinnerstatus' | 'selectedrows' | 'datatransformer' | 'onclickcolfunc'>
            }

            constructor($q: ng.IQService,
                private documentPackageService: documentPackages.IDocumentPackageService,
                private packageEnumDetailLookup: documentPackages.IEnumDetailsProvider,
                private envelopeEnumDetailLookup: documentEnvelopes.IEnumProvider,
                private contactInfoDetailLookup: recipients.IEnumDetailsProvider,
                private documentEnvelopeService: documentEnvelopes.IDocumentEnvelopeService,
                private downloadFileSvc: util.interfaces.IDownloadService,
                private quickViewFileSvc: util.interfaces.IQuickViewService,
                private $window: ng.IWindowService,
                $scope: ng.IScope,
                private grantEnumDetailLookup: admin.grants.services.IEnumDetailProvider) {
                currentContext.set("ADMINISTRATION.DOCUMENTMANAGEMENT.DOCUMENTLIBRARY");

                let filterPromise = $q.defer<uic.types.IListPageServerFilter[]>();
                filterPromise.resolve([
                    {
                        id: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageType').name,
                        value: _.values(packageEnumDetailLookup.PackageTypeLookup).map(pt => pt.description)
                    },
                    {
                        id: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatus').name,
                        value: _.values(envelopeEnumDetailLookup.envelopeStatus).map(es => es.description)
                    }
                ]);

                this.vm = {
                    listVm: {
                        actionlist: [
                            {
                                // Not using ui.router because this page is under a ui view 
                                action: () => $window.location.href = "/em/Administration/DocumentManagement/DocumentPackageDetails/#/DocumentPackageDetail/TemplateDetail?packageType=" + documentPackages.PackageType.StandAlone,
                                disabled: false,
                                displayName: "NEW DOCUMENT"
                            },
                            {
                                action: this.downloadSelected.bind(this),
                                disabled: false,
                                displayName: "DOWNLOAD SELECTED",
                            },
                        ],
                        columndefs: [
                            { displayName: "DOCUMENT CODE", field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('documentCode').name, type: "string", onClick: true, visible: true },
                            {
                                displayName: "CATEGORY",
                                field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('category').name,
                                type: "string",
                                cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                                onClick: true,
                                visible: true
                            },
                            {
                                displayName: "DOCUMENT NAME",
                                field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('documentFriendlyName').name,
                                type: "string",
                                cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                                onClick: true,
                                visible: true
                            },
                            {
                                displayName: "LINKED TO",
                                field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('attachedTo').name,
                                type: "string",
                                cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                                onClick: true,
                                visible: true
                            },
                            {
                                displayName: "PACKAGE TYPE",
                                field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageType').name,
                                type: "string",
                                filter: { type: "select" },
                                cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                                onClick: true,
                                visible: true
                            },
                            {
                                displayName: "PACKAGE NAME",
                                field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageName').name,
                                type: "string",
                                cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                                onClick: true,
                                visible: true
                            },
                            { displayName: "ENVELOPE CODE", field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeCode').name, type: "string", onClick: true, visible: true },
                            { displayName: "ENVELOPE STATUS", field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatus').name, type: "string", filter: { type: "select" }, onClick: true, visible: true },
                            { displayName: "STATUS DATE", field: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatusDate').name, type: "date", cellFilter: "date: 'MM/dd/yyyy'", cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', onClick: true, visible: true },
                            {
                                field: "download", displayName: "DOWNLOAD", width: 120,
                                onClick: true,
                                cellTemplate: "<div class='left-buffer-lg actions-column'>" +
                                    "<i class='fa fa-download fa-2x' aria-hidden='true''></i>" +
                                    "</div>",
                                filteringDisabled: true,
                                visible: true
                            },
                            {
                                field: "view", displayName: "VIEW", width: 110,
                                onClick: true,
                                cellTemplate: "<div class='left-buffer actions-column'>" +
                                    "<i class='fa fa-eye fa-2x' aria-hidden='true'></i>" +
                                    "</div>",
                                filteringDisabled: true,
                                visible: true
                            }
                        ],
                        datapager: this.datapager.bind(this),
                        selectedrows: [],
                        serverfilterpromise: filterPromise.promise,
                        spinnerstatus: {
                            active: false
                        },
                        datatransformer: (data: documentPackages.IEnvelopeDocumentLibraryDto[]): IEnvelopeDocumentLibraryDtoVm[] => data.map(d => {
                            let vm: IEnvelopeDocumentLibraryDtoVm = {
                                attachedTo: this.getAttachmentId(d),
                                category: d.category,
                                documentCode: d.documentCode,
                                documentFriendlyName: d.documentFriendlyName,
                                envelopeCode: d.packageType === documentPackages.PackageType.StandAlone ? null : d.envelopeCode,
                                envelopeId: d.envelopeId,
                                envelopeStatus: this.envelopeEnumDetailLookup.envelopeStatus[d.envelopeStatus].description,
                                envelopeStatusDate: d.envelopeStatusDate ? moment(d.envelopeStatusDate).format('MM/DD/YYYY') : null,
                                id: d.id,
                                packageId: d.packageId,
                                packageName: d.packageType === documentPackages.PackageType.StandAlone ? null : d.packageName,
                                packageType: this.packageEnumDetailLookup.PackageTypeLookup[d.packageType].description,
                                packageTypeEnum: d.packageType,

                            };

                            return vm;
                        }),
                        onclickcolfunc: (row, col) => {
                            if (col === 'download') {
                                this.documentEnvelopeService.getDocumentsContent([row.id])
                                    .then(d => downloadFileSvc.downloadFile(d.data, d.headers["content-disposition"].split("=").splice(-1)[0], d.headers["content-type"]));
                            } else if (col === 'view') {
                                documentEnvelopeService.getDocumentsContent([row.id])
                                    .then(d => {
                                        let fileName = d.headers["content-disposition"].split("=").splice(-1)[0].replace(/['"]+/g, "");
                                        this.quickViewFileSvc.quickViewFile(d.data, fileName);
                                    });
                            } else {
                                if (row.packageTypeEnum === documentPackages.PackageType.StandAlone) {
                                    $window.location.href = "/em/Administration/DocumentManagement/DocumentPackageDetails/" + row.packageId + "#/DocumentPackageDetail/SummaryDetail";
                                }
                                else {
                                    // Not using ui.router because this page is under a ui view 
                                    $window.location.href = "/em/Administration/DocumentManagement/DocumentPackageDetails/" + row.packageId + "#/EnvelopeDetail?envelopeId=" + row.envelopeId;
                                }
                            }
                        }
                    }
                };

                $scope.$watch(() => this.vm.listVm.selectedrows.length, () => this.vm.listVm.actionlist[1].disabled = !(this.vm.listVm.selectedrows.length > 0));
            }

            private datapager(pageSize: number, pageNum: number, asOfDat: Date, filters: any, sort: uic.types.ISort) {
                this.vm.listVm.spinnerstatus.active = true;
                let data = this.documentPackageService.getDocumentLibraryList(pageSize, pageNum, this.getFilter(filters), this.getSort(sort));
                data.finally(() => this.vm.listVm.spinnerstatus.active = false);
                return data;
            }

            private getFilter(filter: any): documentPackages.IEnvelopeDocumentLibraryFilter {
                if (filter === undefined || filter === null) {
                    return null;
                }

                let attachIdsFilters: string[] = filter[nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('attachedTo').name];
                let attachIdsFilter: string = attachIdsFilters !== undefined && attachIdsFilters !== null ? attachIdsFilters[0] : undefined;
                let attachIdsFilterSplit: string[] = attachIdsFilter === undefined || attachIdsFilter === null ? undefined : attachIdsFilter.split(':');
                let first = attachIdsFilterSplit === undefined || attachIdsFilterSplit === null || attachIdsFilterSplit.length === 0 ? undefined : attachIdsFilterSplit[0].trim();
                let last = attachIdsFilterSplit === undefined || attachIdsFilterSplit === null || attachIdsFilterSplit.length === 0 ? undefined : attachIdsFilterSplit[attachIdsFilterSplit.length - 1].trim();

                let attachedIdentifier = last === undefined || last === null ? first : last;
                let recipientLinkType = first === undefined || first === null ? undefined : _.values(this.contactInfoDetailLookup.RecipientLinkType)
                    .filter(x => x.description.toUpperCase().indexOf(first.toUpperCase()) >= 0).map(x => x.enum);
                let subCode = first;
                return {
                    attachedIdentifier: attachedIdentifier === undefined || attachedIdentifier === null ? undefined : [attachedIdentifier],
                    recipientLinkType: recipientLinkType,
                    attachedIdentifierSubCode: [subCode],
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

                if (sort.sortColumn == nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageType').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('packageType').name,
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatus').name) {
                    return {
                        sortColumn: nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('envelopeStatus').name,
                        sortDescending: sort.sortDescending
                    };
                }
                if (sort.sortColumn == nameOfChain(this.vm).prop('listVm').prop('selectedrows').prop(0).prop('attachedTo').name) {
                    return {
                        sortColumn: nameof<documentPackages.IEnvelopeDocumentLibraryDto>('attachedIdentifier'),
                        sortDescending: sort.sortDescending
                    };
                }

                return sort;
            }

            private downloadSelected() {
                this.vm.listVm.spinnerstatus.active = true;
                this.documentEnvelopeService.getDocumentsContent(this.vm.listVm.selectedrows.map(r => r.id))
                    .then(d => this.downloadFileSvc.downloadFile(d.data, d.headers["content-disposition"].split("=").splice(-1)[0], d.headers["content-type"]))
                    .finally(() => this.vm.listVm.spinnerstatus.active = false);
            }

            private getAttachmentId(dto: documentPackages.IEnvelopeDocumentLibraryDto): string {
                if (dto.recipientLinkType === recipients.RecipientLinkType.StockOption) {
                    return dto.attachedIdentifierSubCode + ": " + dto.attachedIdentifier;
                } else if (dto.recipientLinkType === recipients.RecipientLinkType.RsAward) {
                    return dto.attachedIdentifierSubCode + ": " + dto.attachedIdentifier;
                }
                else {
                    return this.contactInfoDetailLookup.RecipientLinkType[dto.recipientLinkType].description + ": " + dto.attachedIdentifier;
                }
            }
        }
    })();
}