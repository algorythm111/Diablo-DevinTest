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