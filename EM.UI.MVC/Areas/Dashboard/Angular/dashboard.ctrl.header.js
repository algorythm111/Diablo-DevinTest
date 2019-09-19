(function() {

    angular.module('dashboard').controller('dashboardHeaderController', ctrlFn);

    ctrlFn.$inject = ["dashboardSvc", "$q", "$uibModal", "$location", "$sessionStorage", "profileState", "$window"];

    function ctrlFn(dashboardSvc, $q, $uibModal, $location, $sessionStorage, profileState, $window) {

        // totango tracking
        if (useTotango) {
            totango.track("Log in", totangoModules.dashboard);
        }


        var me = this;
        me.dashboardService = dashboardSvc;

        //me.priceData = priceDataFn();
        me.state = profileState;
        me.hasMultipleCompanies = false;
        me.dashboardMessages = {};
        me.uploadStatusDataExists = false;
        me.imageAnnouncement = null;
        var reloadPromise;
        if (me.state.suid.length === 0) {
            reloadPromise = me.state.reload(true);
        } else {
            reloadPromise = me.state.reload();
        }
        reloadPromise.then(function() {
            me.hasMultipleCompanies = me.state.companyCount > 0;
            //share balance will call a plan api for those roles which are included in the includedPlans array
            var includedPlans = [22, 31, 32, 301, 601];
            if (me.state && me.state.storage && includedPlans.indexOf(me.state.storage.roleId) >= 0) {
                me.shareBalanceData = me.dashboardService.getShareBalancePromise();
            }

            if (me.state.storage.roleId === 23) {
                me.esppMilestonesData = me.dashboardService.getEsppMilestone();
                var esppUploadStatus = me.dashboardService.getEsppUploadStatus();
                esppUploadStatus.then(function(result) {
                    if (result.data.length > 0) {
                        me.uploadStatusDataExists = true;
                    }
                });
                me.esppUploadStatusData = me.dashboardService.getEsppUploadStatus();

            }

            var reloadPromise = me.state.reload();
            reloadPromise.then(function() {
                me.hasMultipleCompanies = me.state.companyCount > 0;
            });

            // tour triggering
            var storagePrefix = "dashboard-" + $location.absUrl();
            if ($sessionStorage[storagePrefix] === null) {
                $sessionStorage[storagePrefix] = {};
            }
            me.storage = $sessionStorage[storagePrefix];
            //me.seenTour = me.storage['seenTour']; disabled until we want the tour to show up by default

            me.redirectToLogin = function() {
                $window.location.href = '/EM/Account/Login';
            }

            // template locator
            var protocol = $location.protocol();
            var host = $location.host();
            var modalTemplate = protocol + "://" + host + "/em/Scripts/Angular/modules/tour/tour.modal.html";

            var dashboardMsgsPromise = me.dashboardService.getDashboardMessages();
            dashboardMsgsPromise.then(function(response) {
                var allMsgs = response.data;
                me.dashboardMessages.announcements = _.filter(allMsgs,
                    function(item) {
                        return item.widget.toLowerCase() === "announcement";
                    });
                me.dashboardMessages.news = _.filter(allMsgs,
                    function(item) {
                        return item.widget.toLowerCase() === "news";
                    });
                me.dashboardMessages.alerts = _.filter(allMsgs,
                    function(item) {
                        return item.widget.toLowerCase() === "alert";
                    });
                me.dashboardMessages.milestones = _.filter(allMsgs,
                    function(item) {
                        return item.widget.toLowerCase() === "milestones";
                    });
            });

            var promise = dashboardSvc.getImagePromise(0);
            promise.then(function(result) {
                me.imageAnnouncement = result.data;
            });


            //me.showTour = function () { disabled until we want the tour to show up by default
            //    if (!me.seenTour) {
            //        $uibModal.open({
            //            templateUrl: modalTemplate,
            //            controller: 'tourController',
            //            controllerAs: 'ctrl'
            //        });
            //    }
            //    me.seenTour = true; 
            //    me.storage['seenTour'] = true;
            //}
            //me.showTour(); disabled until we want the tour to show up by default

            function priceDataFn() {
                var deferredValue = $q.defer();
                var securitiesPromise = me.dashboardService.getSecuritiesPromise();
                securitiesPromise.then(function(result) {
                    var securityItems = [];
                    var promises = [];
                    result.forEach(function(securityResult) {
                        var pricePromise = me.dashboardService.getPricesPromise(securityResult.id);
                        promises.push(pricePromise);
                        pricePromise.then(function(priceResult) {
                            if (priceResult.length > 0) {
                                var priceItem = {
                                    securityName: securityResult.securityName,
                                    prices: priceResult
                                }
                                securityItems.push(priceItem);
                            }
                        });
                    });
                    $q.all(promises).then(function() {
                        deferredValue.resolve(securityItems);
                    });
                });
                return deferredValue.promise;
            }

        });
    }
})();