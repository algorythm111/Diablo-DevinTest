namespace settings.utilities {
    export class TransactionAttributeGatewayService {
        private transactionAttributeUrl: string = '/em/api/transactionattribute';
        private readonly LogiReportUrl: string = '/em/api/reports/logi';

        public static readonly $inject = ['gatewaySvc'];

        constructor(private gatewaySvc: GatewayService) {

        }

        //Methods: Public
        getTransactionAttributes() {
            const getTransactionAttributesPromise = this.gatewaySvc.createResource(this.transactionAttributeUrl);
            return getTransactionAttributesPromise.query().$promise;
        }
        createTransactionAttribute = function (transactionAttribute) {
            const createTransactionAttributePromise = this.gatewaySvc.createResource(this.transactionAttributeUrl);
            return createTransactionAttributePromise.set(transactionAttribute).$promise;
        }
        updateTransactionAttributeOrder = function (transactionAttributesReorderList: ITransactionAttributeUpdateDisplayOrder[]): IPromise<ISaveResult> {
            return this.gatewaySvc.createResourceWithParams(this.transactionAttributeUrl + "/displayorder").update(transactionAttributesReorderList).$promise
        }

        getTransactionAttributeById(transactionAttributeId) {
            const getTransactionAttributePromise = this.gatewaySvc.createResourceWithParams(this.transactionAttributeUrl + "/id", { id: transactionAttributeId });
            return getTransactionAttributePromise.query().$promise;
        }

        isAttributeUsedInLogi = function (attributeName) {
            const isAttributeUsedInLogiPromise = this.gatewaySvc.createResourceWithParams(this.LogiReportUrl + "/checkAttributeExist", { attributeName: attributeName });
            return isAttributeUsedInLogiPromise.query().$promise;
        }

        updateTransactionAttribute(transactionAttribute) {
            const updateTranAttributePromise = this.gatewaySvc.createResourceWithParams(this.transactionAttributeUrl + "/:id");
            return updateTranAttributePromise.update(transactionAttribute).$promise;
        }
        deleteTransactionAttribute = function (transactionAttributeId) {
            const deleteTranAttributePromise = this.gatewaySvc.createResourceWithParams(this.transactionAttributeUrl, { id: transactionAttributeId });
            return deleteTranAttributePromise.delete().$promise;
        }
    }
    angular.module('settings.util')
        .service('transactionAttributeGatewaySvc', TransactionAttributeGatewayService);
}