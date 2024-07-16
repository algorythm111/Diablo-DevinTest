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

        public updateGrantAttributeOrder(grantAttributesReorderList) {
            const updateGatewaySvcPromise = this.grantAttributeGatewaySvc.updateGrantAttributeOrder(grantAttributesReorderList);
            return updateGatewaySvcPromise;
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
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}