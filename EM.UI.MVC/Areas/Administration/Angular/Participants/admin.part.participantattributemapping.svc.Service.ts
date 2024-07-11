namespace admin.participants {
    export class ParticipantAttributeMappingService {
        public static readonly $inject = [
            "participantAttributeMappingGatewaySvc"
        ];

        constructor(private participantAttributeMappingGateway: ParticipantAttributeMappingGatewayService) {
        }

        public getParticipantAttributesForAutocomplete() {
            const getPAMappingPromise = this.participantAttributeMappingGateway.getParticipantAttributesForAutocomplete();
            return getPAMappingPromise;
        }
    }

    angular.module('admin.participants').service('participantAttributeMappingSvc', ParticipantAttributeMappingService);
}