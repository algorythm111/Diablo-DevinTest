namespace uic {
    export class CustomAttributeService {
        static $inject = ['customAttributeGateway'];

        public categories = [] as ICategoryDetails[];
        public grantAttributeCategories = [] as ICategoryDetails[];
        public participantAttributes = [] as IParticipantAttributes[];
        public participantAttributesCopy = [] as IParticipantAttributes[];
        public grantAttributesCopy = [] as IGrantAttributes[];
        public grantAttributeFilters = [] as IGrantAttributes[];

        constructor(private customAttributeGateway: CustomAttributeGateway) {
        }

        public getCategoryNames() {
            const getCategoryNamesPromise = this.customAttributeGateway.getCategoryNames();
            return getCategoryNamesPromise;
        }

        public getGrantAttributeCategoryNames() {
            const getGrantAttributeCategoryNamesPromise = this.customAttributeGateway.getGrantAttributeCategoryNames();
            return getGrantAttributeCategoryNamesPromise;
        }

        public getSelectedCategoryValues(id: any) {
            let categoryId = id;
            if (typeof id === 'object' && id !== null) {
                categoryId = id.id;
            }

            return this.customAttributeGateway.getSelectedCategoryValues(categoryId);
        }

        public getSelectedGrantAttributeCategoryValues(id: any) {
            let categoryId = id;
            if (typeof id === 'object' && id !== null) {
                categoryId = id.id;
            }

            return this.customAttributeGateway.getSelectedGrantAttributeCategoryValues(categoryId);
        }
    }

    angular.module('uic').service('customAttributeService', CustomAttributeService);
}