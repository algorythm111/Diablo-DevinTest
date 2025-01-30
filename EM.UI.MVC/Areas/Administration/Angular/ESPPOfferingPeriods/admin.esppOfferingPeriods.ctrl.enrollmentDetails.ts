(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPEnrollmentDetailsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$state", "$q", "$uibModal", "$confirm", "uiAlertsService", "$scope", "$anchorScroll", "$localStorage"];

    function ctrlFn(adminEsppOfferingPeriodsService, $state, $q, $uibModal, $confirm, uiAlertsService, $scope, $anchorScroll, $localStorage: LocalStorageService) {

        var vm = this;
        $anchorScroll(); //move the scroll to the top
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.offeringPeriodsSvc.selectedEnrollmentId = $state.params.id;
        vm.selectedRows = [];
        vm.spinner = { active: true };
        vm.profileSection = { open: true };
        vm.electionSection = { open: true };
        vm.toggleAllText = "Collapse All";

        const userLocalProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;
        const allowMultiCurrency: boolean = userLocalProfile?.companyCurrencySettings?.allowMultiCurrency;

        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        vm.isComponentMasked = function (key: string) {
            return this.maskingRestrictions.includes(key);
        }
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.profileSection.open = vm.electionSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.profileSection.open = vm.electionSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        vm.enrollment = {};

        vm.enrollmentActionList = [
            {
                displayName: "SAVE",
                action: save,
                safeForReadOnly: false
            }
        ];
        vm.enrollmentDisabledBtnClass = '';
        vm.actionList = [
            {
                displayName: "MODIFY ENROLLMENT",
                action: modifyEnrollment,
                safeForReadOnly: false
            },
            {
                displayName: "NEW MID-CYCLE ELECTION",
                action: newMidCycleElection,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE SELECTED",
                action: deleteSelected,
                safeForReadOnly: false
            }
        ];

        vm.columnDefs = [
            { field: "electionDate", displayName: "ELECTION DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date", cellClass: "grid-align-center" },
            { field: "electionType", displayName: "ELECTION TYPE", visible: true },
            {
                field: "electionSource", displayName: "ELECTION SOURCE", visible: true, cellClass: "grid-align-center"
            },
            {
                field: "payrollDeduction", displayName: "PAYROLL DEDUCTION", visible: true, cellClass: "grid-align-center", cellFilter: 'customCurrency | suffix:(row.entity.enrollmentCurrency || entity.enrollmentCurrency)', filterCellFiltered: true
            },
            { field: "refundAmount", displayName: "REFUND AMOUNT", visible: true, cellClass: "grid-align-center", cellFilter: 'customCurrency | suffix:(row.entity.enrollmentCurrency || entity.enrollmentCurrency)', filterCellFiltered: true },
            { field: "enrollmentCurrency", displayName: "ELECTION CURRENCY", visible: false },// for export
            { field: "enrollmentNumber", displayName: "ENROLLMENT PERIOD NUMBER", visible: true, cellClass: "grid-align-center" },
            { field: "purchasePeriodNumber", displayName: "PURCHASE PERIOD NUMBER", visible: true, cellClass: "grid-align-center" },
            { field: "enrollmentType", displayName: "ENROLLMENT TYPE", visible: true, cellClass: "grid-align-center" },
            { field: "lastModDateTime", displayName: "MODIFIED DATE", visible: false, cellClass: "grid-align-center" }
        ];

        // When multi-currency is off, take out related columns.
        if (!allowMultiCurrency) {
            const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
            const index = columnDefs.findIndex(x => x.field === 'enrollmentCurrency');
            if (index >= 0) columnDefs.splice(index, 1);
        }

        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var deferredValue = $q.defer();
            if (angular.isUndefined(filters) || filters === null) {
                filters = {}
            }

            var promise = vm.offeringPeriodsSvc.getEnrollments(vm.offeringPeriodsSvc.selectedOfferingPeriodId, pageSize, pageNum, filters, sort, vm.offeringPeriodsSvc.selectedEnrollmentId);
            promise.then(function (result) {

                // now extract the election array from the enrollment
                // and replace result.data (enrollment array) with election array, and modify total
                if (result.data && result.data.length > 0) {
                    // set this for the data in the enrollment profile
                    vm.enrollment = angular.copy(result.data[0]);
                    vm.offeringPeriodsSvc.selectedEnrollmentPeriodId = vm.enrollment.enrollmentPeriodId;
                    vm.enrollment.asOfDate = new Date(vm.enrollment.asOfDate);

                    if (angular.isDefined(vm.enrollment.withdrawDate) && (vm.enrollment.withdrawDate != "1/1/0001")) {
                        vm.actionList.forEach(function (action) {
                            if (action.displayName === "NEW MID-CYCLE ELECTION" || action.displayName === "MODIFY ENROLLMENT") {
                                action.disabled = true;
                            }
                        });

                    }

                    vm.enrollment.election = result.data[0].initialElection;

                    var enrollmentCurrency = result.data[0].enrollmentCurrency;
                    if (vm.offeringPeriodsSvc.getIsMulticurrencyEnabled()) {
                        vm.enrollment.enrollmentCurrency = enrollmentCurrency;
                        // removing the dollar sign as we have the currency suffix with multi-currency enabled
                        vm.enrollment.election = vm.enrollment.election.replace(/\$/g, '');
                        if (vm.enrollment.election === '') {
                            vm.enrollment.election = 0;
                        }
                    }
                    var elections = result.data[0].payrollElections;
                    var firstElection = elections.length > 0 ? elections[0] : null;
                    vm.enrollment.electionDate = firstElection && firstElection.electionDate ? new Date(firstElection.electionDate) : null;
                    var status = vm.enrollment.status;
                    var midcycleElections = [];
                    var enrollmentEndDate = new Date(vm.enrollment.enrollmentPeriodEndDate);
                    var withdrawDate = new Date(vm.enrollment.withdrawDate);

                    var firstelectionstatus = "";
                    if (firstElection && firstElection.electionTypes) {
                        firstElection.electionTypes.forEach(function (electiontype) {
                            firstelectionstatus += electiontype + ", ";
                        });
                        firstelectionstatus = firstelectionstatus.slice(0, -2);
                    }
                    if (firstelectionstatus != "Payroll Change")
                        status = firstelectionstatus.replace("Payroll Change, ", "");
                    else
                        status = vm.enrollment.status;

                    elections.forEach(function (election) {
                        var electiondate = new Date(election.electionDate);
                        election.electionType = "";
                        election.electionTypes.forEach(function (electionType) {
                            election.electionType += electionType + ", ";
                        });
                        election.electionType = election.electionType.slice(0, -2);
                        if (election.electionType != "Payroll Change") {
                            if (vm.enrollment.withdrawDate == '1/1/0001' || (vm.enrollment.withdrawDate != '1/1/0001' && electiondate <= withdrawDate)) {
                                status = election.electionType.replace("Payroll Change, ", "");
                            }
                        }
                        else {
                            if (vm.enrollment.withdrawDate == '1/1/0001' || (vm.enrollment.withdrawDate != '1/1/0001' && electiondate <= withdrawDate)) {
                                status = vm.enrollment.status;
                            }
                        }

                        var amount = "";
                        if (election.electionAmount != null) {
                            if (election.electionContributionMethod === "Dollar") {
                                amount = election.electionAmount;
                                if (!allowMultiCurrency) {
                                    amount = "$" + election.electionAmount;
                                }
                            } else if (election.electionContributionMethod === "Percentage") {
                                amount = election.electionAmount + "%";
                            }

                            if (election.electionType.indexOf("Payroll Change") >= 0) {
                                election.payrollDeduction = amount;
                            }
                        }
                        if (election.refundAmount != null) {
                            if (!allowMultiCurrency) {
                                election.refundAmount = "$" + election.refundAmount;
                            }
                            election.payrollDeduction = null;
                        }

                        midcycleElections.push(election);
                    });

                    // set this for list page

                    result.data = midcycleElections;
                    result.totalResults = midcycleElections.length;
                    vm.enrollment.status = status;
                } else {
                    result.data = [];
                    result.totalResults = 0;
                }

                result.data.forEach(function (election) {
                    if (!election.canDelete) { election.isCheckboxRemoved = true; }
                });

                deferredValue.resolve(result);

            }).catch(function (error) {
                if (error.status == 401) {
                    $state.go("Enrollment");
                }
            });
            return deferredValue.promise;
        }


        function save() {

            vm.offeringPeriodsSvc.isLoading = true;
            var promise = vm.offeringPeriodsSvc.saveEnrollmentResidualHandling(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.enrollment);
            promise.then(function (result) {
                uiAlertsService.createSavedAlert();
            });
            promise.catch(function (errors) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(errors);
            });
            promise.finally(function () {
                vm.offeringPeriodsSvc.isLoading = false;
            });

        }
        function newMidCycleElection(rowEntity) {
            uiAlertsService.clearAlerts();
            var isCreatingNew = !angular.isDefined(rowEntity);

            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.modal.midCycleElectionDetails.html",
                controller: "adminEOPMidCycleElectionDetailsController",
                controllerAs: "ctrl",
                size: "enrollment-period",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    payrollElection: function () {
                        return angular.copy(rowEntity);
                    },
                    isCreatingNew: function () {
                        return isCreatingNew;
                    },
                    enrollment: function () {
                        return vm.enrollment;
                    },
                    type: function () {
                        return "midcycle";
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

        function modifyEnrollment() {
            uiAlertsService.clearAlerts();
            var isCreatingNew = true;

            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.modal.midCycleElectionDetails.html",
                controller: "adminEOPMidCycleElectionDetailsController",
                controllerAs: "ctrl",
                size: "enrollment-period",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    payrollElection: function () {
                        return null;
                    },
                    isCreatingNew: function () {
                        return isCreatingNew;
                    },
                    enrollment: function () {
                        return vm.enrollment;
                    },
                    type: function () {
                        return "enrollment";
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
            $confirm({ text: "Selected election(s) will be deleted. This cannot be reversed." },
                { size: "sm" })
                .then(function () {
                    uiAlertsService.clearAlerts();
                    vm.spinner.active = true;

                    var alert = {
                        type: 'info',
                        message: 'Deleting ' + vm.selectedRows.length + ' election(s)...'
                    }
                    uiAlertsService.addNewAlert(alert);
                    var promises = [];
                    vm.selectedRows.forEach(function (election) {
                        var enrollType;
                        if (election.enrollmentType === "Enrollment period change") {
                            enrollType = "E";
                        }
                        else {
                            enrollType = "M";
                        }
                        promises.push(adminEsppOfferingPeriodsService.deleteMidCycleElection(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedEnrollmentId, election.electionDate, enrollType));
                    });

                    $q.all(promises)
                        .then(function (results) {
                            var successfulCount = 0;

                            results.forEach(function (result) {
                                if (result.successful) successfulCount++;
                            });

                            if (successfulCount === vm.selectedRows.length) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + successfulCount + ' election(s).';
                            } else {
                                alert.type = 'success';
                                alert.message = 'Unable to delete all the selected election(s).';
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


        $scope.$watch(function () {
            return vm.selectedRows;
        },
            function (newVal, oldVal) {
                vm.actionList.forEach(function (action) {
                    if (action.displayName === "DELETE SELECTED") {
                        action.disabled = newVal.length === 0;
                    }
                });
            });


    }

})();