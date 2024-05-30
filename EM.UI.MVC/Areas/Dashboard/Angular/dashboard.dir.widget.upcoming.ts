(function() {
    angular.module('dashboard').directive('widgetUpcoming', dirFn);

    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.upcoming.html";

        function controller(dashboardGatewaySvc, $q) {
            this.$onInit = () => {
                // bindings
                var vm = this;
                vm.isLoading = false; // disabled for summit so it's always on
                vm.awardVestingCount = 0;
                vm.optionExpireCount = 0;
                vm.pendingExerciseCount = 0;
                vm.gateway = dashboardGatewaySvc;

                var promise1 = getAwardVestingCount();
                var promise2 = getOptionExpirationCount();
                var promise3 = getPendingExercise();

                $q.all([promise1, promise2, promise3]).then(function () {
                    vm.isLoading = false;
                });

                function getAwardVestingCount() {
                    var promise = vm.gateway.getAwardVestingCountPromise();
                    promise.then(function (result) {
                        vm.awardVestingCount = result.data;
                    }).catch(function (err) {
                        console.log(err);
                        vm.awardVestingCount = 0;
                    });
                    return promise;
                }

                function getOptionExpirationCount() {
                    var promise = vm.gateway.getOptionExpirationCountPromise();
                    promise.then(function (result) {
                        vm.optionExpireCount = result.data;
                    }).catch(function (err) {
                        console.log(err);
                        vm.optionExpireCount = 0;
                    });
                    return promise;
                }

                function getPendingExercise() {
                    var promise = vm.gateway.getPendingExerciseCountPromise();
                    promise.then(function (result) {
                        vm.pendingExerciseCount = result.data;
                    }).catch(function (err) {
                        console.log(err);
                        vm.pendingExerciseCount = 0;
                    });
                    return promise;
                }
            };

        }

        return {
            restrict: 'EA',
            scope:
            {

            },
            controller: ['dashboardGatewaySvc','$q',controller],
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        }

    }


})();