namespace settings.utilities {
    export class GrantAttributeGatewayService {

        private grantAttributeUrl: string = '/em/api/grantattribute';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getGrantAttributes() {
            const getGrantAttributesPromise = this.gatewaySvc.createResource(this.grantAttributeUrl);
            return getGrantAttributesPromise.query().$promise;
        }
        createGrantAttribute = function (grantAttribute) {
            const createGrantAttributePromise = this.gatewaySvc.createResource(this.grantAttributeUrl);
            return createGrantAttributePromise.set(grantAttribute).$promise;
        }

        deleteGrantAttribute = function (grantAttributeId) {
            const deleteGrantAttributePromise = this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl + "/:id", { id: grantAttributeId });
            return deleteGrantAttributePromise.delete().$promise;
        }

        getDataType = function () {
            const dataTypes = this.gatewaySvc.createResource(this.grantAttributeUrl + '/getgrantattributedatatypes');
            return dataTypes.query().$promise;
        }

    }
    angular.module('settings.util')
        .service('grantAttributeGatewaySvc', GrantAttributeGatewayService);
}