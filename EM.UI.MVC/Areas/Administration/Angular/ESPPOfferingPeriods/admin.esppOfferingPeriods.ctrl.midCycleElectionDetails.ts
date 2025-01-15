(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPMidCycleElectionDetailsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "modalAlertService", "$timeout", "$uibModalInstance", "payrollElection", "isCreatingNew", "enrollment", "type", "$q", "$scope", "validationService", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, modalAlertService, $timeout, $uibModalInstance, payrollElection, isCreatingNew, enrollment, type, $q, $scope, validationService, $localStorage) {

        modalAlertService.clearAlerts();
        $scope.midCycleElectionForm = {};

        var vm = this;
        var selectedPurchasePeriodId = null;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;

        vm.isLoadingModal = false;
        vm.isCreatingNew = isCreatingNew;
        vm.enrollment = enrollment;
        vm.type = type;
        vm.enrollment.enrollmentPeriodBeginDate = new Date(vm.enrollment.enrollmentPeriodBeginDate);
        vm.enrollment.enrollmentPeriodEndDate = new Date(vm.enrollment.enrollmentPeriodEndDate);
        vm.enrollment.purchasePeriodBeginDate = null;
        vm.enrollment.purchasePeriodEndDate = null;
        vm.enrollment.enrollmentCurrency = null;
        vm.currencySettings = $localStorage.userProfileLocal.companyCurrencySettings;
        if (vm.currencySettings) {
            vm.enrollmentCurrencies = vm.currencySettings.currencies;
            vm.allowMulticurrency = vm.currencySettings.allowMultiCurrency;
            if (vm.allowMulticurrency) {
                if (vm.enrollment.compensationCurrencyIsoCode) {
                    const enrollmentCurrencyParts = vm.enrollment.compensationCurrencyIsoCode.split('|');
                    if (enrollmentCurrencyParts.length === 3) {
                        const newCurrency = {
                            isoSymbol: enrollmentCurrencyParts[1],
                            englishName: enrollmentCurrencyParts[2],
                            symbol: enrollmentCurrencyParts[0]
                        };

                        const isEnrollmentCurrencyUnique = !vm.currencySettings.currencies.some(currency => currency.isoSymbol === newCurrency.isoSymbol);

                        if (isEnrollmentCurrencyUnique) {
                            vm.currencySettings.currencies.push(newCurrency);
                        }
                        vm.enrollment.enrollmentCurrency = newCurrency.isoSymbol;
                    }
                }
                else if (vm.offeringPeriodsSvc.planSecurityCurrency) {
                    vm.enrollment.enrollmentCurrency = vm.offeringPeriodsSvc.planSecurityCurrency;
                }
                else {
                    vm.enrollment.enrollmentCurrency = vm.currencySettings.companyCurrency;
                }

             
            }
        }
        // options
        vm.enrollmentOptions = {};
        // init enrollment period options
        initEnrollmentOptions();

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

        vm.enrollmentPeriodChanged = function () {
            selectedPurchasePeriodId = null;
            var selectedEnrollmentPeriodId = vm.enrollment.enrollmentPeriodId;
            vm.offeringPeriodsSvc.selectedEnrollmentPeriodId = selectedEnrollmentPeriodId;
            for (var i = 0; i < vm.enrollmentOptions.enrollmentPeriodOptions.length; i++) {
                var cur = vm.enrollmentOptions.enrollmentPeriodOptions[i];
                if (selectedEnrollmentPeriodId === cur.id) {
                    vm.enrollment.enrollmentPeriodBeginDate = new Date(cur.beginDate);
                    vm.enrollment.enrollmentPeriodEndDate = new Date(cur.endDate);
                    break;
                }
            }
        }
        vm.changeEnrollmentCurrency = function (isoSymbol) {

            vm.payrollElection.enrollmentCurrency = isoSymbol;
        }
        vm.purchasePeriodChanged = function () {
            selectedPurchasePeriodId = vm.enrollment.purchasePeriodId;
            for (var i = 0; i < vm.enrollmentOptions.purchasePeriodOptions.length; i++) {
                var cur = vm.enrollmentOptions.purchasePeriodOptions[i];
                if (selectedPurchasePeriodId === cur.id) {
                    vm.enrollment.purchasePeriodBeginDate = new Date(cur.beginDate);
                    vm.enrollment.purchasePeriodEndDate = new Date(cur.endDate);
                    break;
                }
            }

            for (var i = 0; i < vm.enrollmentOptions.enrollmentPeriodOptions.length; i++) {
                var cur = vm.enrollmentOptions.enrollmentPeriodOptions[i];
                if (cur.endDate >= vm.enrollment.purchasePeriodBeginDate && cur.beginDate <= vm.enrollment.purchasePeriodBeginDate) {
                    vm.enrollment.enrollmentPeriodEndDate = new Date(cur.endDate);
                }
            }
        }


        if (isCreatingNew) {
            vm.payrollElection = initPayrollElection();
        } else {
            vm.payrollElection = payrollElection;
            vm.payrollElection.electionDate = new Date(vm.payrollElection.electionDate);
            vm.originalElectionDate = angular.copy(vm.payrollElection.electionDate);
        }
        var dataPromise = vm.offeringPeriodsSvc.getOfferingPeriodDetail(vm.offeringPeriodsSvc.selectedOfferingPeriodId);
        dataPromise.then(function (results) {
            vm.op = results.data;
            vm.op.beginDate = new Date(vm.op.beginDate);
            vm.op.endDate = new Date(vm.op.endDate);
        });
        vm.formatdatetime = function (value) {
            if (!value) { return ''; }
            var mydate = value;
            var dateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
            var formattedDate = moment(mydate).format(dateFormat);
            return formattedDate;
        }

        vm.formValidation = function () {
            var valid = true;
            var activeForm = $scope.midCycleElectionForm;
            var electionAmount = $scope.midCycleElectionForm.electionAmount;
            var electionDate = $scope.midCycleElectionForm.electionDate;
            if (vm.payrollElection.esppContributionStatus === "Election Changes" && vm.payrollElection.electionContributionMethod == "Percentage" &&
                vm.op.electionSettings.allowPercentBasedContributions) {
                if (vm.payrollElection.electionAmount > vm.op.electionSettings.maximumPercentBasedContribution ||
                    vm.payrollElection.electionAmount < vm.op.electionSettings.minimumPercentBasedContribution) {
                    var alert1 = {} as IAlert;
                    alert1.type = "danger";
                    alert1.message = "The election amount should be between " + vm.op.electionSettings.minimumPercentBasedContribution + "% and " + vm.op.electionSettings.maximumPercentBasedContribution + "%";
                    modalAlertService.addNewAlert(alert1);
                    validationService.setFieldDirty(electionAmount);
                    vm.payrollElection.electionAmount = null;
                    valid = false;
                }
            }
            if (vm.payrollElection.esppContributionStatus === "Election Changes" && vm.payrollElection.electionContributionMethod == "Dollar" && vm.op.electionSettings.allowAmountBasedContributions) {
                if (vm.payrollElection.electionAmount > vm.op.electionSettings.maximumAmountBasedContribution ||
                    vm.payrollElection.electionAmount < vm.op.electionSettings.minimumAmountBasedContribution) {
                    var alert2 = {} as IAlert;
                    alert2.type = "danger";
                    alert2.message = "The election amount should be between $" + vm.op.electionSettings.minimumAmountBasedContribution + " and $" + vm.op.electionSettings.maximumAmountBasedContribution;
                    modalAlertService.addNewAlert(alert2);
                    validationService.setFieldDirty(electionAmount);
                    vm.payrollElection.electionAmount = null;
                    valid = false;
                }
            }
            if ((vm.type === "enrollment") && (vm.payrollElection.electionDate < vm.enrollment.enrollmentPeriodBeginDate || vm.payrollElection.electionDate > vm.enrollment.enrollmentPeriodEndDate)) {
                var alert3 = {} as IAlert;
                alert3.type = "danger";
                alert3.message = "The election date should be between " + vm.formatdatetime(vm.enrollment.enrollmentPeriodBeginDate) + " - " + vm.formatdatetime(vm.enrollment.enrollmentPeriodEndDate);
                modalAlertService.addNewAlert(alert3);
                validationService.setFieldDirty(electionDate);
                vm.payrollElection.electionDate = null;
                valid = false;
            }

            var midcyclestartdate = new Date(vm.enrollment.purchasePeriodBeginDate);
            if (vm.enrollment.enrollmentPeriodEndDate > vm.enrollment.purchasePeriodBeginDate) {
                midcyclestartdate = new Date(vm.enrollment.enrollmentPeriodEndDate);
                midcyclestartdate.setDate(midcyclestartdate.getDate() + 1);
            }
            if ((vm.type === "midcycle") && (vm.payrollElection.electionDate < midcyclestartdate || vm.payrollElection.electionDate > vm.enrollment.purchasePeriodEndDate)) {
                var alert3 = {} as IAlert;
                alert3.type = "danger";
                alert3.message = "The election date should be between " + vm.formatdatetime(midcyclestartdate) + " - " + vm.formatdatetime(vm.enrollment.purchasePeriodEndDate);
                modalAlertService.addNewAlert(alert3);
                validationService.setFieldDirty(electionDate);
                vm.payrollElection.electionDate = null;
                valid = false;
            }
            return valid;
        }
        vm.save = function () {
            modalAlertService.clearAlerts();
            var alert = {} as IAlert;
            var activeForm = $scope.midCycleElectionForm;
            if (activeForm.$valid) {
                if (vm.formValidation()) {
                    // validation
                    vm.isLoadingModal = true;
                    vm.payrollElection.offeringPeriodId = vm.offeringPeriodsSvc.selectedOfferingPeriodId;
                    vm.payrollElection.enrollmentId = vm.offeringPeriodsSvc.selectedEnrollmentId;
                    vm.payrollElection.enrollmentPeriodId = vm.offeringPeriodsSvc.selectedEnrollmentPeriodId;
                    vm.payrollElection.purchasePeriodId = selectedPurchasePeriodId;
                    if (vm.payrollElection.electionContributionMethod == "Percentage")
                        vm.payrollElection.enrollmentCurrency = null;
                    // same api call for create and update
                    var promise;
                    if (isCreatingNew) {
                        promise = vm.offeringPeriodsSvc
                            .createMidCycleElection(vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                                vm.offeringPeriodsSvc.selectedEnrollmentId,
                                vm.payrollElection, vm.type,
                                true);
                    } else {
                        promise = vm.offeringPeriodsSvc.createMidCycleElection(
                            vm.offeringPeriodsSvc.selectedOfferingPeriodId,
                            vm.offeringPeriodsSvc.selectedEnrollmentId,
                            vm.payrollElection, vm.type,
                            vm.originalElectionDate.toLocaleDateString() !==
                            vm.payrollElection.electionDate.toLocaleDateString());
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
                } else {
                    validationService.setFormDirty($scope.midCycleElectionForm);
                }
            } else {
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See fields indicated below.";
                modalAlertService.clearAlerts();
                modalAlertService.addNewAlert(alert);
                validationService.setFormDirty($scope.midCycleElectionForm);
            }

        }

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }
        vm.checkSuspend = function () {
            if (vm.payrollElection.esppContributionStatus != "Election Changes") {
                vm.payrollElection.electionContributionMethod = vm.enrollment.electionType;
                vm.payrollElection.electionAmount = null;
                vm.payrollElection.enrollmentCurrency = null;
            }
            else {
                vm.payrollElection.enrollmentCurrency = vm.enrollment.enrollmentCurrency;
            }
        }
        function initPayrollElection() {
            return {
                enrollmentNumber: 0,
                equityHolderId: 0,
                electionDate: null,
                esppPlanId: 0,
                electionAmount: null,
                electionContributionMethod: "",
                electionTypes: [],
                electionSource: "",
                offeringPeriodId: 0,
                enrollmentId: 0,
                enrollmentPeriodID: 0,
                refundTransactionId: 0,
                electionStatus: "Election Changes",
                refundContribution: false,
                enrollmentCurrency: vm.enrollment.enrollmentCurrency

            }
        }

    }

})();