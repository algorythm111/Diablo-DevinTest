"use strict";
(function () {
    'use strict';
    angular.module("admin.status").controller("editCommentController", headerControlFunction);
    headerControlFunction.$inject = ["$scope", "$uibModalInstance", "$q", "$window", "action", "selectedData", "modalAlertService"];
    function headerControlFunction($scope, $uibModalInstance, $q, $window, action, selectedData, modalAlertService) {
        var vm = this;
        vm.initialized = false;
        vm.preclearance = selectedData;
        vm.maxCommentLength = 300;
        vm.readonly = false;
        vm.initModal = function () {
            modalAlertService.clearAlerts();
            switch (action) {
                case "EDIT":
                    vm.modalPageName = "Edit Comment";
                    break;
                case "VIEW":
                    vm.modalPageName = "View Comment";
                    vm.readonly = true;
                    break;
                case "ADD":
                default:
                    vm.modalPageName = "Add Comment";
            }
            ;
            vm.initialized = true;
        };
        // initialize the modal
        vm.initModal();
        vm.save = function () {
            modalAlertService.clearAlerts();
            var comment = vm.preclearance.approverComments;
            if (comment && comment.length > vm.maxCommentLength) {
                var alert = { type: 'danger', message: 'Invalid "Approver Comment"' };
                modalAlertService.addNewAlert(alert);
            }
            else {
                $uibModalInstance.close(vm.preclearance);
            }
        };
        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        };
    }
})();
//# sourceMappingURL=admin.status.modal.editComment.js.map