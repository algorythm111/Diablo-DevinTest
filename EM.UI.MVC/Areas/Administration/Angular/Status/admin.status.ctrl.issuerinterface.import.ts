(function () {
    'use strict';
    angular.module("admin.status").controller("statusIssuerImportModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "userProfile", "issuerProfile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, userProfile, issuerProfile) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.userProfile = userProfile;
        me.issuerProfile = issuerProfile;
        me.fileTypes = [];
        me.selectedFileType = {};
        me.loadedFile = {};
        me.acceptedFileTypes = ['xls', 'xlsx', 'csv', 'psv', 'txt'];
        var fileTypesPromise = me.statusGateway.getIssuerImportFileTypes(me.issuerProfile.connectorId);
        fileTypesPromise.then(function (result) {
            me.fileTypes = me.gateway.propToArray(result.data);
            me.selectedFileType = me.fileTypes[0];
            me.initialized = true;
        });

        me.ok = function () {
            var returnObj = {
                connectorId: me.issuerProfile.connectorId,
                fileType: me.selectedFileType,
                file: me.loadedFile
            };
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function() {
            $uibModalInstance.dismiss();
        }

    }

})();