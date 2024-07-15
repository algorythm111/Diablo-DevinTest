namespace settings.utilities {
    export class GrantAttributeService {
        public static readonly $inject = [
            "grantAttributeGatewaySvc"
        ];

        constructor(private grantAttributeGatewaySvc: GrantAttributeGatewayService) {
        }


        public getGrantAttributes() {
            let getGrantAttributesPromise = this.grantAttributeGatewaySvc.getGrantAttributes();
            return getGrantAttributesPromise;
        }

        public createGrantAttribute(grantAttribute) {
            let createGatewaySvcPromise = this.grantAttributeGatewaySvc.createGrantAttribute(grantAttribute);
            return createGatewaySvcPromise;
        }

        public getGrantAttribute(grantAttributeId) {
            // TODOL Implement code for Insert
        }

        public updateGrantAttribute(grantAttribute) {
            // TODO: Implemet code for Update
        }

        public deleteGrantAttribute(grantAttributeId) {
            let deletePromise = this.grantAttributeGatewaySvc.deleteGrantAttribute(grantAttributeId);
            return deletePromise;
        }

        public getDataType() {
            let getPromise = this.grantAttributeGatewaySvc.getDataType();

            return getPromise;
        }
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}