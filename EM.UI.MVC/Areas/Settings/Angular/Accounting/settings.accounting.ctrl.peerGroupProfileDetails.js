(function () {
    "use strict";

    angular.module("settings.accounting").controller("settingsAccountingPeerGroupProfileDetailsController", ctrlFn);

    ctrlFn.$inject = ["peerGroupProfile", "validationService", "$uibModalInstance", "modalAlertService", "$scope"];

    function ctrlFn(peerGroupProfile, validationService, $uibModalInstance, modalAlertService, $scope) {
        var vm = this;
        vm.pgp = peerGroupProfile;
        vm.valSvc = validationService;
        vm.alerts = [];

        vm.validationContext = {
            updatePeerGroupProfileForm: true
        };

        vm.saveAndClose = function () {
            var isValid = vm.validationContext.updatePeerGroupProfileForm;
            if (isValid) {
                $uibModalInstance.close(vm.pgp);
            } else {
                modalAlertService.clearAlerts();
                var alert = {
                    type: 'danger',
                    message: 'Please fix all the issues before updating Peer Group Profile.'
                };
                modalAlertService.addNewAlert(alert);
                $scope.$broadcast("updatePeerGroupProfileFormValidation", true);
            }
        };

        vm.cancel = function () {
            modalAlertService.clearAlerts();
            $uibModalInstance.dismiss('cancel');
        };

        // validation
        $scope.$watch('updatePeerGroupProfileForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.updatePeerGroupProfileForm = value;
            }
        });

        $scope.$on("updatePeerGroupProfileFormValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.updatePeerGroupProfileForm);
        });
    }
})();