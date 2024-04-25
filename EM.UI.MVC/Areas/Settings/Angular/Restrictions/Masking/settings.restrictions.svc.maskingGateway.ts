namespace settings.restrictions {
    export class MaskingGateway {
        static readonly $inject = [
            "$resource",
            "gatewaySvc",
            "$q"
        ];

        constructor(
            private $resource,
            private gatewaySvc: GatewayService,
            private $q: ng.IQService
        ) { }

        public getMaskingEntities() {
            var maskingEntityListResource = this.gatewaySvc.createResource('/EM/api/fieldlevelrestrictionmasking');
            var deferredValue = this.$q.defer();
            var actualPromise = maskingEntityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public getMaskingEntitiyMembers(maskId) {
            var maskingEntityMemberListResource = this.gatewaySvc.createResourceWithParams('/EM/api/fieldlevelrestrictionmasking/members', { maskId: maskId });
            var deferredValue = this.$q.defer();
            var actualPromise = maskingEntityMemberListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public saveMaskingEntity(maskName, companyId) {
            const createMaskingEntityResource = this.gatewaySvc.createResource(`/EM/api/fieldlevelrestrictionmasking`);
            return createMaskingEntityResource.set({ maskName: maskName, companyId: companyId }).$promise;
        }

        public updateMaskingEntity(mask) {
            const updateMaskingEntityResource = this.gatewaySvc.createResourceWithParams(`/EM/api/fieldlevelrestrictionmasking`, {});
            return updateMaskingEntityResource.update({ maskId: mask.id, maskName: mask.name}).$promise;
        }

        public saveMaskMembers(maskId, maskMembers) {
            const createMaskMemberResource = this.gatewaySvc.createResource(`/EM/api/fieldlevelrestrictionmasking/members`);
            return createMaskMemberResource.set({ maskId: maskId, maskMembers: maskMembers }).$promise;
        }

        public deleteMaskEntities(maskIds) {
            const deleteMaskingResource = this.gatewaySvc.createResourceWithParams(`/EM/api/fieldlevelrestrictionmasking`, { maskIds: maskIds });
            return deleteMaskingResource.delete().$promise;
        }

    }

    (function () {
        angular.module("settings.restrictions")
            .service("maskingGatewaySvc", MaskingGateway);

    })();
}