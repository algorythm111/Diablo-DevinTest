(function () {
    'use strict';
    angular.module("admin.status").controller("statusEnableDisableFileModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.initialized = false;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.selectedFiles = true;
        me.selectedFileIds = [];
        me.connectorCompanyFiles = [];

        var companyFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, "ALL");
        companyFilesPromise.then(function (result) {            
            result.data.forEach(function (item) {
                me.connectorCompanyFiles.push({
                    id: item.connectorCompanyFileId,
                    label: item.fileName
                });
                if (item.included === "Y") {
                    me.selectedFileIds.push({ id: item.connectorCompanyFileId });
                }


            });

            me.initialized = true;
        });

        me.selectSize = function () {
            return me.connectorCompanyFiles.length <= 20 ? me.connectorCompanyFiles.length : 20;
        }

        me.ok = function () {
            var returnObj = {};
            var fileIds = [];
            me.selectedFileIds.forEach(function (item) {
                fileIds.push(item.id);
            });
            returnObj.connectorId = me.profile.connectorId;
            returnObj.selectedFileIds = fileIds;
            $uibModalInstance.close(returnObj);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();