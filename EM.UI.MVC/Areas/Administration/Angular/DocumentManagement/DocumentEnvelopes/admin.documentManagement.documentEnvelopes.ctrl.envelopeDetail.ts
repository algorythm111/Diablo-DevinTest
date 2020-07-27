namespace admin.documentManagement.documentEnvelopes {
    (function () {
        angular.module("admin.documentManagement.documentEnvelopes")
            .controller("admin.documentManagement.documentEnvelopes.envelopeDetailController", [
                "$stateParams",
                "admin.documentManagement.documentEnvelopes.documentEnvelopeService",
                ($stateParams, documentEnvelopeService) => new EnvelopeDetail($stateParams, documentEnvelopeService)
            ]);

        interface IEnvelopeStateParams {
            packageId: number;
            entityId: number;
            linkType: recipients.RecipientLinkType;
        }

        class EnvelopeDetail implements ng.IController {
            vm: {
                entityId: number;
                envelopeDetails: IEnvelopeDetailDto;
                envelopeDocuments: IEnvelopeDocumentDto[];
                envelopeRecipients: IEnvelopeRecipientDto[];
                envelopeEvents: IEnvelopeEventDto[];
            }
            constructor(params: IEnvelopeStateParams,
                documentEnvelopeService: IDocumentEnvelopeService) {

                this.vm = {
                    entityId: params.entityId,
                    envelopeDetails: null,
                    envelopeDocuments: null,
                    envelopeEvents: null,
                    envelopeRecipients: null
                }

                documentEnvelopeService.getEnvelopeDetails(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        console.dir(r);
                        this.vm.envelopeDetails = r.data;
                    });
                documentEnvelopeService.getEnvelopeDocuments(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        console.dir(r);
                        this.vm.envelopeDocuments = r.data;
                    });
                documentEnvelopeService.getEnvelopeRecipients(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        console.dir(r);
                        this.vm.envelopeRecipients = r.data;
                    });
                documentEnvelopeService.getEnvelopeEvents(params.packageId, params.entityId, params.linkType)
                    .then(r => {
                        console.dir(r);
                        this.vm.envelopeEvents = r.data;
                    });
            }
        }
    })();
}