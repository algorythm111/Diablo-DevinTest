(function() {

    angular.module('dashboard').controller('dashboardHeaderController', ctrlFn);

    ctrlFn.$inject = ["dashboardSvc", "$q", "$uibModal", "$location", "$sessionStorage", "profileState", "$window", "roleEnum"];
    function ctrlFn(dashboardSvc, $q, $uibModal, $location, $sessionStorage, profileState, $window, roleEnum) {

        // totango tracking
        if (useTotango) {
            totango.track("Log in", totangoModules.dashboard);
        }


        var vm = this;
        vm.dashboardService = dashboardSvc;

        //vm.priceData = priceDataFn();
        vm.state = profileState;
        vm.hasMultipleCompanies = false;
        vm.dashboardMessages = {};
        vm.uploadStatusDataExists = false;
        vm.imageAnnouncement = null;
        var reloadPromise;
        if (vm.state.suid.length === 0) {
            reloadPromise = vm.state.reload(true);
        } else
        {
            reloadPromise = vm.state.reload();
        }
        reloadPromise.then(function () {
            vm.hasMultipleCompanies = vm.state.companyCount > 0;
            //share balance will call a plan api for those roles which are included in the includedPlans array
            var includedPlans = [22, 31, 32, 301, 601];
            if (vm.state && vm.state.storage && includedPlans.indexOf(vm.state.storage.roleId) >= 0) {
                vm.shareBalanceData = vm.dashboardService.getShareBalancePromise();
            }

            if (vm.state.storage.roleId === roleEnum.ESPP_Plan_Admin || vm.state.storage.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
                vm.esppMilestonesData = vm.dashboardService.getEsppMilestone();
                var esppUploadStatus = vm.dashboardService.getEsppUploadStatus();
                esppUploadStatus.then(function (result) {
                    if (result.data.length > 0) {
                        vm.uploadStatusDataExists = true;
                    }
                });
                vm.esppUploadStatusData = vm.dashboardService.getEsppUploadStatus();

            }

            //var reloadPromise = vml.state.reload();
            //reloadPromise.then(function() {
            //    vm.hasMultipleCompanies = vm.state.companyCount > 0;
            //});


        // tour triggering
        var storagePrefix = "dashboard-" + $location.absUrl();
        if ($sessionStorage[storagePrefix] === null) {
            $sessionStorage[storagePrefix] = {};
        }
        vm.storage = $sessionStorage[storagePrefix];
        //vm.seenTour = vm.storage['seenTour']; disabled until we want the tour to show up by default

        vm.redirectToLogin = function () {
            $window.location.href = '/EM/Account/Login';
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var modalTemplate = protocol + "://" + host + "/em/Scripts/Angular/modules/tour/tour.modal.html";

        var dashboardMsgsPromise = vm.dashboardService.getDashboardMessages();
        dashboardMsgsPromise.then(function(response) {
            var allMsgs = response.data;
            vm.dashboardMessages.announcements = _.filter(allMsgs,
                            function(item) {
                                return item.widget.toLowerCase() === "announcement";
                            });
            vm.dashboardMessages.news = _.filter(allMsgs,
                            function (item) {
                                return item.widget.toLowerCase() === "news";
                            });
            vm.dashboardMessages.alerts = _.filter(allMsgs,
                            function (item) {
                                return item.widget.toLowerCase() === "alert";
                            });
            vm.dashboardMessages.milestones = _.filter(allMsgs,
                            function(item) {
                                return item.widget.toLowerCase() === "milestones";
                            });
        });

        var promise = dashboardSvc.getImagePromise(0);
        promise.then(function (result) {
            vm.imageAnnouncement = result.data;
        });
        

        //vm.showTour = function () { disabled until we want the tour to show up by default
        //    if (!vm.seenTour) {
        //        $uibModal.open({
        //            templateUrl: modalTemplate,
        //            controller: 'tourController',
        //            controllerAs: 'ctrl'
        //        });
        //    }
        //    vm.seenTour = true; 
        //    vm.storage['seenTour'] = true;
        //}
        //vm.showTour(); disabled until we want the tour to show up by default

        function priceDataFn() {
            var deferredValue = $q.defer();
            var securitiesPromise = vm.dashboardService.getSecuritiesPromise();
            securitiesPromise.then(function (result) {
                var securityItems = [];
                var promises = [];
                result.forEach(function(securityResult) {
                    var pricePromise = vm.dashboardService.getPricesPromise(securityResult.id);
                    promises.push(pricePromise);
                    pricePromise.then(function (priceResult) {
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