(() => {
    class AdminISOProcessAdjustmentController implements ng.IController {
        constructor(private $uibModalInstance) {}

        processAdjustment() {
            this.$uibModalInstance.close(true);
        }

        cancel() {
            this.$uibModalInstance.dismiss();
        }
    }
    angular.module('admin.grants').controller('adminISOProcessAdjustmentController', AdminISOProcessAdjustmentController);
})();