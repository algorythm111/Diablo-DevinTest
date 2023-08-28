(function () {

    'use strict';

    angular.module("settings.util").controller("settingsUserAccountSendNotificationController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["userAccountSvc", "$uibModalInstance", "$scope", "validationService"];
    function ctrlFn(userAccountSvc, $uibModalInstance, $scope, validationService) {

        var vm = this;
        //initialize user account service
        vm.userAccountService = userAccountSvc;

        //initizlize validation service
        vm.valSvc = validationService;

        //result model
        vm.results = {
            fromEmailAddress: '',
            subject: 'Certent loginID/password change',
            body: 'Dear [[firstname]],<br><br>You can update your Certent Equity Management login password by following this link: [resetPasswordLink]].<br><br>Thank you,<br><br>Certent Support',
            targetGroup: '',
            alerts: []
        };


        //send notification
        vm.send = function () {

            //get is valid flag to check validation
            var isValid = vm.userAccountService.validationContext.isValid();
            //variable to store alerts
            if (isValid) {
                alert.type = "info";
                alert.message = "Sending notification ...";
                vm.results.alerts.push(alert);
                $uibModalInstance.close(vm.results);
            } else {
                alert.type = "danger";
                alert.message = "There are a missing fields or fields that should be entered in a correct format before sending a notification.";
                vm.results.alerts.push(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        //exit notificaion ui
        vm.exit = function() {
            $uibModalInstance.dismiss();
        };

        //add watch for validation
        $scope.$watch('userSendNotificationForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.userAccountService.validationContext.userSendNotificationForm = value;
            }
        });

        ////broadcast
        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.userSendNotificationForm);
        });

    };
})();