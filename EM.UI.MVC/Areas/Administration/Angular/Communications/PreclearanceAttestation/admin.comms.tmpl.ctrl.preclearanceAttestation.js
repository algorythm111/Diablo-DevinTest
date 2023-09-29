"use strict";
(function () {
    "use strict";
    angular.module("admin.comms").controller("PreclearanceAttestationCtrl", controllerFn);
    controllerFn.$inject = ["preclearanceAttestationGatewaySvc", "commsMainSvc", "preclearanceAttestationSvc", "$scope", "$state", "uiAlertsService", "$uibModal"];
    function controllerFn(preclearanceAttestationGatewaySvc, commsMainSvc, preclearanceAttestationSvc, $scope, $state, uiAlertsService, $uibModal) {
        var me = this;
        uiAlertsService.clearAlerts();
        me.commsMainSvc = commsMainSvc;
        me.gateway = preclearanceAttestationGatewaySvc;
        me.preclearanceAttestationSvc = preclearanceAttestationSvc;
        me.commsMainSvc.isInitialized.initialized = false;
        me.selectedAttestationDocumentid = null;
        me.preclearanceAttestationModel = {};
        me.pageName = "Preclearance Attestation";
        me.preclearanceAttestionFileSection = { open: true };
        me.preclearanceAttestionMessageSection = { open: true };
        var documentdataPromise = me.preclearanceAttestationSvc.getDocList();
        me.documentdataPromise = documentdataPromise;
        me.documentdataPromise.then(function (response) {
            me.commsMainSvc.isInitialized.initialized = true;
        });
        var messagedataPromise = me.preclearanceAttestationSvc.getAttestationMessage();
        me.messagedataPromise = messagedataPromise;
        me.messagedataPromise.then(function (response) {
            me.commsMainSvc.isInitialized.isInitialized = true;
        });
        me.save = function () {
            var alert;
            me.preclearanceAttestationModel.message = preclearanceAttestationSvc.attestationMessage;
            me.preclearanceAttestationModel.documentid = preclearanceAttestationSvc.selectedDocumentId;
            alert.type = "info";
            alert.message = "Saving...";
            uiAlertsService.addNewAlert(alert);
            uiAlertsService.clearAlerts();
            var postPromise = me.gateway.saveAttesationInfo(me.preclearanceAttestationModel);
            postPromise.then(function (result) {
                if (result.errors.length > 0) {
                    alert.type = 'danger';
                    alert.message = result.errors[0];
                }
                else {
                    alert.type = 'success';
                    alert.message = 'Attestation Information has been saved successfully.';
                }
                uiAlertsService.addNewAlert(alert);
            });
        };
        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.preclearanceAttestionFileSection.open = me.preclearanceAttestionMessageSection.open = false;
                me.toggleAllText = "Expand All";
            }
            else {
                me.preclearanceAttestionFileSection.open = me.preclearanceAttestionMessageSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        };
        me.onSelecteddocumentChanged = function (documentid) {
            console.log("document changed");
            //me.preclearanceAttestationSvc.selectedDocumentId = documentid;
        };
        me.actionList = [
            {
                displayName: 'Save',
                action: me.save,
                safeForReadOnly: false
            }
        ];
    }
})();
//# sourceMappingURL=admin.comms.tmpl.ctrl.preclearanceAttestation.js.map