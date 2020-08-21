(function () {

    'use strict';

    angular.module('settings.company.contacts').controller('settingsCompanyContactsValidationDeleteWarningCtrl', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance"];

    function ctrlFn($uibModalInstance) {

        var vm = this;

        vm.ok = function () {
            $uibModalInstance.dismiss();
        };

    }
})();