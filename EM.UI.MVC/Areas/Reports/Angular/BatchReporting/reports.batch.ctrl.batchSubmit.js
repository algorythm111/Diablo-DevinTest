(function () {
    angular.module('reports.batch').controller('batchSubmitCtrl', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "batchReportSvc", "$q", "$scope", "uiAlertsService", "selectedBatch"];

    function ctrlFn($uibModalInstance, batchReportSvc, $q, $scope, uiAlertsService, selectedBatch) {
        var me = this;
        me.batchReportSvc = batchReportSvc;
        me.uiAlertsService = uiAlertsService;
        me.options = {
            fiscalPeriods: [],
            dateRanges: []
        };
        var optionsPromise = me.batchReportSvc.loadSubmitOptions(selectedBatch.id);
        optionsPromise.then(function (response) {
            me.options = response.data;
        });

        me.submitInfo = {
            destinationFolder: selectedBatch.destinationFolder,
            batchReportId: selectedBatch.id,
            reportDateSelection : 'Fiscal Period',
            reportDates: [],
            dateRangeSelected: '',
            fiscalPeriod: '',
            notifyOnCompletion: false,
            emailForNotification: '',
        };

        me.submit = function () {
            me.uiAlertsService.clearAlerts();
            var alert = {
                type: "info",
                message: "Submitting batch report..."
            }
            me.uiAlertsService.addNewAlert(alert);

            var promise = me.batchReportSvc.submitBatch(me.submitInfo);
            promise.then(function (response) {
                me.uiAlertsService.clearAlerts();
                if(response.successful)
                {
                    alert = {
                        type: "success",
                        message: "Batch submitted successfully..."
                    }
                    me.uiAlertsService.addNewAlert(alert);
                    me.close();
                }
                else {
                    _.each(response.errors, function (error) {
                        console.log(" ", error);
                    });
                    alert = {
                        type: "danger",
                        message: "Error submitting batch..."
                    }
                    me.uiAlertsService.addNewAlert(alert);
                    me.close();
                }
            });
        };

        me.close = function () {
            $uibModalInstance.dismiss('close');
        };
    }
})();