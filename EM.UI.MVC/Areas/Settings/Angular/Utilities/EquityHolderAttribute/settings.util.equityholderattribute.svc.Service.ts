namespace settings.utilities {
    export class EquityHolderAttributeService {
        public static readonly $inject = [
            "equityHolderAttributeGatewaySvc"
        ];

        constructor(private equityHolderAttributeGatewaySvc: EquityHolderAttributeGatewayService) {
        }


        public getEquityHolderAttributes() {
            const getEquityHolderAttributesPromise = this.equityHolderAttributeGatewaySvc.getEquityHolderAttributes();
            return getEquityHolderAttributesPromise;
        }

        public createEquityHolderAttribute(EquityHolderAttribute) {
            const createGatewaySvcPromise = this.equityHolderAttributeGatewaySvc.createEquityHolderAttribute(EquityHolderAttribute);
            return createGatewaySvcPromise;
        }

        public getEquityHolderAttribute(EquityHolderAttributeId) {
            const getDetailPromise = this.equityHolderAttributeGatewaySvc.getEquityHolderAttribute(EquityHolderAttributeId);
            return getDetailPromise;
        }

        public updateEquityHolderAttribute(EquityHolderAttribute) {
            const updateGatewaySvcPromise = this.equityHolderAttributeGatewaySvc.updateEquityHolderAttribute(EquityHolderAttribute);
            return updateGatewaySvcPromise;
        }

        public updateEquityHolderAttributeReordering(EquityHolderAttributesReorderList) {
            const updateGatewaySvcPromise = this.equityHolderAttributeGatewaySvc.updateEquityHolderAttributeReordering(EquityHolderAttributesReorderList);
            return updateGatewaySvcPromise;
        }

        public deleteEquityHolderAttribute(EquityHolderAttributeId) {
            const deletePromise = this.equityHolderAttributeGatewaySvc.deleteEquityHolderAttribute(EquityHolderAttributeId);
            return deletePromise;
        }

        public isAttributeUsedInLogi(attributeName) {
            return this.equityHolderAttributeGatewaySvc.isAttributeUsedInLogi(attributeName);
        }

        public refreshCubeAndSource(attributeName, isAdded) {
            return this.equityHolderAttributeGatewaySvc.refreshCubeAndSource(attributeName, isAdded);
        }
    }

    angular.module('settings.util').service('equityHolderAttributeSvc', EquityHolderAttributeService);
}