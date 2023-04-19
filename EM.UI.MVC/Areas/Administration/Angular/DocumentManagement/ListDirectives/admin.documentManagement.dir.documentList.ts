namespace admin.documentManagement.listDirectives {
    (function () {
        // usage: <document-list ... ></document-list>
        angular.module('admin.documentManagement.listDirectives').directive('documentList', [() => {
            return {
                controller: DocumentListDirectiveController,
                controllerAs: "ctrl",
                restrict: "E",
                scope: {
                    name: "@", // Name of the list page that appears in the upper left. Example: name="Document Library" 
                    entityLinkId: '=', // Optional. Entity id filter. Example: entity-link-id="headerCtrl.id"
                    recipientLinkType: '=', // Optional. Link type filter. Example: recipient-link-type="'EquityHolder'"
                    hideActionButtons: '@?', // Optional. When true the action drop down will hide. Example: hide-action-buttons="true"
                    preventRowSelection: '@?', // Optional. When true hides the selection boxes. Example: prevent-row-selection="true"
                },
                templateUrl: "/em/Areas/Administration/Angular/DocumentManagement/ListDirectives/admin.documentManagement.dir.documentList.html",
            } as ng.IDirective;
        }]);

        class DocumentListDirectiveController implements ng.IController {

            private static readonly downloadField = "download";
            private static readonly viewField = "view";

            private entityLinkId: number;
            private isViewing: boolean;
            private recipientLinkType: documentManagement.recipients.RecipientLinkType;
            private datetimeFormat: string;

            /** Injection notation needed for proper minification */
            public static readonly $inject = [
                "$q",
                "$scope",
                "$window",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                "admin.documentManagement.documentPackages.documentPackageService",
                "admin.documentManagement.documentEnvelopes.enumProvider",
                "admin.documentmanagement.documentPackages.enumDetailLookup",
                "downloadFileSvc",
                "quickViewFileSvc",
                "uiAlertsService",
                "$localStorage",
            ];

            constructor(
                private $q: ng.IQService,
                private $scope: any,
                private $window: ng.IWindowService,
                private contactInfoDetailLookup: recipients.IEnumDetailsProvider,
                private documentEnvelopeService: documentEnvelopes.DocumentEnvelopeService,
                private documentPackageService: documentPackages.DocumentPackageService,
                private envelopeEnumDetailLookup: documentEnvelopes.IEnumProvider,
                private packageEnumDetailLookup: documentPackages.IEnumDetailsProvider,
                private downloadFileSvc: util.interfaces.IDownloadService,
                private quickViewFileSvc: util.interfaces.IQuickViewService,
                private uiAlertsService: uic.UiAlertsService,
                private $localStorage: any,
            ) {
                this.entityLinkId = Number(this.$scope.entityLinkId);
                this.recipientLinkType = this.$scope.recipientLinkType;

                $scope.actionList = this.actionList;
                $scope.columnDefs = this.columnDefs;

                $scope.dataPager = this.datapager.bind(this);
                $scope.dataTransformer = this.dataTransformer.bind(this);
                $scope.onClickColFunc = this.onClickColFunc.bind(this);
                $scope.serverfilterpromise = this.getServerFilterPromise();
                this.datetimeFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
            }

            private get actionList(): uic.types.ICallbackAction[] {
                return [
                    {
                        action: this.openNewDocumentPage.bind(this),
                        disabled: false,
                        displayName: "NEW DOCUMENT",
                        safeForReadOnly: false,
                    },
                    {
                        action: this.downloadSelected.bind(this),
                        disabled: () => !this.$scope.selectedRows?.length,
                        displayName: "DOWNLOAD SELECTED",
                    },
                ];
            }

            private get columnDefs(): uic.types.IListPageColumnDefinition[] {
                return [
                    {
                        displayName: "DOCUMENT CODE",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("documentCode"),
                        type: "string",
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "CATEGORY",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("category"),
                        type: "string",
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "DOCUMENT NAME",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("documentFriendlyName"),
                        type: "string",
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "LINKED TO",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("attachedTo"),
                        type: "string",
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                        onClick: true,
                        visible: !this.entityLinkId && !this.recipientLinkType,
                    },
                    {
                        displayName: "PACKAGE TYPE",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("packageType"),
                        type: "string",
                        filter: { type: "select" },
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "PACKAGE NAME",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("packageName"),
                        type: "string",
                        cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD CUSTOM_FILTERS}}</div>',
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "ENVELOPE CODE",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("envelopeCode"),
                        type: "string",
                        onClick: true,
                        visible: true,
                        width: 138,
                    },
                    {
                        displayName: "ENVELOPE STATUS",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("envelopeStatus"),
                        type: "string",
                        filter: { type: "select" },
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "STATUS DATE",
                        field: nameof<IEnvelopeDocumentLibraryDtoVm>("envelopeStatusDate"),
                        type: "date",
                        cellFilter: 'datetimeformat',
                        cellClass: 'grid-align-center',
                        headerCellClass: 'grid-align-center',
                        onClick: true,
                        visible: true,
                    },
                    {
                        displayName: "DOWNLOAD",
                        field: DocumentListDirectiveController.downloadField,
                        width: 94,
                        onClick: true,
                        cellTemplate: `<div class='left-buffer-lg actions-column ui-grid-cell-contents'>
                            <i class='icon-btn ri-lg' ng-disabled='row.entity.isDownloading' ng-class='{ "ri-loader-4-line ri-spin": row.entity.isDownloading, "ri-file-download-line": !row.entity.isDownloading}' aria-hidden='true' title='Download document'/>
                            </div>
                        `,
                        filteringDisabled: true,
                        visible: true,
                        enableSorting: false,
                    },
                    {
                        displayName: "VIEW",
                        field: DocumentListDirectiveController.viewField,
                        width: 64,
                        onClick: true,
                        cellTemplate: `<div class='left-buffer actions-column ui-grid-cell-contents'>
                            <i class='icon-btn ri-lg' ng-disabled='row.entity.isViewing' ng-class='{"ri-loader-4-line ri-spin":row.entity.isViewing, "ri-search-eye-line": !row.entity.isViewing}' aria-hidden='true' title='Open document'/>
                            </div>
                        `,
                        filteringDisabled: true,
                        visible: true,
                        enableSorting: false,
                    }
                ];
            }

            private datapager(pageSize: number, pageNum: number, _: Date, filters: uic.types.IFilters, sort: uic.types.ISort) {
                const parsedFilter = this.getFilter(filters);
                const parsedSort = this.getSort(sort);
                const promise = this.documentPackageService.getDocumentLibraryList(pageSize, pageNum, parsedFilter, parsedSort);
                return promise;
            }

            private getFilter(filter: uic.types.IFilters): documentPackages.IEnvelopeDocumentLibraryFilter {
                filter = filter || {};

                let attachIdsFilters: string[] = filter[nameof<IEnvelopeDocumentLibraryDtoVm>('attachedTo')];
                let attachIdsFilter: string = attachIdsFilters !== undefined && attachIdsFilters !== null
                    ? attachIdsFilters[0]
                    : undefined;
                let attachIdsFilterSplit: string[] = attachIdsFilter === undefined || attachIdsFilter === null
                    ? undefined
                    : attachIdsFilter.split(':');
                let first = attachIdsFilterSplit === undefined || attachIdsFilterSplit === null || attachIdsFilterSplit.length === 0
                    ? undefined
                    : attachIdsFilterSplit[0].trim();
                let last = attachIdsFilterSplit === undefined || attachIdsFilterSplit === null || attachIdsFilterSplit.length === 0
                    ? undefined
                    : attachIdsFilterSplit[attachIdsFilterSplit.length - 1].trim();

                let attachedIdentifier = last === undefined || last === null
                    ? first
                    : last;
                let recipientLinkType = first === undefined || first === null
                    ? undefined
                    : _.values(this.contactInfoDetailLookup.RecipientLinkType)
                        .filter(x => x.description.toUpperCase().indexOf(first.toUpperCase()) >= 0)
                        .map(x => x.enum);
                let subCode = first;
                return {
                    attachedIdentifier: attachedIdentifier === undefined || attachedIdentifier === null ? undefined : [attachedIdentifier],
                    recipientLinkType: this.recipientLinkType ? [this.recipientLinkType] : recipientLinkType,
                    attachedIdentifierSubCode: subCode != null ? [subCode] : undefined,
                    category: filter[nameof<IEnvelopeDocumentLibraryDtoVm>('category')],
                    documentCode: filter[nameof<IEnvelopeDocumentLibraryDtoVm>('documentCode')],
                    envelopeCode: filter[nameof<IEnvelopeDocumentLibraryDtoVm>('envelopeCode')],
                    envelopeStatus: _.values(this.envelopeEnumDetailLookup.envelopeStatus).filter(s => {
                        let f = filter[nameof<IEnvelopeDocumentLibraryDtoVm>('envelopeStatus')];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    envelopeStatusDate: filter[nameof<IEnvelopeDocumentLibraryDtoVm>('envelopeStatusDate')],
                    documentFriendlyName: filter[nameof<IEnvelopeDocumentLibraryDtoVm>('documentFriendlyName')],
                    packageName: filter[nameof<IEnvelopeDocumentLibraryDtoVm>('packageName')],
                    packageType: _.values(this.packageEnumDetailLookup.PackageTypeLookup).filter(s => {
                        let f = filter[nameof<IEnvelopeDocumentLibraryDtoVm>('packageType')];
                        return f !== undefined && f !== null && f.indexOf(s.description) >= 0;
                    }).map(s => s.enum),
                    entityLinkId: [this.entityLinkId],
                };
            }

            private getSort(sort: uic.types.ISort): uic.types.ISort {
                if (sort == null) {
                    return null;
                }

                switch (sort.sortColumn) {
                    case nameof<IEnvelopeDocumentLibraryDtoVm>('packageType'):
                        return {
                            sortColumn: nameof<IEnvelopeDocumentLibraryDtoVm>('packageType'),
                            sortDescending: sort.sortDescending
                        };
                    case nameof<IEnvelopeDocumentLibraryDtoVm>('envelopeStatus'):
                        return {
                            sortColumn: nameof<IEnvelopeDocumentLibraryDtoVm>('envelopeStatus'),
                            sortDescending: sort.sortDescending
                        };
                    case nameof<IEnvelopeDocumentLibraryDtoVm>('attachedTo'):
                        return {
                            sortColumn: nameof<documentPackages.IEnvelopeDocumentLibraryDto>('attachedIdentifier'),
                            sortDescending: sort.sortDescending
                        };
                    default:
                        return sort;
                }
            }

            private dataTransformer(data: documentPackages.IEnvelopeDocumentLibraryDto[]): IEnvelopeDocumentLibraryDtoVm[] {
                const transformedData = data.map(d => {
                    const vm = {
                        attachedTo: this.getAttachmentId(d),
                        category: d.category,
                        documentCode: d.documentCode,
                        documentFriendlyName: d.documentFriendlyName,
                        envelopeCode: d.packageType === documentPackages.PackageType.StandAlone ? null : d.envelopeCode,
                        envelopeId: d.envelopeId,
                        envelopeStatus: this.envelopeEnumDetailLookup.envelopeStatus[d.envelopeStatus].description,
                        envelopeStatusDate: d.envelopeStatusDate ? moment(d.envelopeStatusDate).format(this.datetimeFormat) : null,
                        id: d.id,
                        packageId: d.packageId,
                        packageName: d.packageType === documentPackages.PackageType.StandAlone ? null : d.packageName,
                        packageType: this.packageEnumDetailLookup.PackageTypeLookup[d.packageType].description,
                        packageTypeEnum: d.packageType,
                    } as IEnvelopeDocumentLibraryDtoVm;

                    return vm;
                });

                return transformedData;
            }

            private getAttachmentId(dto: documentPackages.IEnvelopeDocumentLibraryDto) {
                switch (dto.recipientLinkType) {
                    case null:
                    case void 0:
                        return "None";
                    case recipients.RecipientLinkType.StockOption:
                    case recipients.RecipientLinkType.RsAward:
                        return dto.attachedIdentifierSubCode + ": " + dto.attachedIdentifier;
                    default:
                        return this.contactInfoDetailLookup.RecipientLinkType[dto.recipientLinkType].description
                            + (dto.attachedIdentifier ? ": " + dto.attachedIdentifier : "");
                }
            }

            private getServerFilterPromise() {
                const deferred = this.$q.defer<uic.types.IListPageServerFilter[]>();
                deferred.resolve([
                    {
                        id: nameof<IEnvelopeDocumentLibraryDtoVm>('packageType'),
                        value: _.values(this.packageEnumDetailLookup.PackageTypeLookup).map(pt => pt.description)
                    },
                    {
                        id: nameof<IEnvelopeDocumentLibraryDtoVm>('envelopeStatus'),
                        value: _.values(this.envelopeEnumDetailLookup.envelopeStatus).map(es => es.description)
                    }
                ]);
                return deferred.promise;
            }

            private onClickColFunc(row: IEnvelopeDocumentLibraryDtoVm, column: string) {
                switch (column) {
                    case DocumentListDirectiveController.downloadField:
                        this.downloadDocument(row);
                        break;
                    case DocumentListDirectiveController.viewField:
                        if (!this.isViewing) {
                            this.viewDocument(row);
                        }
                        break;
                    default:
                        this.openDocumentPackageDetailsPage(row);
                }
            }

            private downloadDocument(row: IEnvelopeDocumentLibraryDtoVm) {
                row.isDownloading = true;
                this.downloadContent([row.id])
                    .finally(() => row.isDownloading = false);
            }

            private downloadSelected() {
                const selectedRows: IEnvelopeDocumentLibraryDtoVm[] = this.$scope.selectedRows;
                const ids = selectedRows.map(x => x.id);

                selectedRows.forEach(x => x.isDownloading = true);
                this.downloadContent(ids).finally(() => {
                    selectedRows.forEach(x => x.isDownloading = false);
                });
            }

            private downloadContent(ids: number[]) {
                return this.documentEnvelopeService.getDocumentsContent(ids)
                    .then(d => {
                        const fileName = d.headers["content-disposition"].split("=").splice(-1)[0];
                        const contentType = d.headers["content-type"];
                        this.downloadFileSvc.downloadFile(d.data, fileName, contentType);
                    })
                    .catch(x => this.uiAlertsService.danger("Error retrieving document."));
            }

            private viewDocument(row: IEnvelopeDocumentLibraryDtoVm) {
                this.isViewing = row.isViewing = true;
                this.documentEnvelopeService.getDocumentsContent([row.id])
                    .then(d => {
                        const fileName = d.headers["content-disposition"].split("=").splice(-1)[0].replace(/['"]+/g, "");
                        const contentType = d.headers["content-type"];
                        this.quickViewFileSvc.quickViewFile(d.data, fileName, false, contentType);
                    })
                    .catch(x => this.uiAlertsService.danger("Error retrieving document."))
                    .finally(() => this.isViewing = row.isViewing = false);
            }

            private openDocumentPackageDetailsPage(row: IEnvelopeDocumentLibraryDtoVm) {
                // Not using ui.router because this page is under a ui view 
                let newLocation = "/em/Administration/DocumentManagement/DocumentPackageDetails/";

                if (row.packageTypeEnum === documentPackages.PackageType.StandAlone) {
                    newLocation += row.packageId + "#/DocumentPackageDetail/SummaryDetail";
                }
                else {
                    newLocation += row.packageId + "#/EnvelopeDetail?envelopeId=" + row.envelopeId;
                }

                this.$window.location.href = newLocation;
            }

            private openNewDocumentPage() {
                // Not using ui.router because this page is under a ui view 
                this.$window.location.href =
                    "/em/Administration/DocumentManagement/DocumentPackageDetails/#/DocumentPackageDetail/TemplateDetail?packageType="
                    + documentPackages.PackageType.StandAlone;
            }
        }
    })();
}