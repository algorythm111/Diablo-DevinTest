(function () {
    'use strict';
    angular.module("admin.status").controller("statusIssuerRowErrModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "issuerlog", "$confirm"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, issuerlog,$confirm) {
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
            me.isVerifiedOrSubmitted=result.isVerifiedOrSubmitted;
            me.columns = result.data.columns;
            me.data = result.data.rows;
            me.initialized = true;
        });

        me.close = function () {
            $confirm({ text: 'Unsubmitted or unverified changes will be discarded.', title:'Warning' },
                { size: 'sm' }, { })
                .then(function () {
                    $uibModalInstance.close(null);
                }, function () {
                    return;
                });
            
        }
    }

})();