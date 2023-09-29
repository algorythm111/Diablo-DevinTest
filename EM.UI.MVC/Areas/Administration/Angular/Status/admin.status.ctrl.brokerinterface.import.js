"use strict";
(function () {
    'use strict';
    angular.module("admin.status").controller("statusBrokerImportModalController", modalCtrl);
    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "userProfile", "brokerProfile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, userProfile, brokerProfile) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.userProfile = userProfile;
        me.brokerProfile = brokerProfile;
        me.fileTypes = [];
        me.selectedFileType = {};
        me.loadedFile = {};
        var fileTypesPromise = me.statusGateway.getImportFileTypes(me.brokerProfile.connectorId);
        fileTypesPromise.then(function (result) {
            me.fileTypes = me.gateway.propToArray(result.data);
            me.selectedFileType = me.fileTypes[0];
            me.initialized = true;
        });
        me.ok = function () {
            var returnObj = {
                connectorId: me.brokerProfile.connectorId,
                brokerId: me.userProfile.brokerId,
                fileType: me.selectedFileType,
                file: me.loadedFile
            };
            $uibModalInstance.close(returnObj);
        };
        me.cancel = function () {
            $uibModalInstance.dismiss();
        };
    }
})();
//# sourceMappingURL=admin.status.ctrl.brokerinterface.import.js.map