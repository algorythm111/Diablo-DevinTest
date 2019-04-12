(function () {
    angular.module('nav').controller('netsuiteController', ctrlFn);
    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {
        var me = this;
        me.netsuiteCaseId = "";

        me.ok = function () {
            $uibModalInstance.close(me.netsuiteCaseId);
        }
    }
})();