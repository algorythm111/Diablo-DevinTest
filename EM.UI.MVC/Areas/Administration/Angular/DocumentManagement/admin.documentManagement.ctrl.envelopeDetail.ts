namespace admin.documentManagement {
    (function () {
        interface IEnvelopeStateParams {
            envelopeId: number;
        }

        interface IEnvelopeRecipientVm extends documentEnvelopes.IEnvelopeRecipientDto {
            statusDetailVm: string;
            isCheckboxRemoved: boolean;
        }

        interface IEnvelopeDetailEventVM {
            eventType: string;
            message: string;
            performedBy: string;
            timeStamp: string | Date;
        }

        class EnvelopeDetail implements ng.IController {
            vm: {
                envelopeDetails: documentEnvelopes.IEnvelopeDetailDto;
                documents: documentEnvelopes.IEnvelopeDocumentDto[];
                documentsListView: Pick<uic.types.IListPageGridViewModel<documentEnvelopes.IEnvelopeDocumentDto, { download: (e: documentEnvelopes.IEnvelopeDocumentDto) => void, quickView: (e: documentEnvelopes.IEnvelopeDocumentDto) => void }>,
                    'actionlist' | 'columndefs' | 'datasourcepromise' | 'appscopeprovider' | 'selectedrows'>;
                envelopeRecipients: IEnvelopeRecipientVm[];
                envelopeRecipientsListView: Pick<uic.types.IListPageViewModel<IEnvelopeRecipientVm>, 'actionlist' | 'columndefs' | 'datasourcepromise'>;
                envelopeEvents: IEnvelopeDetailEventVM[];
                envelopeEventsListView: Pick<uic.types.IListPageViewModel<IEnvelopeDetailEventVM>, 'actionlist' | 'columndefs' | 'datasourcepromise'>;
                package: documentPackages.IPackageDto;
                documentsListIsOpen: boolean;
                recipientListIsOpen: boolean;
                eventHistoryIsOpen: boolean;
                loading: boolean;
            }

            private isViewing: boolean;

            // Injection notation needed for proper minification
            public static $inject: string[] = [
                "$stateParams",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                "admin.documentManagement.documentPackages.documentPackageService",
                "uiGridConstants",
                "$q",
                "downloadFileSvc",
                "quickViewFileSvc",
                "$scope",
                "uiAlertsService",
            ];

            constructor(
                params: IEnvelopeStateParams,
                documentEnvelopeService: documentEnvelopes.IDocumentEnvelopeService,
                documentPackageService: documentPackages.IDocumentPackageService,
                uiGridConstants: IUIGridConstants,
                $q: ng.IQService,
                private downloadFileSvc: util.interfaces.IDownloadService,
                private quickViewFileSvc: util.interfaces.IQuickViewService,
                $scope: ng.IScope,
                private uiAlertsService: uic.UiAlertsService,
            ) {
                let envelopeDetailPromise = documentEnvelopeService.getEnvelopeDetails(params.envelopeId).then(r => {
                    r.data.createdDate = new Date(r.data.createdDate);
                    r.data.releaseDate = r.data.releaseDate == null ? null : new Date(r.data.releaseDate);
                    r.data.statusDate = r.data.statusDate == null ? null : new Date(r.data.statusDate);
                    this.vm.envelopeDetails = r.data

                    return documentPackageService.getPackageSummary(r.data.packageId)
                        .then(r => {
                            this.vm.package = r.data;
                        })
                });

                let docPromise = documentEnvelopeService.getEnvelopeDocuments(params.envelopeId)
                    .then(r => {
                        r.data.forEach(d => {
                            (<any>d).isCheckboxRemoved = true;
                        });
                        this.vm.documents = r.data;
                        return r.data;
                    });


                let recPromise = documentEnvelopeService.getEnvelopeRecipients(params.envelopeId)
                    .then(r => {
                        r.data.forEach(d => { (<any>d).isCheckboxRemoved = true; });
                        this.vm.envelopeRecipients = r.data.map(d => {
                            let statusVm: string = null;
                            switch (d.status) {
                                case documentEnvelopes.EnvelopeRecipientStatus.Completed: {
                                    statusVm = "Completed"
                                    break;
                                }
                                case documentEnvelopes.EnvelopeRecipientStatus.Declined: {
                                    statusVm = "Declined"
                                    break;
                                }
                                case documentEnvelopes.EnvelopeRecipientStatus.Error: {
                                    statusVm = "Error"
                                    break;
                                }
                                case documentEnvelopes.EnvelopeRecipientStatus.Pending: {
                                    statusVm = "Waiting for Others"
                                    break;
                                }
                                case documentEnvelopes.EnvelopeRecipientStatus.Released: {
                                    statusVm = d.signerRole == recipients.SignerRole.Signer ? "Needs to Sign" :
                                        d.signerRole == recipients.SignerRole.Approver ? "Needs to Approve" :
                                            d.signerRole == recipients.SignerRole.CarbonCopy ? "Sent Copy" :
                                                null;
                                    break;
                                }
                                case documentEnvelopes.EnvelopeRecipientStatus.Viewed: {
                                    statusVm = "Viewed"
                                    break;
                                }
                            }

                            return {
                                displayName: d.displayName,
                                email: d.email,
                                equityHolderCode: d.equityHolderCode,
                                isCheckboxRemoved: true,
                                recipientIndex: d.recipientIndex,
                                signerRole: d.signerRole,
                                signerRoleDetail: d.signerRoleDetail,
                                status: d.status,
                                statusDate: d.statusDate == null ? null : new Date(d.statusDate),
                                statusDetail: d.statusDetail,
                                statusDetailVm: statusVm
                            }
                        });
                        return this.vm.envelopeRecipients;
                    });

                let eventPromise = documentEnvelopeService.getEnvelopeEvents(params.envelopeId)
                    .then(r => {
                        this.vm.envelopeEvents = r.data.map(d => {
                            return {
                                eventType: (d.eventTypeDetail.enum == documentManagement.documentEnvelopes.EnvelopeEventType.Released &&
                                    d.envelopeRecipientId !== undefined && d.envelopeRecipientId !== null && d.envelopeRecipientId > 0) ? "Released to Recipient" :
                                    d.eventTypeDetail.description,
                                message: d.message,
                                performedBy: d.performedBy,
                                timeStamp: d.timeStamp == null ? null : new Date(d.timeStamp)
                            }
                        });

                        var distinctEnvEvents = _.uniq(this.vm.envelopeEvents, v => _.keys(v).map(function (k) {
                            if (k === nameof<IEnvelopeDetailEventVM>('timeStamp') &&
                                new Date(v[k]).toDateString() !== undefined &&
                                new Date(v[k]).toDateString() !== null) {
                                return new Date(v[k]).toDateString();
                            } else {
                                return v[k];
                            }
                        }).join());
                        this.vm.envelopeEvents = distinctEnvEvents;
                        return this.vm.envelopeEvents;
                    });

                let docDownloadAction: uic.types.ICallbackAction = {
                    action: () => {
                        const ids = this.vm.documentsListView.selectedrows.map(r => {
                            r.isDownloading = true;
                            return r.docId;
                        });
                        documentEnvelopeService.getDocumentsContent(ids)
                            .then(d => {
                                const fileName = d.headers["content-disposition"].split("=").splice(-1)[0];
                                const contentType = d.headers["content-type"];
                                downloadFileSvc.downloadFile(d.data, fileName, contentType);
                            })
                            .catch(x => this.uiAlertsService.danger("Error retrieving document."))
                            .finally(() => this.vm.documentsListView.selectedrows.forEach(x => x.isDownloading = false));
                    },
                    disabled: () => !this.vm.documentsListView.selectedrows?.length
                        || this.vm.documentsListView.selectedrows.some(x => x.isDownloading),
                    displayName: "DOWNLOAD SELECTED"
                }

                this.vm = {
                    envelopeDetails: null,
                    envelopeEvents: null,
                    envelopeRecipients: null,
                    package: null,
                    documents: null,
                    documentsListIsOpen: true,
                    eventHistoryIsOpen: true,
                    recipientListIsOpen: true,
                    loading: true,
                    documentsListView: {
                        actionlist: [docDownloadAction],
                        selectedrows: [],
                        columndefs: [
                            {
                                field: nameOfChain(this.vm).prop("documents").prop(0).prop("documentCode").name,
                                displayName: "DOCUMENT CODE",
                                type: "string",
                                visible: true,
                                width: 150
                            },
                            {
                                field: nameOfChain(this.vm).prop("documents").prop(0).prop("name").name,
                                displayName: "DOCUMENT NAME",
                                type: "string",
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("documents").prop(0).prop("category").name,
                                displayName: "DOCUMENT CATEGORY",
                                type: "string",
                                visible: true,
                                width: 250
                            },
                            {
                                field: nameOfChain(this.vm).prop("documents").prop(0).prop("name").name,
                                displayName: "ACTIONS",
                                width: 90,
                                cellTemplate: "<div class='ui-grid-cell-contents actions-column'>" +
                                    "<i class='fa fa-download fa-lg fa-lw' ng-class='{\"fa-circle-o-notch fa-spin\":row.entity.isDownloading}' aria-hidden='true' ng-click='grid.appScope.download(row.entity)'></i>" +
                                    "<i class='fa fa-eye fa-lg fa-lw' ng-class='{\"fa-circle-o-notch fa-spin\":row.entity.isViewing}' aria-hidden='true' ng-click='grid.appScope.quickView(row.entity)'></i>" +
                                    "</div>",
                                filteringDisabled: true,
                                visible: true,
                                enableSorting: false,
                            }
                        ],
                        datasourcepromise: docPromise,
                        appscopeprovider: {
                            download: e => {
                                if (!e.isDownloading) {
                                    e.isDownloading = true;
                                    documentEnvelopeService.getDocumentsContent([e.docId])
                                        .then(d => {
                                            const fileName = d.headers["content-disposition"].split("=").splice(-1)[0];
                                            const contentType = d.headers["content-type"];
                                            this.downloadFileSvc.downloadFile(d.data, fileName, contentType);
                                        })
                                        .catch(x => this.uiAlertsService.danger("Error retrieving document."))
                                        .finally(() => e.isDownloading = false);
                                }
                            },
                            quickView: e => {
                                if (!this.isViewing) {
                                    this.isViewing = e.isViewing = true;
                                    documentEnvelopeService.getDocumentsContent([e.docId])
                                        .then(d => {
                                            const fileName = d.headers["content-disposition"].split("=").splice(-1)[0].replace(/['"]+/g, "");
                                            const contentType = d.headers["content-type"];
                                            this.quickViewFileSvc.quickViewFile(d.data, fileName, false, contentType);
                                        })
                                        .catch(x => this.uiAlertsService.danger("Error retrieving document."))
                                        .finally(() => this.isViewing = e.isViewing = false);
                                }
                            },
                        }
                    },
                    envelopeEventsListView: {
                        actionlist: [],
                        columndefs: [
                            {
                                field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("timeStamp").name,
                                displayName: "DATE",
                                type: "date",
                                cellFilter: "date:'MM/dd/yyyy hh:mm:ss'",
                                filterCellFiltered: true,
                                visible: true,
                                width: 200
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("eventType").name,
                                displayName: "EVENT",
                                type: "string",
                                filter: { type: "select" },
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("message").name,
                                displayName: "DETAILS",
                                type: "string",
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("performedBy").name,
                                displayName: "EVENT BY",
                                type: "string",
                                visible: true
                            },
                        ],
                        datasourcepromise: eventPromise,
                    },
                    envelopeRecipientsListView: {
                        actionlist: [],
                        columndefs: [
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("recipientIndex").name,
                                displayName: "ORDER",
                                type: "number",
                                sort: { direction: uiGridConstants.ASC },
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("displayName").name,
                                displayName: "NAME",
                                type: "string",
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("equityHolderCode").name,
                                displayName: "PARTICIPANT ID",
                                type: "string",
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("email").name,
                                displayName: "EMAIL",
                                type: "string",
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("signerRoleDetail").chain("description").name,
                                displayName: "ROLE",
                                type: "string",
                                filter: { type: "select" },
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("statusDetail").chain("description").name,
                                displayName: "STATUS",
                                type: "string",
                                filter: { type: "select" },
                                visible: true
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("statusDate").name,
                                displayName: "STATUS DATE",
                                type: "date",
                                cellFilter: "date:'MM/dd/yyyy'",
                                filterCellFiltered: true,
                                cellClass: 'grid-align-center',
                                headerCellClass: 'grid-align-center',
                                visible: true
                            },
                        ],
                        datasourcepromise: recPromise,
                    }
                };

                $q.all([envelopeDetailPromise, docPromise, recPromise, eventPromise])
                    .finally(() => { this.vm.loading = false; })
            }

            public get linkTypeDetail() {
                switch (this.vm.envelopeDetails?.linkType) {
                    case admin.documentManagement.recipients.RecipientLinkType.StockOption:
                    case admin.documentManagement.recipients.RecipientLinkType.RsAward:
                        return this.vm.envelopeDetails?.awardType;
                    default:
                        return this.vm.envelopeDetails?.linkTypeDetail.description;
                }
            }
        }

        angular.module("admin.documentManagement")
            .controller("admin.documentManagement.envelopeDetailController", EnvelopeDetail);
    })();
}