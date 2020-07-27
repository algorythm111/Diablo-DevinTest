namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement")
            .controller("admin.documentManagement.envelopeDetailController", [
                "$stateParams",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                "admin.documentManagement.documentPackages.documentPackageService",
                ($stateParams, documentEnvelopeService, documentPackageService) => new EnvelopeDetail($stateParams, documentEnvelopeService, documentPackageService)
            ]);

        interface IEnvelopeStateParams {
            packageId: number;
            entityId: number;
            linkType: recipients.RecipientLinkType;
        }

        class EnvelopeDetail implements ng.IController {
            vm: {
                entityId: number;
                envelopeDetails: documentEnvelopes.IEnvelopeDetailDto;
                documents: documentEnvelopes.IEnvelopeDocumentDto[];
                documentsListView: Pick<uic.types.IListPageViewModel<documentEnvelopes.IEnvelopeDocumentDto>, 'columndefs' | 'datasourcepromise'>;
                envelopeRecipients: documentEnvelopes.IEnvelopeRecipientDto[];
                envelopeRecipientsListView: Pick<uic.types.IListPageViewModel<documentEnvelopes.IEnvelopeRecipientDto>, 'columndefs' | 'datasourcepromise'>;
                envelopeEvents: documentEnvelopes.IEnvelopeEventDto[];
                envelopeEventsListView: Pick<uic.types.IListPageViewModel<documentEnvelopes.IEnvelopeEventDto>, 'columndefs' | 'datasourcepromise'>;
                package: documentPackages.IPackageDto;
            }
            constructor(params: IEnvelopeStateParams,
                documentEnvelopeService: documentEnvelopes.IDocumentEnvelopeService,
                documentPackageService: documentPackages.IDocumentPackageService) {

                documentPackageService.getPackageSummary(params.packageId)
                    .then(r => {
                        this.vm.package = r.data;
                    })

                documentEnvelopeService.getEnvelopeDetails(params.packageId, params.entityId, params.linkType).then(r => r.data);

                let docPromise = documentEnvelopeService.getEnvelopeDocuments(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        this.vm.documents = r.data;
                        return r.data;
                    });
                let recPromise = documentEnvelopeService.getEnvelopeRecipients(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        this.vm.envelopeRecipients = r.data;
                        return r.data;
                    });
                let eventPromise = documentEnvelopeService.getEnvelopeEvents(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        this.vm.envelopeEvents = r.data;
                        return r.data;
                    });

                this.vm = {
                    entityId: params.entityId,
                    envelopeDetails: null,
                    envelopeEvents: null,
                    envelopeRecipients: null,
                    package: null,
                    documents: null,
                    documentsListView: {
                        columndefs: [
                            { field: nameOfChain(this.vm).prop("documents").prop(0).prop("name").name, displayName: "NAME", type: "string" },
                            { field: nameOfChain(this.vm).prop("documents").prop(0).prop("documentCode").name, displayName: "DOCUMENT CODE", type: "string" },
                            { field: nameOfChain(this.vm).prop("documents").prop(0).prop("category").name, displayName: "CATEGORY", type: "string" },
                        ],
                        datasourcepromise: docPromise
                    },
                    envelopeEventsListView: {
                        columndefs: [
                            { field: nameOfChain(this.vm).prop("envelopeEvents").prop(0).prop("eventType").name, displayName: "Event", type: "string" },
                        ],
                        datasourcepromise: eventPromise
                    },
                    envelopeRecipientsListView: {
                        columndefs: [
                            { field: nameOfChain(this.vm).prop("envelopeRecipients").prop(0).prop("signOrder").name, displayName: "Order", type: "number" },
                        ],
                        datasourcepromise: recPromise
                    }
                };
            }
        }
    })();
}