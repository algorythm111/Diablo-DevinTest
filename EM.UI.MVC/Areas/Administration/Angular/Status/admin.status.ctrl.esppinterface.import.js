(function () {
    'use strict';
    angular.module("admin.status").controller("statusEsppImportModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "userProfile", "esppProfile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, userProfile, esppProfile) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.userProfile = userProfile;
        me.esppProfile = esppProfile;
        me.fileTypes = [];
        me.selectedFileType = {};
        me.loadedFile = {};

        var fileTypesPromise = me.statusGateway.getEsppIntegrationImportFileTypes(me.esppProfile.connectorId);
        fileTypesPromise.then(function (result) {
            me.fileTypes = me.gateway.propToArray(result.data);
            me.selectedFileType = me.fileTypes[0];
            me.initialized = true;
        });

        me.ok = function () {
            var returnObj = {};
            returnObj.connectorId = me.esppProfile.connectorId;
            returnObj.brokerId = me.userProfile.brokerId;
            returnObj.fileType = me.selectedFileType;
            returnObj.file = me.loadedFile;
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }

    }

})();