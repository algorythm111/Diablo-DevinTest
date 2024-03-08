namespace settings.utilities {
    export class ParticipantAttributeService {
        public static readonly $inject = [
            "participantAttributeGatewaySvc"
        ];

        constructor(private participantAttributeGatewaySvc: ParticipantAttributeGatewayService) {
        }

     
        public getParticipantAttributes() {
            let getParticipantAttributesPromise = this.participantAttributeGatewaySvc.getParticipantAttributes();
            return getParticipantAttributesPromise;
        }

        public createParticipantAttribute(participantAttribute) {
            let createGatewaySvcPromise = this.participantAttributeGatewaySvc.createParticipantAttribute(participantAttribute);
            return createGatewaySvcPromise;
        }
    }

    angular.module('settings.util').service('participantAttributeSvc', ParticipantAttributeService);
}