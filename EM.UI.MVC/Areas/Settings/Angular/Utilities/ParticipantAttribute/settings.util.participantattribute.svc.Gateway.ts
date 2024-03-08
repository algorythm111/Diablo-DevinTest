namespace settings.utilities {
    export class ParticipantAttributeGatewayService {

        private participantAttributeUrl: string = '/em/api/participantattribute';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getParticipantAttributes() {
            debugger;
            let getParticipantAttributesPromise = this.gatewaySvc.createResource('/EM/api/tax/items');//this.participantAttributeUrl
            return getParticipantAttributesPromise.query().$promise;
        }
        createParticipantAttribute = function (participantAttribute) {
            let createRulePromise = this.gatewaySvc.createResource(this.participantAttributeUrl);
            return createRulePromise.set(participantAttribute).$promise;
        }

    }
    angular.module('settings.util')
        .service('participantAttributeGatewaySvc', ParticipantAttributeGatewayService);
}