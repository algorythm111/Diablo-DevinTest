namespace settings.restrictions {
    export class FilteringService {

        isLoading: boolean = false;

        static readonly $inject = [
            'filteringGatewaySvc'
        ];

        constructor(
            private filteringGatewaySvc: FilteringGateway
        ) { }

        public getFilteringEntities() {
            return this.filteringGatewaySvc.getFilteringEntities();
        }

        public getFilterAttributeValuesById(attributeId, filterId) {
            return this.filteringGatewaySvc.getFilterAttributeValuesById(attributeId, filterId);
        }

        public getFilterStaticCategoryValuesById(staticCategoryId, filterId) {
            return this.filteringGatewaySvc.getFilterStaticCategoryValuesById(staticCategoryId, filterId);
        }

        public getFilteringEntitiyMembers(filterId) {
            return this.filteringGatewaySvc.getFilteringEntitiyMembers(filterId);
        }

        public saveFilterEntity(filterEntityName) {
            return this.filteringGatewaySvc.saveFilteringEntity(filterEntityName);
        }

        public saveFilterMembers(filterDTO: IFieldLevelRestrictionFilter) {
            return this.filteringGatewaySvc.saveFilterMembers(filterDTO);
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .service('filteringSvc', FilteringService);
    })();
}