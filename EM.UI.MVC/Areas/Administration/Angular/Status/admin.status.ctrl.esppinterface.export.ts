(function () {
    'use strict';
    angular.module("admin.status").controller("statusEsppExportModalController", modalCtrl);

    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.asOfDate = new Date(profile.exportNextAsOfDate);
        me.enableLookahead = profile.enableRsReleaseLookbackAheadExport;
        me.hideIncludePreviouslySentRecords = (profile.connectorCompanyName.substr(0, 4) === "BAML") || profile.hideIncludePreviouslySentRecords;
        me.exportType = "K";
        me.deliverTo = "K";
        me.useDates = "defaultDates";
        me.includePrevious = false;
        me.esppOptions = {};
        me.loadcomplete = !me.hideIncludePreviouslySentRecords;

        me.esppExportFileActiveCount = 0;
        me.exportAllFiles = true;
        me.selectedExportFileIds = [];
        me.esppExportFiles = profile.esppCompanyFileFilters
            ? profile.esppCompanyFileFilters.map(function(x) {
                return {
                    id: x.connectorCompanyFileId,
                    name: x.fileID ? x.fileID : x.fileTypeName
                };})
            : [];


        if (!me.profile.releaseLookbackDays) {
            me.profile.releaseLookbackDays = 0;
        }
        if (!me.profile.releaseLookForwardDays) {
            me.profile.releaseLookForwardDays = 0;
        }

        me.defaultStart = addDays(me.asOfDate, (0 - me.profile.releaseLookbackDays));
        me.defaultEnd = addDays(me.asOfDate, (0 - me.profile.releaseLookForwardDays));
        me.specificStart = me.defaultStart;
        me.specificEnd = me.defaultEnd;

        me.loadFilterData = function () {
            const includeConfigurablesOnly = false;
            const esppFile = false;
            var getConnectorFilesPromise = me.statusGateway.getConnectorFiles(me.profile.connectorId, "P", includeConfigurablesOnly, esppFile);
            var getEsppPlansPromise = me.statusGateway.getEsppPlans();
            var getOfferingPeriodsPromise = me.statusGateway.getEsppOfferingPeriods();
            var getPurchasePeriodsPromise = me.statusGateway.getEsppPurchasePeriods();
            var getMasterPurchasesPromise = me.statusGateway.getEsppMasterPurchases();
            var getEsppExportFileActiveCountPromise = me.statusGateway.getEsppExportFileActiveCount(me.profile.connectorId);

            $q.all([getConnectorFilesPromise, getEsppPlansPromise, getOfferingPeriodsPromise, getPurchasePeriodsPromise, getMasterPurchasesPromise, getEsppExportFileActiveCountPromise]).then(function (results) {

                var filteredResults = [];
                results[0].data.forEach(function (item) {
                    if (item.name === "BAML ESPP Allocation") {
                        filteredResults.push(item);
                    }
                });
                results[0].data = filteredResults;

                me.esppOptions.connectorFiles = results[0].data;
                me.esppOptions.fileType = results[0].data[0].connectorFileId;
                me.esppOptions.fileType = results[0].data[0].connectorFileId;
                me.esppOptions.deliverTo = results[0].data[0].exportType;

                me.esppOptions.esppPlans = _.sortBy(results[1].data, 'planName');
                me.esppOptions.esppPlanId = results[1].data[0].planId;

                me.esppOptions.offeringPeriodsMaster = results[2].data;
                me.esppOptions.offeringPeriods = [];

                me.esppOptions.purchasePeriodsMaster = results[3].data;
                me.esppOptions.purchasePeriods = [];

                me.esppOptions.masterPurchasesMaster = results[4].data;
                me.esppOptions.masterPurchases = [];

                me.esppExportFileActiveCount = results[5].value;

                me.updateOfferingPeriods();

                me.loadcomplete = true;
            });
        }

        me.selectSize = function() {
            return me.esppExportFiles.length <= 20 ? me.esppExportFiles.length : 20;
        }

        me.fileSelected = function () {
            me.exportAllFiles = false;
        }

        me.allFilesChecked = function () {
            if (me.exportAllFiles) {
                me.selectedExportFileIds.length = 0;
            }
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
                me.esppOptions.masterPurchaseId = null;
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
                me.esppOptions.masterPurchaseId = null;
            }
        }

        me.updateMasterPurchases = function () {
            var currentPurchasePeriodId = parseInt(me.esppOptions.purchasePeriodId);
            var possibleMasterPurchases = [];

            if (currentPurchasePeriodId) {
                me.esppOptions.masterPurchasesMaster.forEach(function (mp) {
                    if (mp.purchasePeriodId === currentPurchasePeriodId) {
                        possibleMasterPurchases.push(mp);
                    }
                });
                me.esppOptions.masterPurchases = _.sortBy(possibleMasterPurchases, 'masterPurchaseId');
            }
        }

        if (me.hideIncludePreviouslySentRecords) {
            me.loadFilterData();
        }

        me.ok = function () {
            var returnObj = {
                connectorId: me.profile.connectorId,
                exportType: me.exportType,
                asOfDate: me.asOfDate,
                exportStart: me.defaultStart,
                exportEnd: me.defaultEnd,
                includePrevious: me.includePrevious,
                exportAllFiles: me.exportAllFiles,
                selectedExportFileIds: me.selectedExportFileIds,
                destinationCode: me.deliverTo,
            };

            if (me.hideIncludePreviouslySentRecords) {
                const tempObj = {
                    ConnectorFileId: me.esppOptions.fileType,
                    EsppPlanId: me.esppOptions.esppPlanId,
                    OfferingPeriodId: me.esppOptions.offeringPeriodId,
                    PurchasePeriodId: me.esppOptions.purchasePeriodId,
                    MasterPurchaseId: me.esppOptions.masterPurchaseId
                };
                returnObj = Object.assign(returnObj, tempObj)
            }

            if (me.useDates !== 'defaultDates') {
                returnObj.exportStart = me.specificStart;
                returnObj.exportEnd = me.specificEnd;
            }

            $uibModalInstance.close(returnObj);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function addDays(date, days) {
            var result = new Date(date);
            result.setDate(result.getDate() + days);
            return result;
        }

    }

})();