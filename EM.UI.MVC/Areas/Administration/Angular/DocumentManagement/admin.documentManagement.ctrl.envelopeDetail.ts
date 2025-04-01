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
            notificationQueueId: number;
            notificationTemplateCode: string;
        }

        class EnvelopeDetailController implements ng.IController {
            vm: {
                envelopeDetails: documentEnvelopes.IEnvelopeDetailDto;
                documents: documentEnvelopes.IEnvelopeDocumentDto[];
                documentsListView: Pick<uic.types.IListPageGridViewModel<documentEnvelopes.IEnvelopeDocumentDto, { download: (e: documentEnvelopes.IEnvelopeDocumentDto) => void, quickView: (e: documentEnvelopes.IEnvelopeDocumentDto) => void }>,
                    'actionlist' | 'columndefs' | 'datasourcepromise' | 'appscopeprovider' | 'selectedrows'>;
                envelopeRecipients: IEnvelopeRecipientVm[];
                envelopeRecipientsListView: Pick<uic.types.IListPageViewModel<IEnvelopeRecipientVm>, 'actionlist' | 'columndefs' | 'datasourcepromise'>;
                envelopeEvents: IEnvelopeDetailEventVM[];
                envelopeEventsListView: Pick<uic.types.IListPageViewModel<IEnvelopeDetailEventVM>, 'actionlist' | 'columndefs' | 'datasourcepromise'>;
                documentsListIsOpen: boolean;
                recipientListIsOpen: boolean;
                eventHistoryIsOpen: boolean;
                loading: boolean;
            }

            public entityUrl: string;
            private isViewing: boolean;

            // Injection notation needed for proper minification
            public static $inject: string[] = [
                "$stateParams",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                "uiGridConstants",
                "$q",
                "downloadFileSvc",
                "quickViewFileSvc",
                "uiAlertsService",
                "$window",
            ];

            constructor(
                params: IEnvelopeStateParams,
                documentEnvelopeService: documentEnvelopes.DocumentEnvelopeService,
                uiGridConstants: uiGrid.IUiGridConstants,
                $q: ng.IQService,
                private downloadFileSvc: util.interfaces.IDownloadService,
                private quickViewFileSvc: util.interfaces.IQuickViewService,
                private uiAlertsService: uic.UiAlertsService,
                private $window: ng.IWindowService,
            ) {
                const envelopeDetailPromise = documentEnvelopeService.getEnvelopeDetails(params.envelopeId)
                    .then(r => {
                        this.vm.envelopeDetails = r.data;
                        this.entityUrl = this.getEntityUrl(this.vm.envelopeDetails);
                    });

                const docPromise = documentEnvelopeService.getEnvelopeDocuments(params.envelopeId)
                    .then(r => {
                        r.data.forEach(d => {
                            (<any>d).isCheckboxRemoved = true;
                        });
                        this.vm.documents = r.data;
                        return r.data;
                    });


                const recPromise = documentEnvelopeService.getEnvelopeRecipients(params.envelopeId)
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
                                    statusVm = d.signerRole == recipients.SignerRole.Signer
                                        ? "Needs to Sign"
                                        : d.signerRole == recipients.SignerRole.Approver
                                            ? "Needs to Approve"
                                            : d.signerRole == recipients.SignerRole.CarbonCopy
                                                ? "Sent Copy"
                                                : null;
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

                const eventPromise = documentEnvelopeService.getEnvelopeEvents(params.envelopeId)
                    .then(r => {
                        const events = r.data.map(d => {
                            return {
                                eventType: (d.eventTypeDetail.enum == documentEnvelopes.EnvelopeEventType.Released
                                    && d.envelopeRecipientId > 0)
                                    ? "Released to Recipient"
                                    : d.eventTypeDetail.description,
                                message: d.message,
                                performedBy: d.performedBy,
                                notificationQueueId: d.notificationQueueId,
                                notificationTemplateCode: d.notificationTemplateCode,
                                timeStamp: d.timeStamp == null ? null : new Date(d.timeStamp)
                            } as IEnvelopeDetailEventVM;
                        });

                        // some events duplicate because they come from both vendor and EM
                        // do not show events if they are the same within 10 minutes
                        const filtered = events.filter(
                            (event, index, self) => index === self.findIndex(
                                x => event.eventType === x.eventType
                                    && event.message === x.message
                                    && event.performedBy === x.performedBy
                                    && event.notificationQueueId === x.notificationQueueId
                                    && angular.isDate(event.timeStamp)
                                    && angular.isDate(x.timeStamp)
                                    && Math.abs(event.timeStamp.getTime() - x.timeStamp.getTime()) < 10 * 60 * 1000
                            ));

                        return filtered;
                    });

                const docDownloadAction: uic.types.ICallbackAction = {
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
                };

                const viewEnvelopeAction: uic.types.ICallbackAction = {
                    action: () => {
                        this.$window.open(this.vm.envelopeDetails.vendorAccessURL, '_blank');
                    },
                    disabled: () => !this.vm.envelopeDetails?.vendorAccessURL,
                    displayName: "VIEW ENVELOPE",
                }

                this.vm = {
                    envelopeDetails: null,
                    envelopeEvents: null,
                    envelopeRecipients: null,
                    documents: null,
                    documentsListIsOpen: true,
                    eventHistoryIsOpen: true,
                    recipientListIsOpen: true,
                    loading: true,
                    documentsListView: {
                        actionlist: [docDownloadAction, viewEnvelopeAction],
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
                                filter: { type: "select" },
                                visible: true,
                                width: 250
                            },
                            {
                                field: nameOfChain(this.vm).prop("documents").prop(0).prop("name").name,
                                displayName: "ACTIONS",
                                width: 90,
                                cellTemplate: `<div class='ui-grid-cell-contents actions-column'>` +
                                    `<i class='icon-btn ri-lg' ng-disabled='row.entity.isDownloading' ng-class='{"ri-loader-4-line ri-spin":row.entity.isDownloading, "ri-file-download-line": !row.entity.isDownloading}' aria-hidden='true' ng-click='grid.appScope.download(row.entity)'></i>` +
                                    `<i class='icon-btn ri-lg' ng-disabled='row.entity.isViewing' ng-class='{"ri-loader-4-line ri-spin":row.entity.isViewing, "ri-search-eye-line": !row.entity.isViewing}' aria-hidden='true' ng-click='grid.appScope.quickView(row.entity)'></i>` +
                                    `</div>`,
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
                                cellFilter: "companyDateTime",
                                filterCellFiltered: true,
                                visible: true,
                                width: 200
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("eventType").name,
                                displayName: "EVENT",
                                type: "string",
                                filter: { type: "select" },
                                visible: true,
                                width: 250,
                                cellTooltip: (row, col) => row.entity.notificationTemplateCode,
                            },
                            {
                                field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("message").name,
                                displayName: "DETAILS",
                                type: "string",
                                visible: true,
                                cellTooltip: true,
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
                                width: 80,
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
                                cellFilter: "companyDate",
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

            public get linkTypeLabel() {
                if (!this.vm?.envelopeDetails) return 'LINKED TO';
                switch (this.vm.envelopeDetails.linkType) {
                    case void 0:
                        return 'LINKED TO - NONE';
                    case recipients.RecipientLinkType.StockOption:
                    case recipients.RecipientLinkType.RsAward:
                        return `LINKED TO - ${this.vm.envelopeDetails.awardType}`;
                    default:
                        return `LINKED TO - ${this.vm.envelopeDetails.linkTypeDetail?.description}`;
                }
            }

            private getEntityUrl(model: documentEnvelopes.IEnvelopeDetailDto) {
                const recipientLinkType = model?.linkTypeDetail?.enum;
                const entityId = model?.entityId;
                const awardType = model?.awardType;
                switch (recipientLinkType) {
                    case recipients.RecipientLinkType.CompanyContact:
                        return `/em/Settings/Company/CompanyContactDetails/${entityId}`;
                    case recipients.RecipientLinkType.EquityHolder:
                        return `/em/Administration/Participants/Detail/${entityId}`;
                    case recipients.RecipientLinkType.Exercise:
                        return `/EM/Administration/Transactions/Index#/Transactions/EquityTransactions/TransactionDetails/${entityId}/Detail`;
                    case recipients.RecipientLinkType.RsAward:
                    case recipients.RecipientLinkType.StockOption:
                        return `/em/Administration/Grants/Detail/${awardType}/${entityId}`;
                    case recipients.RecipientLinkType.SecurityIssue:
                        return `/em/Administration/Transactions/Index#/Transactions/SecurityTransactions/${entityId}/Details`;
                    case recipients.RecipientLinkType.RsEvent:
                        return `/em/Administration/Transactions/Index#/Transactions/EquityTransactions/TransactionDetails/${entityId}/RSEvent`;
                    case recipients.RecipientLinkType.PIURepurchase:
                        return `/em/Administration/Transactions/Index#/Transactions/EquityTransactions/TransactionDetails/${entityId}/PiuRepurchaseEvent`;
                    case recipients.RecipientLinkType.SeedCapitalIssue:
                        return `/em/Administration/Transactions/SeedCapital#/Details/${entityId}/Profile`;
                    case recipients.RecipientLinkType.Plan:
                    case recipients.RecipientLinkType.Security:
                    case recipients.RecipientLinkType.DistributionGroup:
                    case recipients.RecipientLinkType.GrantPackageCode:
                        return null;
                }
            }
        }

        angular.module("admin.documentManagement")
            .controller("admin.documentManagement.envelopeDetailController", EnvelopeDetailController);
    })();
}