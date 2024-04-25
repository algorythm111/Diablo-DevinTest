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
            return this.gatewaySvc
                .createResourceWithParams('/em/api/fieldlevelrestrictionfilter/fieldlevelfilterstaticattrlist', { staticCategoryId: staticCategoryId, filterId: filterId })
                .query()
                .$promise;
        }

        public getFilteringEntitiyMembers(filterId) {
            return this.gatewaySvc
                .createResourceWithParams('/em/api/fieldlevelrestrictionfilter/getfilter/:filterId', { filterId: filterId })
                .query()
                .$promise;
        }

        public saveFilteringEntity(filterName) {
            const resource = this.gatewaySvc.createResource(`/em/api/fieldlevelrestrictionfilter/SaveFilter`);
            return resource.set({ filterName: filterName }).$promise;
        }

        public saveFilterMembers(filterDTO: IFieldLevelRestrictionFilter) {
            const resource = this.gatewaySvc.createResource(`/em/api/fieldlevelrestrictionfilter/savefieldLevelfilter`);
            return resource.set(filterDTO).$promise;
        }

    }

    (function () {
        angular.module("settings.restrictions")
            .service("filteringGatewaySvc", FilteringGateway);

    })();
}