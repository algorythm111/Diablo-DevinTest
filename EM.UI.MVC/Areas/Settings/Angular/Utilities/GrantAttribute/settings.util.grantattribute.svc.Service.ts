namespace settings.utilities {
    export class GrantAttributeService {
        public static readonly $inject = [
            "grantAttributeGatewaySvc"
        ];

        constructor(private grantAttributeGatewaySvc: GrantAttributeGatewayService) {
        }


        public getGrantAttributes() {
            return this.grantAttributeGatewaySvc.getGrantAttributes();
        }

        public updateGrantAttributeOrder(grantAttributesReorderList: IGrantAttributeUpdateDisplayOrder[]): IPromise<ISaveResult> {
            return this.grantAttributeGatewaySvc.updateGrantAttributeOrder(grantAttributesReorderList);
        }

        public createGrantAttribute(grantAttribute) {
            return this.grantAttributeGatewaySvc.createGrantAttribute(grantAttribute);
        }

        public getGrantAttribute(grantAttributeId) {
            // TODOL Implement code for Insert
        }

        public updateGrantAttribute(grantAttribute) {
            // TODO: Implemet code for Update
        }

        public deleteGrantAttribute(grantAttributeId) {
            return this.grantAttributeGatewaySvc.deleteGrantAttribute(grantAttributeId);
        }

        public getDataType() {
            return this.grantAttributeGatewaySvc.getDataType();
        }
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}