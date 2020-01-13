(function () {

    'use strict';

    angular.module('admin.participants').controller('adminParticipantBulkEditController', ctrlFn);

    ctrlFn.$inject = ["participantSvc", "$uibModalInstance", "$scope", "$localStorage"];
    function ctrlFn(participantSvc, $uibModalInstance, $scope, $localStorage) {

        var vm = this;

        vm.participantService = participantSvc;
        vm.participantService.isInitialized.initialized = false;
        vm.participantService.loadDefaultsBulkEdit();

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        vm.bulkEditAsOfDate = new Date();

        vm.equityHolderItems = {

            compensationSource: { id: "compensationSource", value: "" },
            citizenship: { id: "citizenship", value: "" },
            exerciseTaxTreatment: { id: "exerciseTaxTreatment", value: "" },
            homeCountry: { id: "homeCountry", value: "" },
            hostCountry: { id: "hostCountry", value: "" },
            expatriateTaxStatus: { id: "expatriateTaxStatus", value: "" },
            relationship: { id: "relationship", value: "" },
            hireDate: { id: "hireDate", value: "" },
            terminationDate: { id: "terminationDate", value: "" },
            terminationType: { id: "terminationType", value: "" },
            status: { id: "status", value: "" },
            title: { id: "title", value: "" },
            department: { id: "department", value: "" },
            branch: { id: "branch", value: "" },
            section: { id: "section", value: "" },
            subsidiary: { id: "subsidiary", value: "" },
            annualSalary: { id: "annualSalary", value: "" },
            taxEntityID: { id: "taxEntityID", value: "" },
            experienceGroup: { id: "experienceGroup", value: "" },
            isBlackoutInsider: { id: "isBlackoutInsider", value: "" },
            isOfficer: { id: "isOfficer", value: "" },
            isSection16Insider: { id: "isSection16Insider", value: "" },
            isNamedExecutive: { id: "isNamedExecutive", value: "" },
            isOver10PercentOwner: { id: "isOver10PercentOwner", value: "" },
            isDirector: { id: "isDirector", value: "" },
            suspendAwardVestUponTerm: { id: "suspendAwardVestUponTerm", value: "" },
            prohibitEsppLongShares: { id: "prohibitEsppLongShares", value: "" },
            prohibitOptionLongShares: { id: "prohibitOptionLongShares", value: "" },
            prohibitRsLongShares: { id: "prohibitRsLongShares", value: "" }
        };

        // reset termination date and type when status is not Terminated
        vm.updateTermDates = function () {

            if (vm.equityHolderItems.status !== 't') {
                vm.equityHolderItems.terminationDate.value = "";
                vm.equityHolderItems.terminationType.value = "";
                $scope.partBulkEditForm.terminationDate.$setPristine();
                $scope.partBulkEditForm.terminationType.$setPristine();
                
            }
        }

        vm.save = function () {

            var results = {};
            var updatedInfo = {};

            for (var itemId in vm.equityHolderItems) {
                var curItem = vm.equityHolderItems[itemId];

                if (curItem.value || curItem.value === false) {
                    updatedInfo[curItem.id] = curItem.value;
                }
            }
            results.map = updatedInfo;
            results.asOfDate = vm.bulkEditAsOfDate;
            $uibModalInstance.close(results);
        }

        vm.cancel = function () {

            $uibModalInstance.dismiss();
        }

    }


})();