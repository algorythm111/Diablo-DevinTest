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
                envelopeDocuments: documentEnvelopes.IEnvelopeDocumentDto[];
                envelopeRecipients: documentEnvelopes.IEnvelopeRecipientDto[];
                envelopeEvents: documentEnvelopes.IEnvelopeEventDto[];
                package: documentPackages.IPackageDto;
            }
            constructor(params: IEnvelopeStateParams,
                documentEnvelopeService: documentEnvelopes.IDocumentEnvelopeService,
                documentPackageService: documentPackages.IDocumentPackageService) {

                this.vm = {
                    entityId: params.entityId,
                    envelopeDetails: null,
                    envelopeDocuments: null,
                    envelopeEvents: null,
                    envelopeRecipients: null,
                    package: null
                }

                documentPackageService.getPackageSummary(params.packageId)
                    .then(r => {
                        this.vm.package = r.data;
                    })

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