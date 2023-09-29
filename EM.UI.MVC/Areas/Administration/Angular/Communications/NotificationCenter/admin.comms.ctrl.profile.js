"use strict";
(function () {
    'use strict';
    angular.module("admin.comms").controller("notificationProfileController", headerControlFunction);
    headerControlFunction.$inject = ["$scope", "notificationService", "commsMainSvc", "$uibModal", "$q", "$location", "profileState", "uiAlertsService"];
    function headerControlFunction($scope, notificationService, commsMainSvc, $uibModal, $q, $location, profileState, uiAlertsService) {
        var vm = this;
        vm.profileData = {};
        vm.initialized = false;
        currentContext.set("ADMINISTRATION_COMMUNICATION_NOTIFICATIONCENTER_PROFILE");
        // save the data
        vm.saveProfileData = function () {
            uiAlertsService.clearAlerts();
            var alert = { type: "danger", message: "There are missing or invalid fields required for save. See field(s) indicated below." };
            // validate before saving
            var activeForm = $scope.profileForm;
            if (activeForm.$invalid) {
                uiAlertsService.addNewAlert(alert);
                return;
            }
            vm.initialized = false;
            alert = { type: "info", message: "Updating Profile..." };
            uiAlertsService.addNewAlert(alert);
            // save
            var updateProfileDataPromise = notificationService.updatePreferences(vm.profileData);
            updateProfileDataPromise.then(function () {
                uiAlertsService.clearAlerts();
                alert = { type: "success", message: "Profile Updated Successfully" };
                vm.initialized = true;
                uiAlertsService.addNewAlert(alert);
            })
                .catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
                vm.initialized = true;
            });
            return;
        };
        vm.actionList = [{
                displayName: 'Save',
                action: vm.saveProfileData,
                safeForReadOnly: false
            }];
        // initial data load
        var getPreferencesDataPromise = notificationService.getPreferences();
        getPreferencesDataPromise.then(function (results) {
            console.info(results);
            vm.profileData = results;
            vm.initialized = true;
        });
    }
})();
//# sourceMappingURL=admin.comms.ctrl.profile.js.map