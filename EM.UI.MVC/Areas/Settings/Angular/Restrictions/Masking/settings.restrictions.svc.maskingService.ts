namespace settings.restrictions {
    export class MaskingService {

        isLoading: boolean = false;

        static readonly $inject = [
            'maskingGatewaySvc'
        ];

        constructor(
            private maskingGatewaySvc: MaskingGateway
        ) { }

        public getMaskingEntities() {
            return this.maskingGatewaySvc.getMaskingEntities();
        }

        public getMaskingEntitiyMembers(maskId) {
            return this.maskingGatewaySvc.getMaskingEntitiyMembers(maskId);
        }

        public saveMaskEntity(maskEntityName, companyId) {
            return this.maskingGatewaySvc.saveMaskingEntity(maskEntityName, companyId);
        }

        public updateMaskEntity(mask) {
            return this.maskingGatewaySvc.updateMaskingEntity(mask);
        }

        public saveMaskMembers(maskId, maskMembers) {
            return this.maskingGatewaySvc.saveMaskMembers(maskId, maskMembers);
        }

        public deleteMaskEntities(maskIds) {
            return this.maskingGatewaySvc.deleteMaskEntities(maskIds);
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .service('maskingSvc', MaskingService);
    })();
}