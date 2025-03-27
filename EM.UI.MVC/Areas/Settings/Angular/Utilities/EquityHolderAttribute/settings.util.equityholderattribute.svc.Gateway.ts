namespace settings.utilities {
    export class EquityHolderAttributeGatewayService {

        private EquityHolderAttributeUrl: string = '/em/api/equityholderattribute';
        private readonly LogiReportUrl: string = '/em/api/reports/logi';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getEquityHolderAttributes() {
            const getEquityHolderAttributesPromise = this.gatewaySvc.createResource(this.EquityHolderAttributeUrl);
            return getEquityHolderAttributesPromise.query().$promise;
        }
        createEquityHolderAttribute = function (equityHolderAttribute) {
            const createEquityHolderAttributePromise = this.gatewaySvc.createResource(this.EquityHolderAttributeUrl);
            return createEquityHolderAttributePromise.set(equityHolderAttribute).$promise;
        }
        updateEquityHolderAttribute = function (equityHolderAttribute) {
            const updateEquityHolderAttributePromise = this.gatewaySvc.createResourceWithParams(this.EquityHolderAttributeUrl + "/:id");
            return updateEquityHolderAttributePromise.update(equityHolderAttribute).$promise;
        }

        updateEquityHolderAttributeReordering = function (EquityHolderAttributeReorderList) {
            const updateEquityHolderAttributePromise = this.gatewaySvc.createResourceWithParams(this.EquityHolderAttributeUrl + "/displayorder");
            return updateEquityHolderAttributePromise.update(EquityHolderAttributeReorderList).$promise;
        }

        getEquityHolderAttribute(equityHolderAttributeId) {
            const getEquityHolderAttributePromise = this.gatewaySvc.createResourceWithParams(this.EquityHolderAttributeUrl + "/:id", { id: equityHolderAttributeId });
            return getEquityHolderAttributePromise.query().$promise;
        }
        deleteEquityHolderAttribute = function (equityHolderAttributeId) {
            const deleteEquityHolderAttributePromise = this.gatewaySvc.createResourceWithParams(this.EquityHolderAttributeUrl + "/:id", { id: equityHolderAttributeId });
            return deleteEquityHolderAttributePromise.delete().$promise;
        }
        isAttributeUsedInLogi = function (attributeName) {
            const isAttributeUsedInLogiPromise = this.gatewaySvc.createResourceWithParams(this.LogiReportUrl + "/checkAttributeExist", { attributeName: attributeName });
            return isAttributeUsedInLogiPromise.query().$promise;
        }

    }
    angular.module('settings.util')
        .service('equityHolderAttributeGatewaySvc', EquityHolderAttributeGatewayService);
}