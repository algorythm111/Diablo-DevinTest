(function () {
    angular.module("settings.esppparticipantportal").controller("settingsEsppParticipantPortalController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppParticipantPortalService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "validationService", "deleteService", "$localStorage", "$state", "uiGridConstants", "$sessionStorage", "isReadOnly"];

    function ctrlFn(settingsEsppParticipantPortalService, $confirm, uiAlertsService, $scope, $q, profileState, validationService, deleteService, $localStorage, $state, uiGridConstants, $sessionStorage, isReadOnly) {
        var vm = this;
        vm.settingsEsppParticipantPortalService = settingsEsppParticipantPortalService;
        vm.safeForReadOnly = (!isReadOnly.readOnlyRole && !isReadOnly.readOnlyMenuForRole);
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPPARTICIPANTPORTAL") }, 10);
        vm.showErrorMsg = false;
        vm.spinnerStatus = { active: true };
        vm.refreshAfterDelDirFn = null;
        vm.isOnFocus = true;
        vm.storage = $sessionStorage;
        vm.settingsEsppParticipantPortalService.isInitialized.initialized = false;
        vm.shouldExitAfterOperation = false;
        // name of the page to be passed into the list page directive
        vm.pageName = "Participant Portal Configuration";
        vm.participantportal = {};

        vm.setRefreshAfterDelFn = function (directiveFn) {
            vm.refreshAfterDelDirFn = directiveFn;
        };

        vm.persistParticipantPortal = function(shouldExit, event) {
            vm.shouldExitAfterOperation = shouldExit;
            uiAlertsService.clearAlerts();
            vm.settingsEsppParticipantPortalService.isInitialized.initialized = false;
            pp = vm.participantportal;
            var promise = settingsEsppParticipantPortalService.updateEsppParticipantPortal(pp);
            promise.then(function result(resp) {
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);
                if (vm.shouldExitAfterOperation) {
                    vm.exit();
                }
            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                vm.settingsEsppParticipantPortalService.isInitialized.initialized = true;

            });
        };

        vm.saveParticipantPortal = function () {
            vm.persistParticipantPortal(false);
        }

        vm.saveParticipantPortalAndExit = function () {
            vm.persistParticipantPortal(true);
        }
        // action list to be passed into the list page directive
        vm.actionList = [
            {
                displayName: 'Save',
                action: vm.saveParticipantPortal,
                safeForReadOnly: false
            }
        ];

        // Data load
        var dataPromise = vm.settingsEsppParticipantPortalService.getEsppParticipantPortalDetail();
        dataPromise.then(function(result) {
            vm.participantportal = result;
            vm.spinnerStatus.active = false;
            vm.settingsEsppParticipantPortalService.isInitialized.initialized = true;
        });


    }
})();