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
            //let getDetailPromise = this.participantAttributeGatewaySvc.getParticipantAttribute(participantAttributeId);
            //return getDetailPromise;
        }

        public updateGrantAttribute(grantAttribute) {
            //let updateGatewaySvcPromise = this.participantAttributeGatewaySvc.updateParticipantAttribute(participantAttribute);
            //return updateGatewaySvcPromise;
        }

        public deleteGrantAttribute(grantAttributeId) {
            let deletePromise = this.grantAttributeGatewaySvc.deleteGrantAttribute(grantAttributeId);
            return deletePromise;
        }


        public getCheckboxValue(val) {
            if (val)
                return 'Y';
            else
                return 'N';
        }
        public getCheckboxBoolean(val) {
            if (val === 'Y')
                return true;
            else
                return false;
        }
    }

    angular.module('settings.util').service('grantAttributeSvc', GrantAttributeService);
}