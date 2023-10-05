(function () {
    'use strict';

    angular.module('settings.dashboardEditor').controller('messageNewController', dirFn);

    dirFn.$inject = ["dashboardEditorSvc", "$uibModalInstance", "action", "detail", "$scope", "validationService"];

    function dirFn(dashboardEditorSvc,  $uibModalInstance, action, detail, $scope, validationService) {
        var vm = this;
        vm.action = action;
        vm.messageDTO = {};
        vm.widgetList = [{ id: "Welcome", value: "Welcome" },
            { id: "Announcement", value: "Announcement" },
            { id: "News", value: "News" },
            { id: "Alert", value: "Alert" },
            { id: "Milestones", value: "Milestones" }];
        vm.roleList = [];
        vm.isLoading = false;

        vm.initializeRoles = function () {
            vm.isLoading = true;
            var promise = dashboardEditorSvc.getRoleList();
            promise.then(function (result) {
                result.data.forEach(function (role) {
                    vm.roleList.push(role);
                    if (vm.action === 'update' && detail.roleId === role.id) {
                        vm.messageDTO.selectedRole = role;
                    }
                });
                vm.isLoading = false;
            });
            promise.catch(function (err) {
                console.log(err);
            });
            return promise;
        }

        vm.saveOrUpdate = function () {

            vm.alerts = [];

            //validation work
            var activeForm = $scope.messageDetailForm;
            const alert = {} as IAlert;
            if (activeForm.$invalid) {
                alert.type = "danger";
                alert.message = " There are missing fields required for save.";
                vm.alerts.push(alert);
                validationService.setFormDirty($scope.messageDetailForm);
            }
            else if (vm.messageDTO.message && vm.messageDTO.message.length > 3000) {
                alert.type = "danger";
                alert.message = "Message cannot exceed 3000 characters.";
                vm.alerts.push(alert);
            }
            else {
                alert.type = "info";
                alert.message = "Saving...";
                vm.alerts.push(alert);
                //save or update
                var promise = null;
                vm.isLoading = true;
                if (vm.messageDTO.selectedRole) {
                    vm.messageDTO.roleId = vm.messageDTO.selectedRole.id;
                }
                if (vm.action === 'new') {
                    vm.messageDTO.id = 0;
                    promise = dashboardEditorSvc.saveMessage(vm.messageDTO);
                }
                else { //update
                    promise = dashboardEditorSvc.saveMessage(vm.messageDTO);
                }
                promise.then(function (result) {
                    alert.type = 'success';
                    alert.message = 'The dashboard message has been saved successfully.';
                    $uibModalInstance.close(alert);
                });
                promise.catch(function (err) {
                    vm.alerts = [];
                    alert.type = "danger";
                    var errors = err.data.errors;
                    errors.forEach(function (err) {
                        alert.message = err;
                        vm.alerts.push(alert);
                    });
                });
                promise.finally(function () {
                    vm.isLoading = false;
                });
            }
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function init() {
            vm.initializeRoles();

            vm.modalHeader = "New Message";
            if (vm.action === 'update') {
                vm.modalHeader = "View/Update Message";
                vm.messageDTO = detail;
                if (detail.firstDisplayDate) {
                    vm.messageDTO.firstDisplayDate = new Date(detail.firstDisplayDate);
                }
                if (detail.lastDisplayDate) {
                    vm.messageDTO.lastDisplayDate = new Date(detail.lastDisplayDate);
                }
            }
        }

        init();
    }
})();