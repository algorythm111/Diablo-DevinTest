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

        public updateGrantAttribute(grantAttribute) {
            return this.grantAttributeGatewaySvc.updateGrantAttribute(grantAttribute);
        }

        public deleteGrantAttribute(grantAttributeId) {
            return this.grantAttributeGatewaySvc.deleteGrantAttribute(grantAttributeId);
        }

        public getGrantAttributeById(participantAttributeId) {
            return this.grantAttributeGatewaySvc.getGrantAttributeById(participantAttributeId);
        }

        public isAttributeUsedInLogi(attributeName) {
            return this.grantAttributeGatewaySvc.isAttributeUsedInLogi(attributeName);
        }

        public refreshCubeAndSource(attributeName, isAdded) {
            return this.grantAttributeGatewaySvc.refreshCubeAndSource(attributeName, isAdded);
        }
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}