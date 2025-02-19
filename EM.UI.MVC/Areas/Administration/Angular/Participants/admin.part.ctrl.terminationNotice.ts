(() => {
    class TerminationNoticeController {

        public termOverride: boolean = false;

        static readonly $inject = ["$uibModalInstance", "showTermOverrideCheckbox"];
        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            public readonly showTermOverrideCheckbox: boolean,
        ) {
        }

        continue = () => {
            this.$uibModalInstance.close(this.showTermOverrideCheckbox && this.termOverride);
        };

        cancel = () => {
            this.$uibModalInstance.dismiss();
        };
    };

    angular.module('admin.participants').controller('terminationNoticeController', TerminationNoticeController);
})();