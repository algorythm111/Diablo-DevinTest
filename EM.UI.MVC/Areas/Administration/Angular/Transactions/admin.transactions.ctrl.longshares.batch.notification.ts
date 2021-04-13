namespace admin.transactions {
    (() => {
        class LongsharesTransactionRsSaleBatchModalController implements ng.IController {

            public static readonly $inject = ['$uibModalInstance'];
            constructor(private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService) { }
            ok = () => {
                this.$uibModalInstance.close();
            }
        }
        angular.module("admin.transactions").controller("longsharesTransactionRsSaleBatchModalNotification", LongsharesTransactionRsSaleBatchModalController);
    })();
}
