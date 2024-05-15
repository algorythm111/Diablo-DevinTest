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

        public getUserRestrictions() {
            var userRestrictionListResource = this.gatewaySvc.createResource('/EM/api/Restriction/Users');
            var deferredValue = this.$q.defer();
            var actualPromise = userRestrictionListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public saveRestriction(userIds: number[], id: number, type: RestrictionType) {
            const createUserRestriction = this.gatewaySvc.createResource(`/EM/api/Restriction`);
            return createUserRestriction.set({ userIds: userIds, restrictions: [{ id: id, type:Number(type)}] }).$promise;
        }
    }

    (function () {
        angular.module("settings.restrictions")
            .service("restrictionGatewaySvc", RestrictionGateway);

    })();
}