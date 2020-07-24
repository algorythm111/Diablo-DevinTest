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
            constructor(params: IEnvelopeStateParams,
                documentEnvelopeService: IDocumentEnvelopeService) {

                documentEnvelopeService.getEnvelopeDetails(params.packageId, params.entityId, params.linkType);
                documentEnvelopeService.getEnvelopeDocuments(params.packageId, params.entityId, params.linkType);
                documentEnvelopeService.getEnvelopeRecipients(params.packageId, params.entityId, params.linkType);
                documentEnvelopeService.getEnvelopeEvents(params.packageId, params.entityId, params.linkType);
            }
        }
    })();
}