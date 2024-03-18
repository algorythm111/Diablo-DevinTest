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
        public getCheckboxValue(val) {
            if (val)
                return 'Y';
            else
                return 'N';
        }
    }

    angular.module('settings.util').service('participantAttributeSvc', ParticipantAttributeService);
}