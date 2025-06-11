(function () {
    'use strict';
    angular.module("admin.status").controller("statusEnableDisableFileModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile", "transferTypeCode"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile, transferTypeCode) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.selectedFiles = true;
        me.selectedFileIds = [];
        me.connectorCompanyFiles = [];
        me.transferTypeCode = transferTypeCode ?? "ALL";
        me.includeConfigurablesOnly = false;
        me.esppFile = false;

        var companyFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, me.transferTypeCode, me.includeConfigurablesOnly, me.esppFile);
        companyFilesPromise.then(function (result) {
            result.data.forEach(function (item) {
                me.connectorCompanyFiles.push({
                    id: item.connectorCompanyFileId,
                    label: me.transferTypeCode === "P" ? item.name : item.fileName
                });
                if (item.included) {
                    me.selectedFileIds.push({ id: item.connectorCompanyFileId });
                }


            });

            me.initialized = true;
        });

        me.selectSize = function () {
            return me.connectorCompanyFiles.length <= 20 ? me.connectorCompanyFiles.length : 20;
        }

        me.ok = function () {
            var fileIds = [];
            me.selectedFileIds.forEach(function (item) {
                fileIds.push(item.id);
            });

            var returnObj = {
                connectorId: me.profile.connectorId,
                selectedFileIds: fileIds
            };
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();