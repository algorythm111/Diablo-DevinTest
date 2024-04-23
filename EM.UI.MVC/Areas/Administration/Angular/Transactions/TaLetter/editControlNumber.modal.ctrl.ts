class AdminTransactionsEditControlNumberModalController {
    public readonly editControlNumberForm: ng.IFormController;
    public isLoading = false;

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
        this.taLetterService.updateControlNumber(this.template).then(x => {
            this.$uibModalInstance.close(this.template);
        }).catch((e: ng.IHttpResponse<ISaveResult>) => {
            this.isLoading = false;

            if (e.status == 400 && e.data?.errors?.length === 1) {
                const errmsg = e.data.errors[0];
                if (errmsg.startsWith('This Control Number is already in use.')) {
                    const na = errmsg.match(/\d/g).join('');
                    if (na) {
                        const nextnumber = this.editControlNumberForm['nextnumber'] as ng.INgModelController;
                        nextnumber.$setViewValue(na);
                        nextnumber.$render();
                        nextnumber.$setValidity("required", false);
                        this.$timeout(() => nextnumber.$setValidity("required", true), 1000);
                    }
                }
            }
        });
    }

    cancel() {
        this.$uibModalInstance.dismiss();
    }
}

angular.module('admin.transactions')
    .controller('adminTransactionsEditControlNumberController', AdminTransactionsEditControlNumberModalController);