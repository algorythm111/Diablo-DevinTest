namespace settings.restrictions {
    export class FilteringGateway {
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

        public getFilteringEntities() {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/fieldlevelrestrictionfilter/getfieldlevelfilterattrlist")
                .query()
                .$promise;
        }

        public getFilterAttributeValuesById(attributeId, filterId) {

            const url = "/em/api/fieldlevelrestrictionfilter/fieldlevelfilterattrlist";
            const params = { attributeId: attributeId, filterId: filterId };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public getFilterStaticCategoryValuesById(staticCategoryId, filterId) {

            const url = "/em/api/fieldlevelrestrictionfilter/fieldlevelfilterstaticattrlist";
            const params = { staticCategoryId: staticCategoryId, filterId: filterId };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public getFilteringEntitiyMembers(filterId) {
            const resource = this.gatewaySvc.createResourceWithParams('/EM/api/fieldlevelrestrictionfilter/getfilter', { filterId: filterId });
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public saveFilteringEntity(filterName) {
            const resource = this.gatewaySvc.createResource(`/EM/api/fieldlevelrestrictionfilter/SaveFilter`);
            return resource.set({ filterName: filterName }).$promise;
        }

        public saveFilterMembers(filterId, filterMembers) {
            const resource = this.gatewaySvc.createResource(`/EM/api/fieldlevelrestrictionfilter/savefieldLevelfilter`);
            return resource.set({ filterId: filterId, filterMembers: filterMembers }).$promise;
        }

    }

    (function () {
        angular.module("settings.restrictions")
            .service("filteringGatewaySvc", FilteringGateway);

    })();
}