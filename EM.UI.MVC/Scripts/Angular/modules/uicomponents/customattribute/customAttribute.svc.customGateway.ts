namespace uic {
    export class CustomAttributeGateway {
        static $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {
        }

        public getCategoryNames() {
            const getCategoryNamePromise = this.gatewaySvc.createResource('/EM/api/EquityHolderAttribute/names');
            return getCategoryNamePromise.query().$promise;
        }

        public getGrantAttributeCategoryNames() {
            const getGrantAttributeCategoryNamePromise = this.gatewaySvc.createResource('/EM/api/GrantAttribute/grantattributenames');
            return getGrantAttributeCategoryNamePromise.query().$promise;
        }

        public getSelectedCategoryValues(id) {
            const getSelectedCategorValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/EquityHolderAttributeMapping/:id/participantValues', { id: id }, true);
            return getSelectedCategorValuesPromise.query({ id: id }).$promise;
        }

        public getSelectedGrantAttributeCategoryValues(id) {
            const getSelectedGrantAttributeCategorValuesPromise = this.gatewaySvc.createResourceWithParams('/EM/api/GrantAttribute/:id/grantAttributeValues', { id: id }, true);
            return getSelectedGrantAttributeCategorValuesPromise.query({ id: id }).$promise;
        }
    }

    angular.module('uic').service('customAttributeGateway', CustomAttributeGateway);
}