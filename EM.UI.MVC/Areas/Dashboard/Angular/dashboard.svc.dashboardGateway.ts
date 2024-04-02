(function() {

    angular.module('dashboard').service('dashboardGatewaySvc', gwFn);

    gwFn.$inject = ["$resource", "gatewaySvc", "$q", "$window"];
    function gwFn($resource, gatewaySvc, $q, $window) {
        var me = this;

        me.getDashboardMessagesPromise = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/home/messages', null, null);
            return resource.query().$promise;
        };

        me.getEsppMilestone = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/home/esppmilestone', null, null);
            return resource.query().$promise;
        };

        me.getEsppUploadStatus = function () {
            var resource = gatewaySvc.createResourceWithParams('/em/api/home/esppuploadstatus', null, null);
            return resource.query().$promise;
        };

        me.getAwardVestingCountPromise = function() {
            var date = new Date();
            var firstDay = new Date(date.getFullYear(), date.getMonth(), 1);
            var end = new Date();
            var resource = gatewaySvc
                .createResourceWithParams('/EM/api/award/rs/count/vesting', { startDate: firstDay, endDate: end });
            return resource.query().$promise;
        };

        me.getOptionExpirationCountPromise = function() {
            var date = new Date();
            var firstDay = new Date(date.getFullYear(), date.getMonth(), 1);
            var end = new Date();
            var resource = gatewaySvc
                .createResourceWithParams('/EM/api/award/options/count/expiring',
                {
                    startDate: firstDay,
                    endDate:
                        end
                });
            return resource.query().$promise;
        };

        me.getPendingExerciseCountPromise = function() {
            var resource = gatewaySvc.createResource('/EM/api/transaction/exercise/status/count/P');
            var promise = resource.query().$promise;
            return promise;
        };

        // duplicate of plan service, but used for auth shares
        me.getPlanListPromise = function () {
            var planListResource = gatewaySvc.createResource('/EM/api/plan');
            var deferredValue = $q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            }).catch(function() {
                $window.location.href = '/EM/Account/Login';
            });
            return deferredValue.promise;
        };

        me.getSecurityListPromise = function () {
            var securityListResource = gatewaySvc.createResource('/EM/api/securities');
            var deferredValue = $q.defer();
            var actualPromise = securityListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            }).catch(function () {
                $window.location.href = '/EM/Account/Login';
            });
            return deferredValue.promise;
        };

        me.getPriceListPromise = function(securityId) {
            var planListResource = gatewaySvc
                .createResourceWithParams('/EM/api/securities/detail/:id/MarketPrices',
                    { id: securityId, lookbackPeriods: 10 });
            var deferredValue = $q.defer();
            var actualPromise = planListResource.query().$promise;
            actualPromise.then(function(result) {
                    deferredValue.resolve(result.data);
                })
                .catch(function() {
                    $window.location.href = '/EM/Account/Login';
                });
            return deferredValue.promise;
        };

        me.getBatchReportsPromise = function() {
            var d = new Date();
            d.setDate(d.getDate() - 7);
            var start = new Date(d);
            var end = new Date();
            var batchReportResource = gatewaySvc
                .createResourceWithParams('/EM/api/reports/batch/jobs', { startDate: start, endDate: end });
            var deferredValue = $q.defer();
            var actualPromise = batchReportResource.query().$promise;
            actualPromise.then(function(result) {
                    deferredValue.resolve(result.data);
                })
                .catch(function() {
                    $window.location.href = '/EM/Account/Login';
                });
            return deferredValue.promise;
        };


        me.getImagePromise = function (imageType) {
            var imageResource = gatewaySvc.createResourceWithParams('/em/api/home/image/:imageType', { imageType: imageType });
            return imageResource.query().$promise;
        }

        me.getDundasDashboardDetails = function(dashboardId) {
            var getDundasDashboardDetails = gatewaySvc.createResource("/api/dashboard/DundasDashboardDetails/:id", { id: dashboardId });
            return getDundasDashboardDetails.get().$promise;
        };
    }

})();