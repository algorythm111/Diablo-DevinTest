namespace settings.utilities {
    export class GrantAttributeService {
        public static readonly $inject = [
            "grantAttributeGatewaySvc"
        ];

        constructor(private grantAttributeGatewaySvc: GrantAttributeGatewayService) {
        }


        public getGrantAttributes() {
            const getGrantAttributesPromise = this.grantAttributeGatewaySvc.getGrantAttributes();
            return getGrantAttributesPromise;
        }

        public updateGrantAttributeOrder(grantAttributesReorderList: IGrantAttributeUpdateDisplayOrder[]): IPromise<ISaveResult> {
            return this.grantAttributeGatewaySvc.updateGrantAttributeOrder(grantAttributesReorderList);
        }

        public createGrantAttribute(grantAttribute) {
            const createGatewaySvcPromise = this.grantAttributeGatewaySvc.createGrantAttribute(grantAttribute);
            return createGatewaySvcPromise;
        }

        public getGrantAttribute(grantAttributeId) {
            // TODOL Implement code for Insert
        }

        public updateGrantAttribute(grantAttribute) {
            // TODO: Implemet code for Update
        }

        public deleteGrantAttribute(grantAttributeId) {
            const deletePromise = this.grantAttributeGatewaySvc.deleteGrantAttribute(grantAttributeId);
            return deletePromise;
        }
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}