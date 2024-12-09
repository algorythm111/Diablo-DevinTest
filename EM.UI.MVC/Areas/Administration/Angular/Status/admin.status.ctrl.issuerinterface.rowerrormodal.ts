(function () {
    'use strict';
    angular.module("admin.status").controller("statusIssuerRowErrModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "issuerlog","$log"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, issuerlog,$log) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.initialized = false;
        me.transferId = issuerlog.id;
        me.connectorFileId = issuerlog.connectorFileId;
        me.data = [];
        me.columns = [];

        var dataPromise = statusGateway.getIssuerTransferErrorRows(me.transferId);
        dataPromise.then(function (result) {
            $log.log(result);
            me.columns = result.data.columns;
            me.data = result.data.rows;
            me.initialized = true;
            $log.log(me.columns);
            $log.log(me.data);
        });

        me.ok = function () {
            $uibModalInstance.close(null);
        }
    }

})();