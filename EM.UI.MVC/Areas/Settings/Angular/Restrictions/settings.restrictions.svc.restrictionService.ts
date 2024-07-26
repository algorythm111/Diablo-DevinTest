namespace settings.restrictions {
    export class RestrictionService {

        isLoading: boolean = false;

        static readonly $inject = [
            'restrictionGatewaySvc'
        ];

        constructor(
            private restrictionGatewaySvc: RestrictionGateway
        ) { }

        public getUserRestrictions() {
            return this.restrictionGatewaySvc.getUserRestrictions();
        }

        public saveRestriction(userIds: number[], id: number, type: RestrictionType) {
            return this.restrictionGatewaySvc.saveRestriction(userIds, id, type);
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .service('restrictionSvc', RestrictionService);
    })();
}