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

        public getFilterAttributeValuesById(attributeId) {
            return this.filteringGatewaySvc.getFilterAttributeValuesById(attributeId);
        }

        public getFilterStaticCategoryValuesById(staticCategoryId) {
            return this.filteringGatewaySvc.getFilterStaticCategoryValuesById(staticCategoryId);
        }

        public getFilteringEntitiyMembers(filterId) {
            return this.filteringGatewaySvc.getFilteringEntitiyMembers(filterId);
        }

        public saveFilterEntity(filterEntityName) {
            return this.filteringGatewaySvc.saveFilteringEntity(filterEntityName);
        }

        public saveFilterMembers(filterId, filterMembers) {
            return this.filteringGatewaySvc.saveFilterMembers(filterId, filterMembers);
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .service('filteringSvc', FilteringService);
    })();
}