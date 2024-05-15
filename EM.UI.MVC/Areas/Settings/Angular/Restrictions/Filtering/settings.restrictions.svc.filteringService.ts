namespace settings.restrictions {
    export class FilteringService {

        isLoading: boolean = false;

        static readonly $inject = [
            'filteringGatewaySvc'
        ];

        constructor(
            private filteringGatewaySvc: FilteringGateway
        ) { }

        getFilteringEntities() {
            return this.filteringGatewaySvc.getFilteringEntities();
        }

        getFilterAttributeValuesById(attributeId: number, filterId: number) {
            return this.filteringGatewaySvc.getFilterAttributeValuesById(attributeId, filterId);
        }

        getFilterStaticCategoryValuesById(staticCategoryId: number, filterId: number) {
            return this.filteringGatewaySvc.getFilterStaticCategoryValuesById(staticCategoryId, filterId);
        }

        getFilteringEntitiyMembers(filterId: number) {
            return this.filteringGatewaySvc.getFilteringEntitiyMembers(filterId);
        }

        saveFilteringEntity(filterName: string) {
            return this.filteringGatewaySvc.saveFilteringEntity(filterName);
        }

        saveFilterMembers(filterDTO: IFieldLevelRestrictionFilter) {
            return this.filteringGatewaySvc.saveFilterMembers(filterDTO);
        }

        deleteFilterEntities(filterId: number[]) {
            return this.filteringGatewaySvc.deleteFilterEntities(filterId);
        }

        updatefilterEntity(filter) {
            return this.filteringGatewaySvc.updatefilterEntity(filter);
        }


    }

    (function () {
        angular.module('settings.restrictions')
            .service('filteringSvc', FilteringService);
    })();
}