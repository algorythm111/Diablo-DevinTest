namespace settings.restrictions {
    export class FilteringGateway {
        static readonly $inject = [
            "gatewaySvc"
        ];

        constructor(private gatewaySvc: GatewayService) { }

        getFilteringEntities() {
            const url = "/em/api/fieldlevelrestrictionfilter/getfieldlevelfilterattrlist";
            return this.gatewaySvc
                .createResourceWithParams(url)
                .query()
                .$promise;
        }

        getFilterAttributeValuesById(attributeId: number, filterId: number) {

            const url = "/em/api/fieldlevelrestrictionfilter/fieldlevelfilterattrlist";
            const params = { attributeId: attributeId, filterId: filterId };
            return this.gatewaySvc
                .createResourceWithParams(url, params, true)
                .query()
                .$promise;
        }

        getFilterStaticCategoryValuesById(staticCategoryId: number, filterId: number) {
            const url = "/em/api/fieldlevelrestrictionfilter/fieldlevelfilterstaticattrlist";
            const params = { staticCategoryId: staticCategoryId, filterId: filterId };
            return this.gatewaySvc
                .createResourceWithParams(url, params, true)
                .query()
                .$promise;
        }

        getFilteringEntitiyMembers(filterId: number) {
            const url = "/em/api/fieldlevelrestrictionfilter/getfilter/:filterId";
            const params = { filterId: filterId };
            return this.gatewaySvc
                .createResourceWithParams(url, params)
                .query()
                .$promise;
        }

        saveFilteringEntity(filterName: string) {
            const url = "/em/api/fieldlevelrestrictionfilter/SaveFilter";
            const resource = this.gatewaySvc.createResource(url);
            return resource.set({ filterName: filterName }).$promise;
        }

        saveFilterMembers(filterDTO: IFieldLevelRestrictionFilter) {
            const url = "/em/api/fieldlevelrestrictionfilter/savefieldLevelfilter"
            const resource = this.gatewaySvc.createResource(url);
            return resource.set(filterDTO).$promise;
        }

        deleteFilterEntities(filterIds: number[]) {
            const url = "/em/api/fieldlevelrestrictionfilter/deletefilter";
            const params = { filterIds: filterIds };
            return this.gatewaySvc
                .createResourceWithParams(url, params)
                .delete()
                .$promise;
        }

        updatefilterEntity(filter) {
            const url = "/em/api/fieldlevelrestrictionfilter/SaveFilter";
            const params = {
                FilterId: filter.id,
                FilterName: filter.name  
            };
            return this.gatewaySvc.createResource(url).set(params).$promise;
        }

    }

    (function () {
        angular.module("settings.restrictions")
            .service("filteringGatewaySvc", FilteringGateway);

    })();
}