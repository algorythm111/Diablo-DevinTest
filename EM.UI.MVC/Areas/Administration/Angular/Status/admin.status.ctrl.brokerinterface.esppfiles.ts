(function () {
    'use strict';
    angular.module("admin.status").controller("statusBrokerEsppFilesModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.esppOptions = {};
        me.exportItem = {};
        me.enableDeltaExport = profile.enableDeltaExport;
        me.isDelta = 'false';
        me.deliverTo = "K";
        me.includePrevious = false;
        me.loadcomplete = false;
        me.includeConfigurablesOnly = false;
        me.esppFile = false;
        me.loadData = function () {
            var getConnectorFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, "X", me.includeConfigurablesOnly, me.esppFile);
            var getEsppPlansPromise = me.statusGateway.getEsppPlans();
            var getOfferingPeriodsPromise = me.statusGateway.getEsppOfferingPeriods();
            var getPurchasePeriodsPromise = me.statusGateway.getEsppPurchasePeriods();

            $q.all([getConnectorFilesPromise, getEsppPlansPromise, getOfferingPeriodsPromise, getPurchasePeriodsPromise]).then(function (results) {
                me.esppOptions.connectorFiles = results[0].data;
                me.esppOptions.fileType = results[0].data[0].connectorFileId;

                me.esppOptions.esppPlans =  _.sortBy(results[1].data, 'planName');
                me.esppOptions.esppPlanId = results[1].data[0].planId;

                me.esppOptions.offeringPeriodsMaster = results[2].data;
                me.esppOptions.offeringPeriods = [];

                me.esppOptions.purchasePeriodsMaster = results[3].data;
                me.esppOptions.purchasePeriods = [];

                me.esppOptions.masterPurchaseId = 0;

                me.updateOfferingPeriods();
                me.loadcomplete = true;
            });
        }

        me.updateOfferingPeriods = function () {
            var currentPlanId = parseInt(me.esppOptions.esppPlanId);
            var possibleOfferingPeriods = [];
            var possiblePurchasePeriods = [];

            if (currentPlanId) {
                me.esppOptions.offeringPeriodsMaster.forEach(function (op) {
                    if (op.plan.id === currentPlanId) {
                        op.sortDate = Date.parse(op.beginDate);
                        op.offeringPeriodId = op.id;
                        possibleOfferingPeriods.push(op);
                    }
                });

                me.esppOptions.offeringPeriods = _.sortBy(possibleOfferingPeriods, 'sortDate');
                me.esppOptions.purchasePeriods = possiblePurchasePeriods;
                me.esppOptions.purchasePeriodId = null;
            }
        }

        me.updatePurchasePeriods = function () {
            var currentOfferingPeriodId = parseInt(me.esppOptions.offeringPeriodId);
            var possiblePurchasePeriods = [];

            if (currentOfferingPeriodId) {
                me.esppOptions.purchasePeriodsMaster.forEach(function (pp) {
                    if (pp.offeringPeriodId === currentOfferingPeriodId) {
                        pp.sortDate = Date.parse(pp.beginDate);
                        possiblePurchasePeriods.push(pp);
                    }
                });
                me.esppOptions.purchasePeriods = _.sortBy(possiblePurchasePeriods, 'sortDate');
                me.esppOptions.purchasePeriodId = null;
            }
        }

        me.loadData();

        me.ok = function () {
            me.exportItem.ConnectorId = me.profile.connectorId;
            me.exportItem.ConnectorFileId = me.esppOptions.fileType;
            me.exportItem.EsppPlanId = me.esppOptions.esppPlanId;
            me.exportItem.OfferingPeriodId = me.esppOptions.offeringPeriodId;
            me.exportItem.PurchasePeriodId = me.esppOptions.purchasePeriodId;
            me.exportItem.MasterPurchaseId = 0;
            me.exportItem.DestinationCode = me.deliverTo;
            me.exportItem.ExportSentItems = me.includePrevious;
            me.exportItem.IsDelta = me.isDelta;
            $uibModalInstance.close(me.exportItem);
        }

        me.cancel = function() {
            $uibModalInstance.dismiss();
        }
    }

})();