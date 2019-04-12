(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsDeleteRSEventsController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "grantService", "gatewaySvc", "$scope"];
    function ctrlFn($uibModalInstance, grantService, gatewaySvc, $scope) {

        grantService.isInitialized.intialized = false;

        var vm = this;

        $scope.deleteEventFilterForm = {};

        vm.filterItems = {
            fromDate: null,
            toDate: null,
            grantPackageCodeId: null,
            awardTypeCode: 'NonPerformanceRS',
            dateType: 'E'
        };

        vm.grantPackageCodeListOptions = [];

        vm.grantService = grantService;

        // init options for grant package code
        var getPromise = grantService.getEventOptionsForRS();
        getPromise.then(function (result) {
            console.log(result);
            var eventItems = gatewaySvc.propToArray(result.grantPackageCodes);
            eventItems.forEach(function (item) {
                item.id = item.id;
                vm.grantPackageCodeListOptions.push(item);
            });
            grantService.isInitialized.intialized = true;

        });

        vm.results = {
            alerts: []
        };

        vm.executeDelete = function () {
            var alert = {};

            // validation
            console.log($scope);
            var activeForm = $scope.deleteEventFilterForm;
            if (activeForm.$invalid) {


                if (vm.results.alerts.length > 0) {
                    vm.results.alerts.splice(0, vm.results.alerts.length);
                }

                    alert.type = "danger";
                    alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                    vm.results.alerts.push(alert);
                    return;
            }
            else if (vm.filterItems.fromDate.getTime() > vm.filterItems.toDate.getTime()) {

                if (vm.results.alerts.length > 0) {
                    vm.results.alerts.splice(0, vm.results.alerts.length);
                }

                    alert.type = "danger";
                    alert.message = "From Date cannot be prior to To Date.";
                    vm.results.alerts.push(alert);
                    return;
            } else {

                if (!vm.filterItems.grantPackageCodeId) {
                    vm.filterItems.grantPackageCodeId = 0;
                }

                var deletePromise = grantService.deleteEventsForRS(vm.filterItems.awardTypeCode, vm.filterItems.fromDate, vm.filterItems.toDate, vm.filterItems.grantPackageCodeId, vm.filterItems.dateType);
                deletePromise.then(function (result) {
                    console.log(result);
                });
                deletePromise.catch(function(err) {

                });
                deletePromise.finally(function() {
                    grantService.isInitialized.intialized = true;
                    $uibModalInstance.close();

                });

            }



        }

        vm.cancel = function () {

            $uibModalInstance.dismiss();
        }




    }


})();