(() => {
    class AdminISOProcessAdjustmentController implements ng.IController {
        static readonly $inject = ["$uibModalInstance"];

        constructor(private readonly $uibModalInstance) {}

        processAdjustment() {
            this.$uibModalInstance.close(true);
        }

        cancel() {
            this.$uibModalInstance.dismiss();
        }
    }
    angular.module('admin.grants').controller('adminISOProcessAdjustmentController', AdminISOProcessAdjustmentController);
})();