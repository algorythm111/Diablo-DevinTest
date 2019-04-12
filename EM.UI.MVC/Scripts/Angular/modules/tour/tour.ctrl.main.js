(function() {
    'use strict';
    angular.module('tour').controller('tourController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];
    function ctrlFn($uibModalInstance) {
        var me = this;

        me.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        me.submit = function () {
            $uibModalInstance.dismiss('cancel');
        }

    }

})();