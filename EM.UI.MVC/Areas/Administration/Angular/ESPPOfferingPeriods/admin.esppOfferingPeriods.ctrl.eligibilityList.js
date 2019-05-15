(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEligibilityListController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$q", "$uibModal", "uiAlertsService", "$state", "$scope", "$confirm"];

    function ctrlFn(adminEsppOfferingPeriodsService, $q, $uibModal, uiAlertsService, $state, $scope, $confirm) {

        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.dataPager = getDataPager();
        vm.spinner = { active: false };
        vm.selectedRows = [];

        var defer = $q.defer();
        vm.serverFilters = defer.promise;
        var filterOptionsObj = [];
        filterOptionsObj.push({
            id: 'eligibilityStatus', value: ['1 - Eligible to enroll in OP', '2 - Not Eligible to enroll in OP', '3 - Eligible to enroll & make Distrib. Elections']
        });
        defer.resolve(filterOptionsObj);


        vm.columnDefs = [
            { field: "equityholdercode", displayName: "PARTICIPANT ID", visible: true },
            { field: "ownerName", displayName: "PARTICIPANT NAME", visible: true },
            { field: "enrollmentPeriod.enrollmentNumber", displayName: "ENROLLMENT PERIOD NUMBER", visible: true, cellClass: "grid-align-center" },
            {
                field: "hireDate", displayName: "HIRE DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            {
                field: "birthDate", displayName: "BIRTH DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            {
                field: "eligibilityStatus", displayName: "ELIGIBILITY STATUS", visible: true, width: 280, filter: { type: 'select' }
            }
        ];

        vm.rowOnClick = function (rowEntity) {
            addParticipant(rowEntity);
        }

        vm.actionList = [
        {
            displayName: "ADD PARTICIPANT",
            action: addParticipant,
            safeForReadOnly: false
        },
        {
            displayName: "DELETE SELECTED",
            action: deleteSelected,
            disabled: true,
                safeForReadOnly: false
            }
        ];

        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort) {
                var deferredValue = $q.defer();
                if (angular.isUndefined(filters) || filters === null) {
                    filters = {}
                }

                var promise = vm.offeringPeriodsSvc.getEligibilityList(vm.offeringPeriodsSvc.selectedOfferingPeriodId, pageSize, pageNum, filters, sort);
                promise.then(function (result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }
        }

        function addParticipant(rowEntity) {
            uiAlertsService.clearAlerts();
            var isCreatingNew = !angular.isDefined(rowEntity);

            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.modal.eligibilityDetails.html",
                controller: "adminEOPEligibilityDetailController",
                controllerAs: "ctrl",
                size: "xl",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    eligibility: function () {
                        return angular.copy(rowEntity);
                    },
                    isCreatingNew: function () {
                        return isCreatingNew;
                    }
                }
            });

            uibModalInsance.result.then(function (isSaved) {
                if (isSaved) {
                    uiAlertsService.createSavedAlert();
                }

                $state.reload();
            });
        }

        function deleteSelected() {
            $confirm({ text: "Selected eligibilities will be deleted. This cannot be reversed." },
             { size: "sm" })
             .then(function () {
                 uiAlertsService.clearAlerts();
                 vm.spinner.active = true;

                 var alert = {
                     type: 'info',
                     message: 'Deleting ' + vm.selectedRows.length + ' eligibilities...'
                 }
                 uiAlertsService.addNewAlert(alert);
                 var promises = [];
                 vm.selectedRows.forEach(function (eligibility) {
                     promises.push(adminEsppOfferingPeriodsService.deleteEligiblity(eligibility.id));
                 });

                 $q.all(promises)
                     .then(function (results) {
                         var successfulCount = 0;

                         results.forEach(function (result) {
                             if (result.successful) successfulCount++;
                         });

                         if (successfulCount === vm.selectedRows.length) {
                             alert.type = 'success';
                             alert.message = 'Deleted ' + successfulCount + ' eligibilities.';
                         } else {
                             alert.type = 'success';
                             alert.message = 'Unable to delete all the selected eligibilities.';
                         }

                         uiAlertsService.clearAlerts();

                         uiAlertsService.addNewAlert(alert);

                         vm.spinner.active = false;

                         $state.reload();

                     }, function (err) {
                         uiAlertsService.clearAlerts(alert);
                         uiAlertsService.createErrorAlert(err);
                         vm.spinner.active = false;
                     });
             });
        }


        $scope.$watch(function() {
            return vm.selectedRows;
        },
        function(newVal, oldVal) {
            vm.actionList.forEach(function(action) {
                if (action.displayName === "DELETE SELECTED") {
                    action.disabled = newVal.length === 0;
                }
            });
    });

    }
})();