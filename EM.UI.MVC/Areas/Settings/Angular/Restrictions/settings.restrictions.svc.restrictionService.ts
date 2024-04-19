namespace settings.restrictions {
    export class RestrictionService {

        isLoading: boolean = false;

        static readonly $inject = [
            'restrictionGatewaySvc'
        ];

        constructor(
            private restrictionGatewaySvc: RestrictionGateway
        ) { }

        public getMaskingEntities() {
            return this.restrictionGatewaySvc.getMaskingEntities();
        }

        public getMaskingEntitiyMembers(maskId) {
            return this.restrictionGatewaySvc.getMaskingEntitiyMembers(maskId);
        }

        public saveMaskEntity(maskEntityName, companyId) {
            return this.restrictionGatewaySvc.saveMaskingEntity(maskEntityName, companyId);
        }

        public saveMaskMembers(maskId, maskMembers) {
            return this.restrictionGatewaySvc.saveMaskMembers(maskId, maskMembers);
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .service('restrictionSvc', RestrictionService);
    })();
}