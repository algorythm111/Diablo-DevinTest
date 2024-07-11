namespace admin.participants {
    export class ParticipantAttributeMappingGatewayService {
        private url: string = '/em/api/pamapping';

        public static readonly $inject = ['gatewaySvc'];
        constructor(private gatewaySvc: GatewayService) {}

        getParticipantAttributesForAutocomplete() {
            const getPAMappingPromise = this.gatewaySvc.createResource(this.url);
            return getPAMappingPromise.query().$promise;
        }

    }
    angular.module('admin.participants')
        .service('participantAttributeMappingGatewaySvc', ParticipantAttributeMappingGatewayService);
}