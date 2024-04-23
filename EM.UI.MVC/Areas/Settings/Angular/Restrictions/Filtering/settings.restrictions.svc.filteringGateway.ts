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
            const resource = this.gatewaySvc.createResource('/EM/api/fieldlevelrestrictionfilter/getfieldlevelfilterattrlist');
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public getFilterAttributeValuesById(attributeId) {
            const resource = this.gatewaySvc.createResourceWithParams('/EM/api/fieldlevelrestrictionfilter/fieldlevelfilterattrlist/:attributeId', { attributeId: attributeId });
            const deferredValue = this.$q.defer();
            const actualPromise = resource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }

        public getFilterStaticCategoryValuesById(staticCategoryId) {
            const resource = this.gatewaySvc.createResourceWithParams('/EM/api/fieldlevelrestrictionfilter/fieldlevelfilterstaticattrlist/:staticCategoryId', { staticCategoryId: staticCategoryId });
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