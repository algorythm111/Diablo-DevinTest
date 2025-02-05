(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEligibilityDetailController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "$q", "$timeout", "$uibModalInstance", "eligibility", "isCreatingNew", "$scope", "validationService", "$localStorage", "roleEnum"];

    function ctrlFn(adminEsppOfferingPeriodsService,
        modalAlertService,
        $q,
        $timeout,
        $uibModalInstance,
        eligibility,
        isCreatingNew,
        $scope,
        validationService,
        $localStorage,
        roleEnum) {

        modalAlertService.clearAlerts();
        $scope.eligibilityForm = {};
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;

        vm.isLoadingModal = true;
        vm.isCreatingNew = isCreatingNew;
        vm.latestEqhCodeBuffer = "";
        vm.eqhCodeBuffer = "";
        vm.enrollmentPeriodSelected = false;
        
        vm.maskingRestrictions = $localStorage.userProfileLocal?.maskingRestrictions;
        vm.isComponentMasked = function (key: string) {
            return this.maskingRestrictions.includes(key);
        }        

        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            vm.showIcon = true;
            vm.eqhCodeVisible = false;
        } else {
            vm.showIcon = false;
            vm.eqhCodeVisible = true;
        }

        vm.revealEqhCode = function () {
            vm.latestEqhCodeBuffer =
                !vm.eqhCodeVisible ? vm.eligibility.equityholdercode : vm.eqhCodeBuffer;
            vm.eqhCodeVisible = !vm.eqhCodeVisible;
        }
        vm.concealEqhCode = function () {
            vm.eqhCodeBuffer = "**********";
            if (angular.isDefined(vm.latestEqhCodeBuffer)) {
                vm.eligibility.equityholdercode = vm.latestEqhCodeBuffer;
            }
            if (!vm.eqhCodeVisible) {
                vm.latestEqhCodeBuffer = vm.eqhCodeBuffer;
            }
        }


        $scope.$on("partDataInitalized",
            function () {
                $timeout(function () {
                    vm.latestEqhCodeBuffer = angular.isDefined(vm.eligibility.equityholdercode) ? vm.eligibility.equityholdercode : "";
                    vm.concealEqhCode();
                }, 500);
            });



        function loadeligibilityoptions() {
            var promise = vm.offeringPeriodsSvc.getEligibilityOptions();
            promise.then(function (data) {
                vm.eligibilityParticipantsOptions = adminEsppOfferingPeriodsService.massageOptionsData(data);
                console.log(data);
                vm.districtOrRegion = data.district;
                vm.stateOrProvince = data.state;
                vm.countryCode = data.country;
                vm.userAuthenticationFields = data.userAuthenticationFields;
            });
            return promise;
        }

        function initEnrollmentPeriodOptions() {
            var promise = adminEsppOfferingPeriodsService.getEnrollmentPeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
            promise.then(function (result) {
                // construct enrollment period data 
                vm.eligibilityOptions.enrollmentPeriodOptions = adminEsppOfferingPeriodsService
                    .constructEnrollmentPeriods(result.data);
            });
            promise.catch(function (err) {
                var alert = { type: "danger", message: "Error getting enrollment period options." }
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
            });
            return promise;
        }

        if (isCreatingNew) {
            vm.eligibility = initEligibility();
            loadeligibilityoptions();
            initEnrollmentPeriodOptions();
            vm.isLoadingModal = false;
        } else {
            var promises = {
                options: loadeligibilityoptions(),
                enrollmentperiod: initEnrollmentPeriodOptions()
            };
            $q.all(promises).then(function (result) {
                var promise = vm.offeringPeriodsSvc.getEligiblity(eligibility.id);
                promise.then(function (data) {
                    vm.eligibility = data;
                    vm.eligibility.eligibilityDate = new Date(vm.eligibility.eligibilityDate);
                    vm.pickparticipant(vm.eligibility);
                }
                ).finally(function () {
                    vm.isLoadingModal = false;
                });
            });
        }


        // variables for typeahead search
        vm.isOnFocus = true;
        vm.loadingparticipant = false;
        vm.noparticipantFound = false;
        vm.participantSearchName = "";
        vm.isParticipantEditable = true;
        vm.lastSearchedName = "";

        // options
        vm.eligibilityOptions = {};
        vm.eligibilityOptions.statusOptions = initStatusOptions();
        vm.eligibilityOptions.contributionGroupOptions = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        vm.eligibilityOptions.exerciseTaxTreatmentOptions = initExerciseTaxTreatmentOptions();
        vm.eligibilityOptions.relationshipToCompanyOptions = initRelationshiptoCompanyOptions();
        // init enrollment period options


        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
            
            var firstName = eq.firstName ? eq.firstName : ""; // first and last name could be undefined, so convert it to ""
            var lastName = eq.lastName ? eq.lastName : "";
            var ownerName = eq.ownerName ? eq.ownerName : "";
            var equityholdercode = eq.equityholdercode ? eq.equityholdercode : "";
            if (!vm.showIcon) {
                label = firstName + ' ' + lastName + ' (' + equityholdercode + ') ' + ownerName;
            } else {
                label = firstName + ' ' + lastName;
            }
            return label;
        }

        vm.startEditingParticipant = function () {
            vm.isParticipantEditable = true;
        }

        vm.participantTypeAheadFormat = function (model) {
            if (vm.participant && vm.participant.constructor === Array) {
                for (var i = 0; i < vm.proxyparticipant.length; i++) {
                    var cur = vm.participant[i];
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        vm.pickparticipant = function ($item) {
            vm.isParticipantEditable = false;
            vm.participant = $item;

            var hideCode = vm.isComponentMasked('f_PARTICIPANT ID'); 
            var hideName = vm.isComponentMasked('f_FIRST NAME') ||
                vm.isComponentMasked('f_MIDDLE NAME') ||
                vm.isComponentMasked('f_LAST NAME') ||
                vm.isComponentMasked('f_OWNER NAME');

            var firstName = $item.firstName ? $item.firstName : ""; // first and last name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            var ownerName = $item.ownerName ? $item.ownerName : "";
            var equityholdercode = $item.equityholdercode ? $item.equityholdercode : "";

            if (!vm.eqhCodeVisible) {
                var buffer = "**********";
                if (firstName && lastName) {
                    vm.participantSearchName = (hideName ? "" : (lastName + ", " + firstName)) + " (" + buffer + ")";
                } else {
                    vm.participantSearchName = "(" + buffer + ") " + (hideName ? "" : ownerName);
                }
                vm.lastSearchedName = vm.participantSearchName;
            }
            else {
                if (firstName && lastName) {
                    vm.participantSearchName = (hideName ? "" : (lastName + ", " + firstName)) + " (" + (hideCode ? "" : equityholdercode) + ") ";// + $item.ownerName;
                } else {
                    vm.participantSearchName = "(" + (hideCode ? "" : equityholdercode) + ") " + (hideName ? "" : ownerName);
                }
                vm.lastSearchedName = vm.participantSearchName;
            }

            vm.eligibility.firstName = $item.firstName;
            vm.eligibility.middleName = $item.middleName;
            vm.eligibility.lastName = $item.lastName;
            vm.eligibility.taxId = $item.taxId;
            vm.eligibility.section16Insider = $item.section16Insider;

            vm.eligibility.addressLine1 = $item.addressLine1;
            vm.eligibility.addressLine2 = $item.addressLine2;
            vm.eligibility.addressLine3 = $item.addressLine3;
            vm.eligibility.districtOrRegion = $item.districtOrRegion;

            vm.eligibility.city = $item.city;
            vm.eligibility.stateOrProvince = $item.stateorProvinceCode;
            vm.eligibility.postalCode = $item.postalCode;
            vm.eligibility.countryCode = $item.countryCode;

            vm.eligibility.exerciseTaxTreatment = $item.exerciseTaxTreatment;
            vm.eligibility.relationshiptoCompanyCode = $item.relationshiptoCompanyCode;
            vm.eligibility.emailAddress = $item.emailAddress;

            vm.eligibility.equityholdercode = $item.equityholdercode;
            if (angular.isDefined($item.hireDate)) {
                vm.eligibility.hireDate = new Date($item.hireDate);
            }
            if (angular.isDefined($item.birthDate)) {
                vm.eligibility.birthDate = new Date($item.birthDate);
            }
            if (angular.isDefined($item.ownerName)) {
                vm.eligibility.ownerName = $item.ownerName;
            }

            $scope.$broadcast("partDataInitalized");

        };



        vm.resetToSuccessfulSearch = function () {
            vm.participantSearchName = vm.lastSearchedName;
            vm.isOnFocus = false;
            $timeout(function () {
                vm.loadingparticipant = false;
                vm.noparticipantFound = false;
            },
                500);
        }


        vm.save = function () {
            var alert = {} as IAlert;
            modalAlertService.clearAlerts();
            // validation
            var activeForm = $scope.eligibilityForm;

            if (activeForm.$valid) {
                vm.isLoadingModal = true;

                var promise;
                if (isCreatingNew) {
                    promise = vm.offeringPeriodsSvc.createEligiblity(vm.eligibility);
                } else {
                    // hold on this for now
                    promise = vm.offeringPeriodsSvc.updateEligiblity(vm.eligibility, vm.eligibility.id);
                }
                modalAlertService.createSavingAlert();
                promise.then(function (result) {
                    modalAlertService.clearAlerts();
                    $uibModalInstance.close(true);
                });
                promise.catch(function (errors) {
                    modalAlertService.clearAlerts();
                    for (var i = 0; i < errors.data.errors.length; i++) {
                        if (angular.isDefined(vm.userAuthenticationFields[0]))
                            errors.data.errors[i] = errors.data.errors[i].replace("AuthenticationField1", vm.userAuthenticationFields[0].value);
                        if (angular.isDefined(vm.userAuthenticationFields[1]))
                            errors.data.errors[i] = errors.data.errors[i].replace("AuthenticationField2", vm.userAuthenticationFields[1].value);
                        if (angular.isDefined(vm.userAuthenticationFields[2]))
                            errors.data.errors[i] = errors.data.errors[i].replace("AuthenticationField3", vm.userAuthenticationFields[2].value);
                        if (angular.isDefined(vm.userAuthenticationFields[3]))
                            errors.data.errors[i] = errors.data.errors[i].replace("AuthenticationField4", vm.userAuthenticationFields[3].value);
                    }
                    modalAlertService.createErrorAlert(errors);
                });
                promise.finally(function () {
                    vm.isLoadingModal = false;
                });
            } else {
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See fields indicated below.";
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.eligibilityForm);
            }

        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }

        vm.checkEnrollmentPeriod = function () {

            if (vm.eligibility.enrollmentPeriod.enrollmentNumber) {
                vm.enrollmentPeriodSelected = true;
            }
            else {
                vm.enrollmentPeriodSelected = false;
            }

            vm.eligibility.enrollmentPeriodId = 0;
            vm.eligibility.offeringPeriodId = 0;

            vm.eligibilityOptions.enrollmentPeriodOptions.forEach(function (enrollmentPeriodLoop) {
                if (vm.eligibility.enrollmentPeriodId == 0 && enrollmentPeriodLoop.enrollmentNumber == vm.eligibility.enrollmentPeriod.enrollmentNumber) {
                    vm.eligibility.enrollmentPeriodId = enrollmentPeriodLoop.id;
                    vm.eligibility.offeringPeriodId = enrollmentPeriodLoop.offeringPeriodId;
                }
            });

            vm.isParticipantEditable = true;
            vm.participantSearchName = "";
            vm.eligibility.firstName = "";
            vm.eligibility.middleName = "";
            vm.eligibility.lastName = "";
            vm.eligibility.taxId = "";
            vm.eligibility.address1 = "";
            vm.eligibility.address2 = "";
            vm.eligibility.address3 = "";
            vm.eligibility.districtOrRegion = "";
            vm.eligibility.city = "";
            vm.eligibility.stateOrProvince = "";
            vm.eligibility.postalCode = "";
            vm.eligibility.countryCode = "";
            vm.latestEqhCodeBuffer = "";
            vm.eligibility.exerciseTaxTreatment = "Payment(with Exercise)";
            vm.eligibility.relationshiptoCompanyCode = "E = Employee";
            vm.eligibility.emailAddress = "";
            vm.eligibility.hireDate = "";
            vm.eligibility.birthDate = "";
            vm.eligibility.lineItem = "";
            vm.eligibility.userCode1 = "";
            vm.eligibility.authUserDefinedField1 = "";
            vm.eligibility.authUserDefinedField2 = "";
            vm.eligibility.authUserDefinedField3 = "";
            vm.eligibility.authUserDefinedField4 = "";

        };

        function initStatusOptions() {
            return [
                "1 - Eligible to enroll in OP",
                "2 - Not Eligible to enroll in OP",
                "3 - Eligible to enroll & make Distrib. Elections"
            ];
        }
        function initExerciseTaxTreatmentOptions() {
            return [
                "Payment(with Exercise)",
                "Payroll (deduction)",
                "Form 1099 Reporting"
            ];
        }
        function initRelationshiptoCompanyOptions() {
            return [
                "E = Employee",
                "N = non-Employee"
            ];

        }

        function initEligibility() {
            return {
                enrollmentPeriod: null,
                eligibilityDate: "",
                companyId: 0,
                contributionGroup: 1,
                eligibilityStatus: "1 - Eligible to enroll in OP",
                exerciseTaxTreatment: "Payment(with Exercise)",
                relationshiptoCompanyCode: "E = Employee"
            };
        }

    }

})();