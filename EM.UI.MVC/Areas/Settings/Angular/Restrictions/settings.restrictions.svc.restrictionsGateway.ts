namespace settings.restrictions {
    export class RestrictionGateway {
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
            var maskingEntityMemberListResource = this.gatewaySvc.createResourceWithParams('/EM/api/fieldlevelrestrictionmasking/members', {maskId: maskId});
            var deferredValue = this.$q.defer();
            var actualPromise = maskingEntityMemberListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public saveMaskingEntity(maskName, companyId) {
            const createPlanResource = this.gatewaySvc.createResource(`/EM/api/fieldlevelrestrictionmasking`);
            return createPlanResource.set({ maskName: maskName, companyId: companyId }).$promise;
        }

    }

    (function () {
        angular.module("settings.restrictions")
            .service("restrictionGatewaySvc", RestrictionGateway);

    })();
}