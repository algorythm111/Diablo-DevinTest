"use strict";
(function () {
    'use strict';
    angular.module('admin.comms').controller('ogcSendNotificationController', dirFn);
    dirFn.$inject = ["$uibModalInstance"];
    function dirFn($uibModalInstance) {
        var vm = this;
        vm.ogcNotification = {
            fromEmailAddress: "",
            subject: "",
            emailBody: ""
        };
        vm.cancel = function () {
            $uibModalInstance.dismiss();
        };
        vm.sendEmail = function () {
            $uibModalInstance.close(vm.ogcNotification);
        };
    }
})();
//# sourceMappingURL=admin.comms.ctrl.ogcSendNotification.js.map