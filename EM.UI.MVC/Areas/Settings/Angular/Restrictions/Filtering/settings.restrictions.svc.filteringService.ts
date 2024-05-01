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
    }

    (function () {
        angular.module('settings.restrictions')
            .service('filteringSvc', FilteringService);
    })();
}