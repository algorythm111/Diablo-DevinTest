(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEnrollmentNewController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "$timeout", "$uibModalInstance", "enrollment", "isCreatingNew", "$q", "$scope", "validationService", "$localStorage", "roleEnum"];

    function ctrlFn(adminEsppOfferingPeriodsService, modalAlertService, $timeout, $uibModalInstance, enrollment, isCreatingNew, $q, $scope, validationService, $localStorage, roleEnum) {

        modalAlertService.clearAlerts();
        $scope.enrollmentForm = {};
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.enrollmentCurrencies = $localStorage.userProfileLocal.companyCurrencySettings?.currencies;
        vm.isMulticurrencyEnabled = vm.offeringPeriodsSvc.getIsMulticurrencyEnabled();
        vm.isLoadingModal = false;
        vm.isCreatingNew = isCreatingNew;
        vm.options = [
            { text: 'Percentage', value: 'Percentage' }, { text: 'Dollar' + (vm.isMulticurrencyEnabled ? ' (Currency)' : ''), value: 'Dollar' }]

        if (isCreatingNew) {
            vm.enrollment = initEnrollment();
            vm.enrollment.payrollElections.push(initPayrollElection());
        }

        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            vm.showIcon = true;
            vm.eqhCodeVisible = false;
        } else {
            vm.showIcon = false;
            vm.eqhCodeVisible = true;
        }

        // variables for typeahead search
        vm.isOnFocus = true;
        vm.loadingparticipant = false;
        vm.noparticipantFound = false;
        vm.participantSearchName = "";
        vm.isParticipantEditable = false;
        vm.lastSearchedName = "";
        vm.errorMessageName = "";
        vm.showPurchasePeriod = false;
        vm.enrollmentPeriodMinDate = null;
        vm.enrollmentPeriodMaxDate = null;
        vm.isEquityHolderNameMasked = false;
        // options
        vm.enrollmentOptions = {};

        vm.maskingRestrictions = $localStorage.userProfileLocal?.maskingRestrictions;
        
        if (this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME')) {
            this.isEquityHolderNameMasked = true;
        }

        // init enrollment period options
        initEnrollmentOptions();
        vm.enrollmentTypeChanged = function () {
            if (vm.enrollment.payrollElections[0].electionContributionMethod === 'Dollar') {
                var compCurrency = vm.offeringPeriodsSvc.getCompensationCurrency(vm.participant.id);
                compCurrency.then(function (result) {
                    if (result.value !== '') {
                        vm.enrollment.payrollElections[0].enrollmentCurrency = result.value
                    }
                    else {
                        vm.enrollment.payrollElections[0].enrollmentCurrency = vm.offeringPeriodsSvc.planSecurityCurrency;
                    }
                });
            }
        }
        vm.startEditingParticipant = function () {
            vm.isParticipantEditable = true;

        }

        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
            if (!vm.showIcon) {
                label = (eq.firstName ? eq.firstName : '') + ' ' + (eq.lastName ? eq.lastName : '') + ' (' + (eq.equityHolderCode ? eq.equityHolderCode : '') + ') ' + (eq.ownerName ? eq.ownerName : '');
            } else {
                label = (eq.firstName ? eq.firstName : '') + ' ' + (eq.lastName ? eq.lastName : '');
            }
            return label;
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
        vm.changeEnrollmentCurrency = function (isoSymbol: string) {
            vm.enrollment.payrollElections[0].enrollmentCurrency = isoSymbol;
        }
        vm.pickparticipant = function ($item) {
            vm.isParticipantEditable = false;
            vm.participant = $item;

            if (vm.participant.equityHolderCompanyInfo.terminationDate) {
                vm.participant.equityHolderCompanyInfo
                    .terminationDate = new Date(vm.participant.equityHolderCompanyInfo.terminationDate);
            }
            var firstName = $item.firstName ? $item.firstName : ""; // first and last name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            var ownerName = $item.ownerName ? $item.ownerName : "";
            let equityHolderCode = $item.equityHolderCode ? $item.equityHolderCode : "";

            if (!vm.eqhCodeVisible) {
                var buffer = "**********";
                if (firstName && lastName) {
                    vm.participantSearchName = lastName + ", " + firstName + " (" + buffer + ")";
                } else {
                    vm.participantSearchName = "(" + buffer + ") " + ownerName;
                }
                vm.lastSearchedName = vm.participantSearchName;
            } else {
                if (firstName && lastName) {
                    vm.participantSearchName = lastName + ", " + firstName + " (" + equityHolderCode + ") " + $item.ownerName;
                } else {
                    vm.participantSearchName = "(" + equityHolderCode + ")  " + ownerName;
                }

                vm.lastSearchedName = vm.participantSearchName;
            }

            var overlappingOPsPromise = vm.offeringPeriodsSvc.checkForOverlappingOPs(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.enrollment.enrollmentPeriodId, vm.participant.id);
            overlappingOPsPromise.then(function (result) {

                var firstName = vm.participant.firstName ? vm.participant.firstName : ""; // first and last name could be undefined, so convert it to ""
                var lastName = vm.participant.lastName ? vm.participant.lastName : "";
                var ownerName = vm.participant.ownerName ? vm.participant.ownerName : "";

                if (result.data == "true") {

                    if (!vm.eqhCodeVisible) {
                        var buffer = "**********";
                        if (firstName && lastName) {
                            vm.errorMessageName = firstName + " " + lastName + " (" + buffer + ")";
                        } else {
                            vm.errorMessageName = "(" + buffer + ") " + ownerName;
                        }
                    } else {
                        if (firstName && lastName) {
                            vm.errorMessageName = firstName + " " + lastName + " (" + $item.equityHolderCode + ") " + $item.ownerName;
                        } else {
                            vm.errorMessageName = "(" + $item.equityHolderCode + ")  " + ownerName;
                        }
                    }

                    modalAlertService.clearAlerts();
                    modalAlertService.createErrorAlert(vm.errorMessageName + " cannot enroll due to an enrollment in an overlapping offering period.");

                    vm.enrollment.payrollElections[0].participantName = null;
                    vm.participant = null;
                    vm.lastSearchedName = "";
                    vm.participantSearchName = "";
                    vm.noparticipantFound = true;
                    vm.isParticipantEditable = true;
                } else {
                    vm.enrollment.equityHolder = $item;
                    modalAlertService.clearAlerts();
                }

            });

        };

        vm.startEditingParticipant = function () {
            vm.isParticipantEditable = true;

        }


        vm.resetToSuccessfulSearch = function () {
            vm.participantSearchName = vm.lastSearchedName;
            vm.isOnFocus = false;
            $timeout(function () {
                vm.loadingparticipant = false;
                vm.noparticipantFound = false;
                vm.enrollmentTypeChanged();
            },
                500);


        }
        vm.enrollmentPeriodChanged = function () {
            vm.isParticipantEditable = true;
            var selectedEnrollmentPeriodId = vm.enrollment.enrollmentPeriodId;
            if ((vm.participant) && (vm.participant.id)) {

                var overlappingOPsPromise = vm.offeringPeriodsSvc.checkForOverlappingOPs(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.enrollment.enrollmentPeriodId, vm.participant.id);
                overlappingOPsPromise.then(function (result) {

                    var firstName = vm.participant.firstName ? vm.participant.firstName : ""; // first and last name could be undefined, so convert it to ""
                    var lastName = vm.participant.lastName ? vm.participant.lastName : "";
                    var ownerName = vm.participant.ownerName ? vm.participant.ownerName : "";

                    if (result.data == "true") {

                        if (!vm.eqhCodeVisible) {
                            var buffer = "**********";
                            if (firstName && lastName) {
                                vm.errorMessageName = firstName + " " + lastName + " (" + buffer + ")";
                            } else {
                                vm.errorMessageName = "(" + buffer + ") " + ownerName;
                            }
                        } else {
                            if (firstName && lastName) {
                                vm.errorMessageName = firstName + " " + lastName + " (" + vm.participant.equityHolderCode + ") " + vm.participant.ownerName;
                            } else {
                                vm.errorMessageName = "(" + vm.participant.equityHolderCode + ")  " + ownerName;
                            }
                        }

                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert(vm.errorMessageName + " cannot enroll due to an enrollment in an overlapping offering period.");

                        vm.enrollment.payrollElections[0].participantName = null;
                        vm.participant = null;
                        vm.lastSearchedName = "";
                        vm.participantSearchName = "";
                        vm.noparticipantFound = true;
                        vm.isParticipantEditable = true;
                    } else {
                        vm.enrollment.equityHolder = undefined;
                        modalAlertService.clearAlerts();
                    }

                });

            }

            for (var i = 0; i < vm.enrollmentOptions.enrollmentPeriodOptions.length; i++) {
                var cur = vm.enrollmentOptions.enrollmentPeriodOptions[i];
                if (selectedEnrollmentPeriodId === cur.id) {
                    vm.enrollment.payrollElections[0].electionDate = new Date(cur.beginDate);
                    vm.enrollmentEnddate = new Date(cur.endDate);
                    vm.enrollmentBegindate = new Date(cur.beginDate);
                    if (cur.purchasePeriodId != undefined) {
                        var promise = vm.offeringPeriodsSvc.getPurchasePeriod(vm.offeringPeriodsSvc.selectedOfferingPeriodId, cur.purchasePeriodId);
                        promise.then(function (result) {
                            vm.enrollment.asOfDate = new Date(result.data.beginDate);
                            vm.enrollmentPeriodMinDate = new Date(result.data.beginDate);
                            vm.enrollmentPeriodMaxDate = new Date(result.data.endDate);
                        });
                        vm.enrollment.asOfDate = vm.offeringPeriodsSvc.offeringPeriod.beginDate;
                        vm.enrollmentPeriodMinDate = new Date(cur.beginDate);
                        vm.enrollmentPeriodMaxDate = new Date(cur.endDate);
                    } else {
                        vm.enrollment.asOfDate = vm.offeringPeriodsSvc.offeringPeriod.beginDate;
                        vm.enrollmentPeriodMinDate = vm.offeringPeriodsSvc.offeringPeriod.beginDate;
                        vm.enrollmentPeriodMaxDate = vm.offeringPeriodsSvc.offeringPeriod.endDate;
                    }
                }
            }
        }

        var dataPromise = vm.offeringPeriodsSvc.getOfferingPeriodDetail(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
        dataPromise.then(function (results) {
            vm.op = results.data;
            vm.op.beginDate = new Date(vm.op.beginDate);
            vm.op.endDate = new Date(vm.op.endDate);
        });
        vm.getFormattedDate = function (date) {
            var year = date.getFullYear();

            var month = (1 + date.getMonth()).toString();
            month = month.length > 1 ? month : '0' + month;

            var day = date.getDate().toString();
            day = day.length > 1 ? day : '0' + day;

            return month + '/' + day + '/' + year;
        }


        vm.formValidation = function () {
            var valid = true;
            var activeForm = $scope.enrollmentForm;
            var electionAmount = $scope.enrollmentForm.electionAmount;
            var electionDate = $scope.enrollmentForm.electionDate;
            var enrollmentDate = $scope.enrollmentForm.enrollmentDate;
            if (vm.enrollment.payrollElections[0].electionContributionMethod == "Percentage" && vm.op.electionSettings.allowPercentBasedContributions) {
                if (vm.enrollment.payrollElections[0].electionAmount > vm.op.electionSettings.maximumPercentBasedContribution ||
                    vm.enrollment.payrollElections[0].electionAmount < vm.op.electionSettings.minimumPercentBasedContribution) {
                    var alert1 = {} as IAlert;
                    alert1.type = "danger";
                    alert1.message = "The election amount should be between " + vm.op.electionSettings.minimumPercentBasedContribution + "% and " + vm.op.electionSettings.maximumPercentBasedContribution + "%";
                    modalAlertService.addNewAlert(alert1);
                    validationService.setFieldDirty(electionAmount);
                    vm.enrollment.payrollElections[0].electionAmount = null;
                    valid = false;
                }
            }
            if (vm.enrollment.payrollElections[0].electionContributionMethod == "Dollar" && vm.op.electionSettings.allowAmountBasedContributions) {
                if (vm.enrollment.payrollElections[0].electionAmount > vm.op.electionSettings.maximumAmountBasedContribution ||
                    vm.enrollment.payrollElections[0].electionAmount < vm.op.electionSettings.minimumAmountBasedContribution) {
                    var alert2 = {} as IAlert;
                    alert2.type = "danger";
                    alert2.message = "The election amount should be between $" + vm.op.electionSettings.minimumAmountBasedContribution + " and $" + vm.op.electionSettings.maximumAmountBasedContribution;
                    modalAlertService.addNewAlert(alert2);
                    validationService.setFieldDirty(electionAmount);
                    vm.enrollment.payrollElections[0].electionAmount = null;
                    valid = false;
                }
            }
            if (vm.enrollment.asOfDate > vm.op.endDate || vm.enrollment.asOfDate < vm.op.beginDate) {
                var alert3 = {} as IAlert;
                alert3.type = "danger";
                alert3.message = "The Enrollment Date should be between " + vm.formatdatetime(vm.op.beginDate) + " and " + vm.formatdatetime(vm.op.endDate);
                modalAlertService.addNewAlert(alert3);
                validationService.setFieldDirty(enrollmentDate);
                vm.enrollment.asOfDate = null;
                valid = false;
            }
            if ((vm.enrollment.payrollElections[0].electionDate > vm.enrollmentEnddate) || (vm.enrollment.payrollElections[0].electionDate < vm.enrollmentBegindate)) {
                var alert4 = {} as IAlert;
                alert4.type = "danger";
                alert4.message = "The election date should be between " + vm.formatdatetime(vm.enrollmentBegindate) + " and " + vm.formatdatetime(vm.enrollmentEnddate);
                modalAlertService.addNewAlert(alert4);
                validationService.setFieldDirty(electionDate);
                vm.enrollment.payrollElections[0].electionDate = null;
                valid = false;
            }
            return valid;
        }


        vm.formatdatetime = function (value) {
            if (!value) { return ''; }
            var mydate = value;
            var dateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
            var formattedDate = moment(mydate).format(dateFormat);
            return formattedDate;
        }
        vm.save = function () {

            modalAlertService.clearAlerts();
            // validation
            var activeForm = $scope.enrollmentForm;
            if (activeForm.$valid) {
                if (vm.formValidation()) {
                    vm.isLoadingModal = true;

                    // set values
                    vm.enrollment.offeringPeriodId = vm.offeringPeriodsSvc.selectedOfferingPeriodId;
                    vm.enrollment.planId = vm.offeringPeriodsSvc.offeringPeriod.plan.id;

                    // set values for election validation
                    vm.enrollment.payrollElections[0].equityHolderId = vm.enrollment.equityHolder.id;
                    vm.enrollment.payrollElections[0].offeringPeriodId = vm.enrollment.offeringPeriodId;
                    vm.enrollment.payrollElections[0].enrollmentPeriodId = vm.enrollment.enrollmentPeriodId;
                    vm.enrollment.fractionRefund = vm.offeringPeriodsSvc.offeringPeriod.plan.fractionRefund;
                    vm.enrollment.overlimitRefund = vm.offeringPeriodsSvc.offeringPeriod.plan.overlimitRefund;
                    var promise;
                    if (isCreatingNew) {
                        promise = vm.offeringPeriodsSvc.createEnrollment(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.enrollment);
                    } else {
                        //promise = vm.offeringPeriodsSvc.updateEligiblity(vm.eligibility, vm.eligibility.id);
                    }
                    modalAlertService.createSavingAlert();
                    promise.then(function (result) {
                        modalAlertService.clearAlerts();
                        $uibModalInstance.close(true);
                    });
                    promise.catch(function (errors) {
                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert(errors);
                    });
                    promise.finally(function () {
                        vm.isLoadingModal = false;
                    });
                }
            }
            else {
                const alert = {} as IAlert;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See fields indicated below.";
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.enrollmentForm);
            }
        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }

        function initEnrollmentOptions() {
            vm.isLoadingModal = true;

            var promises = {
                enrollmentPeriodPromise: adminEsppOfferingPeriodsService.getEnrollmentPeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId),
                purchasePeriodPromise: adminEsppOfferingPeriodsService.getPurchasePeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId)
            };

            $q.all(promises)
                .then(function (results) {
                    var enrollmentPeriods = results.enrollmentPeriodPromise.data;
                    var purchasePeriods = results.purchasePeriodPromise.data;

                    vm.enrollmentOptions.enrollmentPeriodOptions = adminEsppOfferingPeriodsService.constructEnrollmentPeriods(enrollmentPeriods);
                    vm.enrollmentOptions.purchasePeriodOptions = adminEsppOfferingPeriodsService.constructPurchasePeriods(purchasePeriods);

                    vm.isLoadingModal = false;
                }, function (err) {
                    modalAlertService.clearAlerts(alert);
                    modalAlertService.createErrorAlert(err);
                    vm.isLoadingModal = false;
                });
        }

        function initEnrollmentPeriodOptions() {
            var promise = adminEsppOfferingPeriodsService.getEnrollmentPeriods(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
            vm.isLoadingModal = true;
            promise.then(function (result) {
                // construct enrollment period data 
                vm.enrollmentOptions.enrollmentPeriodOptions = adminEsppOfferingPeriodsService
                    .constructEnrollmentPeriods(result.data);

                // set enrollment period by enrollment number for update
                //if (!isCreatingNew) {
                //    var enrollmentPeriod = _.findWhere(vm.enrollmentOptions.enrollmentPeriodOptions, { enrollmentNumber: vm.eligibility.enrollmentPeriod.enrollmentNumber });
                //    vm.enrollment.enrollmentPeriodId = enrollmentPeriod.id;
                //}
                vm.isLoadingModal = false;

            });
            promise.catch(function (err) {
                var alert = { type: "danger", message: "Error getting enrollment period options." }
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
            });
        }

        function initEnrollment() {
            return {
                equityHolder: {},
                status: "Enrolled",
                planId: 0,
                asOfDate: null,
                grantDate: null,
                fairMarketValueAtGrant: 0,
                enrollmentPeriodId: null,
                offeringPeriodId: null,
                withrawDate: null,
                payrollElections: [],
                purchasePeriodId: null
            };
        }

        function initPayrollElection() {
            return {
                enrollmentNumber: 0,
                equityHolderId: 0,
                electionDate: null,
                esppPlanId: 0,
                electionAmount: 0,
                enrollmentCurrency: '-',
                electionContributionMethod: "",
                electionTypes: ["PayrollChange"],
                electionSource: "UserInterface",
                offeringPeriodId: 0,
                enrollmentId: 0,
                enrollmentPeriodID: 0,
                refundTransactionId: 0,
                EsppContributionStatus: "Election Changes"

            }
        }

    }

})();