(function () {
    angular.module('nav').controller('navController', ctrlFn);

    ctrlFn.$inject = ["$uibModal", "$location", "searchSvc", "$window", "searchGatewaySvc", "profileState", "$scope", "$sessionStorage", "$localStorage", "$timeout"];
    function ctrlFn($uibModal, $location, searchSvc, $window, searchGatewaySvc, profileState, $scope, $sessionStorage, $localStorage, $timeout) {
        var vm = this;
        $scope.isNavCollapsed = true;
        vm.isSmallWindow = false;
        vm.shouldShowInputBox = false;
        vm.searchBoxVisible = false;
        vm.searchSvc = searchSvc;
        vm.searchGatewaySvc = searchGatewaySvc;
        vm.profileState = profileState;
        vm.searchText = '';
        vm.toggleSearchBox = function () {
            vm.searchBoxVisible = !vm.searchBoxVisible;
        }
        vm.multiples = { hasMultipleCompanies: false, hasMultipleRoles: false };
        if ($sessionStorage['navSession'] == null) {
            $sessionStorage['navSession'] = {};
        }
        vm.storage = $sessionStorage['navSession'];

        Promise.all([
            vm.profileState.reload(),
            vm.profileState.getUserSession()
        ]).then(x => {
            vm.multiples.hasMultipleCompanies = vm.profileState.companyCount > 1;
            vm.multiples.hasMultipleRoles = vm.profileState.roleCount > 1;
            vm.companyName = $localStorage.userProfileLocal.companyName;
            vm.showClassicExperienceSwitcher = $localStorage.userProfileLocal.showClassicExperienceSwitcher;
            vm.refreshTimestamp = !!$localStorage.userProfileLocal.refreshTimestamp ? new Date(Date.parse($localStorage.userProfileLocal.refreshTimestamp)).toLocaleDateString() : "";
            vm.showChangePasswordLink = $localStorage.userProfileLocal.showChangePasswordLink;
            vm.preclearanceEnabled = $localStorage.userProfileLocal.preClearanceEnabled;
            vm.isSOARole = $localStorage.userProfileLocal.roleId === 22;
            vm.account = x[1];
        });

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var modalTemplate = protocol + "://" + host + "/em/Scripts/Angular/modules/tour/tour.modal.html";
        var helpModal = protocol + "://" + host + "/em/Scripts/Angular/modules/header/nav.modal.help.html";
        var passwordTemplate = protocol + "://" + host + "/em/Scripts/Angular/modules/header/nav.modal.changePassword.html";

        vm.showPreclearanceNotification = function () {
            return vm.preclearanceEnabled && vm.isSOARole;
        };

        vm.showTour = function () {
            $uibModal.open({
                templateUrl: modalTemplate,
                controller: 'tourController',
                controllerAs: 'ctrl'
            });
        }

        vm.showHelp = function (netSuiteUrl, colorScheme) {
            $uibModal.open({
                templateUrl: helpModal,
                controller: 'helpController',
                controllerAs: 'ctrl',
                windowClass: 'modal-help-page ' + colorScheme,
                resolve:
                {
                    netSuiteURL: function () { return netSuiteUrl; }
                }
            });
        }

        vm.goToLegacy = function () {
            var redirectUrl = protocol + "://" + host + "/sys/default.aspx?suid=" + vm.account.suid;
            $window.location.href = redirectUrl;
        }

        // launches help system (makes reference to currentContext.js)
        vm.currentContextHelp = function () {
            // totango tracking
            if (useTotango) {
                totango.track("User Help Click", totangoModules.dashboard);
            }
            window.currentContext.go(profileState.storage.roleId);
        }

        // change password
        vm.showChangePassword = function () {
            var modalInstance = $uibModal.open({
                templateUrl: passwordTemplate,
                controller: 'changePasswordCtrl',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve:
                {
                    loginId: function () { return vm.account.loginId; }
                }
            });
            modalInstance.result.then(function () {
                return;
            });
        }

        vm.search = function (text) {
            return vm.searchSvc.search(text, vm.profileState.storage.roleId);
        }

        //took a copy before removing unused parameters to make resharper compliant
        //vm.pickSearchResult = function ($item, $model, $label, $event) {
        vm.pickSearchResult = function ($item) {
            $window.location.hash = '';
            $window.location.search = '';
            $window.location.href = $window.location.origin + ($item.destUrl.startsWith('/') ? $item.destUrl : '/' + $item.destUrl);
        };

        vm.clearSearchText = function () {

            if (vm.searchSvc.isLoading) {
                return;
            }
            if (vm.isSmallWindow && !vm.searchText) {
                vm.shouldShowInputBox = !vm.shouldShowInputBox;
            }
            vm.searchText = "";
        }

        //approved role id's to fetch pedning exercise approvals
        var includedExerciseApprovals = [22, 31, 32, 13, 301];

        // look for pending exercise approvals
        vm.pendingApprovals = 0;
        if (vm.storage['lastCheck']) {

            var lastUpdate = new Date(vm.storage['lastCheck']);
            var now = new Date();
            var origMs = lastUpdate.getTime();
            var nowMs = now.getTime();
            // 30 minutes pass, invalidate cache
            if (origMs + 1800000 < nowMs) {
                if (vm.profileState &&
                    vm.profileState.storage &&
                    includedExerciseApprovals.indexOf(vm.profileState.storage.roleId) >= 0) {
                    var expiredPromise = vm.searchGatewaySvc.getPendingExerciseApprovals();
                    expiredPromise.then(function (result) {
                        vm.pendingApprovals = result.data.length;
                        vm.storage['pendingApprovals'] = vm.pendingApprovals;
                        vm.storage['lastCheck'] = new Date();
                    }).catch(function () {
                        $window.location.href = '/EM/Account/Login';
                    });
                }
            } else {
                vm.pendingApprovals = vm.storage['pendingApprovals'];
            }

        } else {
            if (vm.profileState && vm.profileState.storage && includedExerciseApprovals.indexOf(vm.profileState.storage.roleId) >= 0) {
                var exerApprovalPromise = vm.searchGatewaySvc.getPendingExerciseApprovals();
                exerApprovalPromise.then(function (result) {
                    vm.pendingApprovals = result.data.length;
                    vm.storage['pendingApprovals'] = vm.pendingApprovals;
                    vm.storage['lastCheck'] = new Date();
                }).catch(function () {
                    $window.location.href = '/EM/Account/Login';
                });
            }
        }

        vm.logout = function () {
            var listPageSettings = $localStorage['listPageSettings'];
            $localStorage.$reset();

            // Persist list page data
            if (listPageSettings != null) {
                $localStorage['listPageSettings'] = listPageSettings;
            }

            vm.profileState.clearUserSession();

            $window.location.href = "/EM/Account/Logout";
        }

        $scope.$watch(function () {
            return $window.innerWidth;
        },
            function (newVal) {
                $timeout(function () {
                    vm.isSmallWindow = newVal <= 1480;
                },
                    0);
            });
    }
})();
