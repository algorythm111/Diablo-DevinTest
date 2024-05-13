class AdminTransactionsEditControlNumberModalController {
    public readonly editControlNumberForm: ng.IFormController;
    public isLoading = false;
    public errorMessage: string;

    static readonly $inject = [
        'template',
        '$uibModalInstance',
        '$timeout',
        'validationService',
        'taLetterService',
    ];

    constructor(
        public readonly template: TaLetterTemplate,
        private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        private readonly $timeout: ng.ITimeoutService,
        private readonly validationService: ValidationService,
        private readonly taLetterService: TaLetterService,
    ) {
    }

    get preview() {
        return this.template.controlNumber && this.editControlNumberForm.$valid
            ? (this.template.controlNumberPrefix || '') + this.template.controlNumber
            : '';
    }

    ok() {
        if (this.editControlNumberForm.$invalid) {
            this.validationService.setFormDirty(this.editControlNumberForm);
            return;
        }

        this.isLoading = true;
        this.errorMessage = null;
        this.taLetterService.updateControlNumber(this.template).then(x => {
            this.$uibModalInstance.close(this.template);
        }).catch((e: ng.IHttpResponse<ISaveResult>) => {
            this.isLoading = false;

            if (e.status == 400 && e.data?.errors?.length === 1) {
                const errmsg = e.data.errors[0];
                if (errmsg.startsWith('The Next Number entered has already been used')) {
                    this.errorMessage = errmsg;
                    const nextnumber = this.editControlNumberForm['nextnumber'] as ng.INgModelController;
                    nextnumber.$setValidity("required", false);
                }
            }

            // TODO show other errors?
        });
    }

    cancel() {
        this.$uibModalInstance.dismiss();
    }
}

angular.module('admin.transactions')
    .controller('adminTransactionsEditControlNumberController', AdminTransactionsEditControlNumberModalController);