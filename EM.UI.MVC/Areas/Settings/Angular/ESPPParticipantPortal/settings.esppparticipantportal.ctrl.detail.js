(function () {
    angular.module("settings.esppparticipantportal").controller("settingsEsppParticipantPortalController", ctrlFn);
    ctrlFn.$inject = ["settingsEsppParticipantPortalService", "$confirm", "uiAlertsService", "$scope", "$q", "profileState", "validationService", "deleteService", "$localStorage", "$state", "uiGridConstants", "$sessionStorage"];

    function ctrlFn(settingsEsppParticipantPortalService, $confirm, uiAlertsService, $scope, $q, profileState, validationService, deleteService, $localStorage, $state, uiGridConstants, $sessionStorage) {
        var me = this;
        me.settingsEsppParticipantPortalService = settingsEsppParticipantPortalService;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        //setting timeout so this context gets set when on this page,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        setTimeout(function () { currentContext.set("SETTINGS.ESPPPARTICIPANTPORTAL") }, 10);
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.refreshAfterDelDirFn = null;
        me.isOnFocus = true;
        me.storage = $sessionStorage;
        me.settingsEsppParticipantPortalService.isInitialized.initialized = false;
        me.shouldExitAfterOperation = false;
        // name of the page to be passed into the list page directive
        me.pageName = "Participant Portal Configuration";
        me.participantportal = {};

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.persistParticipantPortal = function(shouldExit, event) {
            me.shouldExitAfterOperation = shouldExit;
            uiAlertsService.clearAlerts();
            me.settingsEsppParticipantPortalService.isInitialized.initialized = false;
            pp = me.participantportal;
            var promise = settingsEsppParticipantPortalService.updateEsppParticipantPortal(pp);
            promise.then(function result(resp) {
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);
                if (me.shouldExitAfterOperation) {
                    me.exit();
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
                me.settingsEsppParticipantPortalService.isInitialized.initialized = true;

            });
        };

        me.saveParticipantPortal = function () {
            me.persistParticipantPortal(false);
        }

        me.saveParticipantPortalAndExit = function () {
            me.persistParticipantPortal(true);
        }
        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'Save',
                action: me.saveParticipantPortal,
                safeForReadOnly: false
            }
        ];

        // Data load
        var dataPromise = me.settingsEsppParticipantPortalService.getEsppParticipantPortalDetail();
        dataPromise.then(function(result) {
            me.participantportal = result;
            me.spinnerStatus.active = false;
            me.settingsEsppParticipantPortalService.isInitialized.initialized = true;
        });


    }
})();