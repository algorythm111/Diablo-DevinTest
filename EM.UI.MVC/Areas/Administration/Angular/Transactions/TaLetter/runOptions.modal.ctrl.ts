class AdminTransactionsRunOptionsModalController {
    public readonly runForm: ng.IFormController;

    public asOfDate: Date;

    static readonly $inject = [
        'template',
        '$uibModalInstance',
        'validationService',
    ];

    constructor(
        public readonly template: TaLetterTemplate,
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        private readonly validationService: ValidationService,
    ) {
        this.asOfDate = new Date();
    }

    ok() {
        const date = new Date(this.asOfDate.toDateString());
        this.$uibModalInstance.close(date);
    }

    cancel() {
        this.$uibModalInstance.dismiss();
    }
}

angular.module('admin.transactions')
    .controller('adminTransactionsRunOptionsModalController', AdminTransactionsRunOptionsModalController);