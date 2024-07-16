namespace settings.utilities {
    export class GrantAttributeGatewayService {

        private grantAttributeUrl: string = '/em/api/grantattribute';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getGrantAttributes() {
            let getGrantAttributesPromise = this.gatewaySvc.createResource(this.grantAttributeUrl);
            return getGrantAttributesPromise.query().$promise;
        }
        createGrantAttribute = function (grantAttribute) {
            let createGrantAttributePromise = this.gatewaySvc.createResource(this.grantAttributeUrl);
            return createGrantAttributePromise.set(grantAttribute).$promise;
        }

        deleteGrantAttribute = function (grantAttributeId) {
            let deleteGrantAttributePromise = this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl + "/:id", { id: grantAttributeId });
            return deleteGrantAttributePromise.delete().$promise;
        }

        updateGrantAttributeOrder = function (grantAttributesReorderList) {
            const updateGrantAttributePromise = this.gatewaySvc.createResourceWithParams(this.grantAttributeUrl + "/displayorder");
            return updateGrantAttributePromise.update(grantAttributesReorderList).$promise;
        }

    }
    angular.module('settings.util')
        .service('grantAttributeGatewaySvc', GrantAttributeGatewayService);
}