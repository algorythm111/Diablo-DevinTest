namespace settings.utilities {
    export class GrantAttributeService {
        public static readonly $inject = [
            "grantAttributeGatewaySvc"
        ];
        private cacheDataType;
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
            return this.grantAttributeGatewaySvc.updateParticipantAttribute(grantAttribute);
        }

        public deleteGrantAttribute(grantAttributeId) {
            return this.grantAttributeGatewaySvc.deleteGrantAttribute(grantAttributeId);
        }

        public getDataType() {
            if (!this.cacheDataType) {
                this.cacheDataType = this.grantAttributeGatewaySvc.getDataType();
            }
            return this.cacheDataType;
        }


        public getGrantAttributeById(participantAttributeId) {
            return this.grantAttributeGatewaySvc.getGrantAttributeById(participantAttributeId);
        }
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}