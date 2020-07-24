namespace admin.documentManagement.documentEnvelopes {
    (function () {
        angular.module("admin.documentManagement.documentEnvelopes")
            .controller("admin.documentManagement.documentEnvelopes.envelopeDetailController", [
                "$stateParams",
                ($stateParams) => new EnvelopeDetail($stateParams)
            ]);

        interface IEnvelopeStateParams {
            packageId: number;
            entityId: number;
        }

        class EnvelopeDetail implements ng.IController {
            constructor(params: IEnvelopeStateParams) {
                console.dir(params);
            }
        }
    })();
}