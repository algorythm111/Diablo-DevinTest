namespace settings.utilities {
    export class TransactionAttributeService {
        public static readonly $inject = [
            "transactionAttributeGatewaySvc"
        ];
        constructor(private transactionAttributeGatewaySvc: TransactionAttributeGatewayService) {
        }

        public getTransactionAttributes() {
            return this.transactionAttributeGatewaySvc.getTransactionAttributes();
        }

        public updateTransactionAttributeOrder(transactionAttributesReorderList: ITransactionAttributeUpdateDisplayOrder[]): IPromise<ISaveResult> {
            return this.transactionAttributeGatewaySvc.updateTransactionAttributeOrder(transactionAttributesReorderList);
        }

        public createTransactionAttribute(transactionAttribute) {
            return this.transactionAttributeGatewaySvc.createTransactionAttribute(transactionAttribute);
        }

        public getTransactionAttributeById(transactionAttributeId) {
            return this.transactionAttributeGatewaySvc.getTransactionAttributeById(transactionAttributeId);
        }

        public isAttributeUsedInLogi(attributeName) {
            return this.transactionAttributeGatewaySvc.isAttributeUsedInLogi(attributeName);
        }
    }

    angular.module('settings.util').service('transactionAttributeSvc', TransactionAttributeService);
}