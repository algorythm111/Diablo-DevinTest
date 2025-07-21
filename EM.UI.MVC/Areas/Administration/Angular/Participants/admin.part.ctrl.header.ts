(function () {
    angular.module("admin.participants")
        .controller("adminParticipantHeaderController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "$scope", "uiAlertsService", "$confirm", "$window", "$sessionStorage", "$localStorage", "$state", "$uibModal", "$q", "participantGatewaySvc", "roleEnum", "customModalTemplateProvider"];
    function ctrlFn(participantSvc, $scope, uiAlertsService: uic.UiAlertsService, $confirm: IConfirmFactory, $window, $sessionStorage, $localStorage, $state, $uibModal: ng.ui.bootstrap.IModalService, $q: ng.IQService, participantGatewaySvc, roleEnum, customModalTemplateProvider) {
        var vm = this;
        //vm.isLoading = false;
        vm.isoCount = 0;
        vm.mobilityAddressList = [];
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.saveFormAsOf = new Date();
        uiAlertsService.clearAlerts();
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];
        vm.accessibleMenus = vm.localStorage["accessibleMenus"];

        vm.hideAction = false;
        vm.oldAttributes = [];
        //Hide the menus for ESPP PLan Admin role and ESPP accounting admin
        if (vm.localStorage.roleId === roleEnum.ESPP_Plan_Admin || vm.localStorage.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.hideAction = true;
        }
        vm.isGrantTransferEnabled = vm.localStorage.grantTransfersEnabled;
        vm.currentState = $state;
        // TODO: update this to use state params
        var pathArray = $window.location.pathname.split('/');
        var equityholderId = pathArray.pop();

        vm.freshlyCreated = false; // flag to control update message after a create

        vm.isNewParticipant = isNewParticipant(equityholderId);
        if (vm.isNewParticipant) {
            vm.participantService.isnewppt = true;
        }

        if (equityholderId === "Detail") {
            vm.participantService.loadDefaults();
        }
        else if (vm.participantService.equityholderId !== equityholderId) {
            $scope.partDataInitalizedPromise = vm.participantService.initializeData(equityholderId);
        }

        vm.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        //var deferredValue = $q.defer();
        if (equityholderId !== "Detail") {
            getActiveIsoCount();
            getMobilityAddressHistory();

        }

        //$q.all([promise1]).then(function () {
        //    vm.isLoading = false;
        //    deferredValue.resolve();
        //});
        function getMobilityAddressHistory() {
            return vm.participantGateway.getMobilityAddressHistory(equityholderId)
                .then(function (result) {
                    vm.mobilityAddressList = result.data;
                    return vm.mobilityAddressList; // Optionally return the data
                })
                .catch(function (err) {
                    vm.mobilityAddressList = [];
                    // Optionally handle/log the error
                    return vm.mobilityAddressList;
                });
        }
                /**
         * Validates a new mobility tax item to/from dates before the new item is added to the grid.
         * @param newFromDate The new 'From' date to validate.
         * @param newToDate The new 'To' date to validate.
         * @returns true if the to/from dates are good without overlapping the to/from dates already in the grid; otherwise, false.
         */
        vm.validateDate = function (newFromDate: Date, newToDate: Date): boolean {
            // Check if from date is before to date
            if (!newFromDate || !newToDate || moment(newFromDate).isSameOrAfter(newToDate)) {
                return false;
            }

            // Use the correct data source for the grid (adjust as needed)
            var gridData = vm.mobilityAddressList || [];

            for (var i = 0; i < gridData.length; i++) {
                var currentItem = gridData[i];
                // Check for overlap: newFromDate is between any existing from/to
                if (
                    moment(newFromDate).isSameOrAfter(currentItem.asOfDate) &&
                    moment(newFromDate).isSameOrBefore(currentItem.toDate)
                ) {
                    return false;
                }
                // Optionally, check if newToDate overlaps as well
                if (
                    moment(newToDate).isSameOrAfter(currentItem.asOfDate) &&
                    moment(newToDate).isSameOrBefore(currentItem.toDate)
                ) {
                    return false;
                }
                // Optionally, check if the new range fully covers an existing range
                if (
                    moment(newFromDate).isBefore(currentItem.asOfDate) &&
                    moment(newToDate).isAfter(currentItem.toDate)
                ) {
                    return false;
                }
            }

            return true;
        };


        function getActiveIsoCount() {
            vm.participantGateway.getActiveIsoCount(equityholderId)
                .then(function (result) {
                    vm.isoCount = result.data;
                }).catch(function (err) {
                    console.log(err);
                    vm.isoCount = 0;
                });
        }

        vm.storage = $sessionStorage;
        vm.shouldExitAfterOperation = false;

        vm.persistParticipant = function (shouldExit) {
            // clear errors
            uiAlertsService.clearAlerts();

            // check validation            
            var isValid = vm.participantService.validationContext.isValid();
            if ( vm.participantService.equityHolder.mobilityAddress.asOfDate &&
                !vm.validateDate(vm.participantService.equityHolder.mobilityAddress.asOfDate, vm.participantService.equityHolder.mobilityAddress.toDate)) {
                uiAlertsService.addDanger(
                    "The effective dates entered overlap with one or more tax item's effective dates already on the list."
                );
                if (vm.validationService && vm.newTaxItemForm) {
                    vm.validationService.setFormDirty(vm.newTaxItemForm);
                }
                return;
            }
            if (isValid) {

                if (vm.participantService.equityHolderAttributes) {
                    const filteredAttributes = validateEquityHolderAttributeValues();
                    vm.participantService.equityHolder.equityHolderAttributes = filteredAttributes.map(pa => {
                        return {
                            attributeId: pa.attributeId,
                            value: pa.value,
                            asOfDate: pa.asOfDate === "" ? null : pa.asOfDate
                        };
                    });
                }

                if (vm.isNewParticipant) {
                    vm.participantService.equityHolder.residentialAddress.addressType = 'residential';
                    vm.participantService.equityHolder.businessAddress.addressType = 'work';
                    vm.participantService.validationContext.persistTabErrors = false;
                    vm.shouldExitAfterOperation = shouldExit;
                    uiAlertsService.addInfo("Saving...");

                    vm.createParticipant();

                } else {
                    // validate all as of date fields when update. They cannot be earlier than hire date.
                    var fieldTitles = [];
                    var isAllAsOfDatesValid = isValidAsOfDates(vm.participantService.equityHolder, fieldTitles);
                    if (isAllAsOfDatesValid) {
                        showTerminationAlerts().then(() => {
                            showEmploymentChangeAlert().then(() => {
                                vm.participantService.equityHolder.residentialAddress.addressType = 'residential';
                                vm.participantService.equityHolder.businessAddress.addressType = 'work';
                                vm.participantService.validationContext.persistTabErrors = false;
                                vm.shouldExitAfterOperation = shouldExit;
                                uiAlertsService.addInfo("Saving...");

                                vm.updateParticipant();
                                vm.participantService.applyRetirementDatetoAllGrants = false;
                                vm.participantService.applyTaxRetirementDatetoAllGrants = false;
                            });
                        });
                    } else {

                        vm.participantService.validationContext.persistTabErrors = true;
                        // as of date field erros. Note fieldTitles are not empty because it was set to true first. If it is false, there is at least one element in the array.
                        var errorMessage = fieldTitles.length > 1 ? "The as of dates of " : "The as of date of ";
                        for (var i = 0, m = fieldTitles.length; i < m; i++) {
                            if (i === m - 1) { // for the case where there is only one, and for the last concatenation
                                errorMessage += fieldTitles[i];
                            } else {
                                errorMessage += fieldTitles[i] + ", ";
                            }
                        }
                        var hireDateFormatted = (vm.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf.getMonth() + 1) +
                            '/' +
                            vm.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf.getDate() +
                            '/' +
                            vm.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf.getFullYear();
                        errorMessage += " cannot be earlier than the effective date " + hireDateFormatted + ".";
                        uiAlertsService.addDanger(errorMessage);
                        $scope.$broadcast("manualValidation", true);
                    }
                }

            } else {
                vm.participantService.validationContext.persistTabErrors = true;
                uiAlertsService.addDanger("There are missing fields required for save. See the tabs and fields indicated below.");
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.updateParticipant = function () {
            vm.participantService.isInitialized.initialized = false;

            var combinedParticipant = {} as any;
            combinedParticipant = vm.participantService.equityHolder;

            if ($localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor) {
                var longSharesDataDto = {
                    "prohibitEsppLongShares": combinedParticipant.prohibitEsppLongShares,
                    "prohibitOptionLongShares": combinedParticipant.prohibitOptionLongShares,
                    "prohibitRsLongShares": combinedParticipant.prohibitRsLongShares
                };
                combinedParticipant.participantAdvisor.accActivationSetting = combinedParticipant.accActivationSetting;
                var promise = vm.participantService.saveBrokerageInformation(combinedParticipant.participantAdvisor)
                promise.then(function result(resp: ISaveResult) {
                    if (!resp.successful) {
                        uiAlertsService.createErrorAlert(resp.errors[0]);
                        return;
                    }

                    if (resp.successfulWithWarnings) {
                        uiAlertsService.createWarningAlerts(resp.warnings);
                    }

                    if (resp.successful) {
                        setOldEquityHolderAttributes();
                    }

                    var saveLongShares = vm.participantService.saveLongSharesInformation(longSharesDataDto);
                    saveLongShares.then(function (reponse) {
                        if (!reponse.successful) {
                            uiAlertsService.createErrorAlert(reponse.errors[0]);
                            return;
                        }

                        if (useTotango) {
                            totango.track("Update Participant", totangoModules.participant);
                            if (vm.participantService.equityHolder.participantAdvisor.id === 0) {
                                totango.track("Processing New Brokerage Information", totangoModules.participant)
                            }
                            else {
                                totango.track("Processing Update Brokerage Information", totangoModules.participant)
                            }
                        }

                        if (vm.shouldExitAfterOperation) {
                            if (hasNoId()) {
                                window.location.href = './Index';
                            } else {
                                window.location.href = '../Index';
                            }
                        }
                        if (vm.participantService.equityHolder.participantAdvisor.id == 0) {
                            vm.participantService.equityHolder.participantAdvisor.id = resp.createdIds[0];
                        }
                        uiAlertsService.addSuccess("Update successful");
                    });
                });
            }
            else {
                if (combinedParticipant.equityHolderCompanyInfo.isOver10PercentOwner) {
                    combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 10.5;
                } else {
                    combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 0;
                }
                //combinedParticipant.equityHolderCompanyInfo.taxEntityID = matchTaxEntityId(combinedParticipant.equityHolderCompanyInfo.taxEntityID);

                var promise = vm.participantService.updateParticipant(combinedParticipant);
                promise.then(function result(resp: SaveEquityHolderResult) {
                    if (!resp.successful) {
                        uiAlertsService.createErrorAlert(resp.errors[0]);
                        return;
                    }
                    if (resp.successfulWithWarnings) {
                        uiAlertsService.createWarningAlerts(resp.warnings);
                    }
                    if (resp.successful) {
                        setOldEquityHolderAttributes();
                    }

                    // totango tacking
                    if (useTotango) {
                        totango.track("Update Participant", totangoModules.participant);
                        if (vm.participantService.equityHolder.equityHolderCompanyInfo.status &&
                            vm.participantService.equityHolder.equityHolderCompanyInfo.status.toUpperCase() === "TERMINATED" &&
                            vm.participantService.participantLoadedStatus.toUpperCase() === "ACTIVE") {
                            totango.track("Processing Termination", totangoModules.participant);
                        }
                    }

                    if (vm.shouldExitAfterOperation) {
                        if (hasNoId()) {
                            window.location.href = './Index';
                        } else {
                            window.location.href = '../Index';
                        }
                    }
                    uiAlertsService.addSuccess("Update successful");

                    // the code below could be replaced by querying the participant data after saving
                    var latestEquityHolderCompanyInfo = vm.participantService.equityHolder.equityHolderCompanyInfo;
                    if (latestEquityHolderCompanyInfo.status === "Active") {
                        vm.participantService.statusReportButtonLabel = "TERMINATION PREVIEW";
                    } else {
                        vm.participantService.statusReportButtonLabel = "CLOSING STATEMENT";
                    }

                    vm.participantService.latestStatus = latestEquityHolderCompanyInfo.status;
                    vm.participantService.latestStatusAsOf = new Date(latestEquityHolderCompanyInfo.statusAsOf);

                    // This takes care of the case that the participant was never terminated and now is terminated. The statusAsOf field should never be disabled.
                    if (latestEquityHolderCompanyInfo.status === "Terminated") {
                        vm.participantService.neverBeTerminated = false;
                        vm.participantService.hasTerminated = true;
                    }
                    vm.participantService.isEmployee = vm.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Employee";

                    if (Array.isArray(resp.beneficiaries)) {
                        const beneficiaries = vm.participantService.equityHolder.beneficiaries as EquityHolderBeneficiary[];
                        resp.beneficiaries.forEach(tuple => {
                            for (let i = 0, len = beneficiaries.length; i < len; i++) {
                                if (beneficiaries[i].lookup.id === tuple.item1 && tuple.item1 > 0 && beneficiaries[i].contact) {
                                    beneficiaries[i].contact.id = tuple.item2;
                                }
                            }
                        });
                    }
                });
            }

            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                //vm.participantService.isInitialized.initialized = true;
                vm.participantService.reloadAndReinitializeData();
            });
        }

        const setOldEquityHolderAttributes = () => {

            vm.oldAttributes = vm.participantService.oldEquityHolderAttributes;

            const previousAttributes = vm.participantService.equityHolder.equityHolderAttributes;

            if (previousAttributes && previousAttributes !== vm.oldAttributes) {
                previousAttributes.forEach(item => {
                    vm.oldAttributes = updatedEquityHolder(item, vm.oldAttributes);
                });
            }
        }

        const updatedEquityHolder = (item, oldAttributes) => {
            oldAttributes.map(pa => {
                if (pa.attributeId === item.attributeId) {
                    pa.value = item.value;
                    pa.asOfDate = item.asOfDate;
                }
            });
            return oldAttributes;
        }

        vm.createParticipant = function () {
            vm.participantService.isInitialized.initialized = false;

            var combinedParticipant = {} as any;
            combinedParticipant = vm.participantService.equityHolder;
            if (combinedParticipant.equityHolderCompanyInfo.isOver10PercentOwner) {
                combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 10.5;
            } else {
                combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 0;
            }
            //combinedParticipant.equityHolderCompanyInfo.taxEntityID = matchTaxEntityId(combinedParticipant.equityHolderCompanyInfo.taxEntityID);
            combinedParticipant.equityHolderCompanyInfo.statusAsOf = combinedParticipant.equityHolderCompanyInfo.hireDate;


            var promise = vm.participantService.createParticipant(combinedParticipant);
            promise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                // totango tacking
                if (useTotango) {
                    totango.track("Add Participant", totangoModules.participant);
                }


                if (vm.shouldExitAfterOperation) {
                    window.location.href = './Index';
                }

                let message = "";
                if (vm.freshlyCreated) {
                    message = "Update successful";
                } else {
                    message = "Participant created successfully";
                    if (resp.createdIds !== 'undefined' && resp.createdIds[0] !== 'undefined' && !isNaN(resp.createdIds[0]))
                        window.location.href = '/em/Administration/Participants/Detail/' + resp.createdIds[0];
                }

                vm.participantService.equityHolderId = resp.createdEquityHolderId;
                vm.participantService.equityHolder.id = resp.createdEquityHolderId;
                vm.participantService.equityHolder.displayName = vm.participantService.equityHolder.lastName + ', ' + vm.participantService.equityHolder.firstName;
                vm.freshlyCreated = true;
                vm.isNewParticipant = false;
                vm.participantService.isnewppt = false;

                uiAlertsService.addSuccess(message);


            });
            promise.catch(function (err) {
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
                vm.participantService.isInitialized.initialized = true;

            });
        }

        const showEmploymentChangeAlert = function () {
            if (vm.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Non-Employee" && vm.participantService.isEmployee && vm.isoCount > 0) {
                const uibModalInsance = $uibModal.open({
                    templateUrl: "/em/Areas/Administration/Angular/Participants/admin.part.modal.employmentRelationConfirm.html",
                    controller: "employmentRelationConfirmController",
                    controllerAs: "ctrl",
                    size: "sm"
                });
                return uibModalInsance.result;
            } else {
                return $q.resolve();
            }
        }

        const showTerminationAlerts = () => {
            const equityHolder = vm.participantService.equityHolder as admin.participants.IEquityHolder;

            if (vm.participantService.latestStatus !== 'Terminated' && equityHolder.equityHolderCompanyInfo.status === 'Terminated') {
                // we're terminating them...
                return $uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Participants/admin.part.modal.terminationNotice.html',
                    controller: 'terminationNoticeController',
                    controllerAs: 'ctrl',
                    size: 'md',
                    resolve: {
                        showTermOverrideCheckbox: () => equityHolder.equityHolderCompanyInfo.terminationTypeId > 459,
                        showTransferNotification: () => vm.isGrantTransferEnabled,
                    }
                }).result.then((applyTerminationOverrides: boolean) => {
                    if (applyTerminationOverrides) {
                        return $uibModal.open({
                            templateUrl: '/em/Areas/Administration/Angular/Participants/admin.part.modal.termOverride.html',
                            controller: 'participantTermOverrideController',
                            controllerAs: 'ctrl',
                            backdrop: 'static',
                            keyboard: false,
                            size: 'ppt-term-override',
                            resolve: {
                                equityHolder: () => equityHolder,
                            },
                        }).result.then((data: admin.participants.ITerminationOverrideItem[]) => {
                            equityHolder.terminationOverrides = data;
                            return $q.resolve();
                        });
                    } else {
                        // delete Termination Overrides as the user selected not to apply them
                        delete equityHolder.terminationOverrides;
                        return $q.resolve();
                    }
                });
            } else {
                // delete Termination Overrides as we're not terminating
                delete equityHolder.terminationOverrides;
                return $q.resolve();
            }
        };

        vm.exit = function () {

            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }
        }

        vm.viewGrants = function () {
            vm.storage["participant_ids"] = [equityholderId];
            window.location.href = "/em/Administration/Grants/Index";
        }

        vm.viewTransactions = function () {
            vm.storage["participant_ids"] = [equityholderId];
            window.location.href = "/em/Administration/Transactions/Index";
        }

        vm.actionList = [
            {
                displayName: "Save",
                action: () => vm.persistParticipant(false),
                safeForReadOnly: false,
                disabled: () => !vm.participantService.isInitialized.initialized,
            },
            {
                displayName: "Save & Exit",
                action: () => vm.persistParticipant(true),
                safeForReadOnly: false,
                disabled: () => !vm.participantService.isInitialized.initialized,
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            },
            {
                displayName: "View Grants",
                action: vm.viewGrants,
                disabled: isNaN(equityholderId),
                hide: vm.hideAction
            },
            {
                displayName: "View Transactions",
                action: vm.viewTransactions,
                disabled: isNaN(equityholderId),
                hide: vm.hideAction
            }
        ] as uic.types.ICallbackAction[];

        function isValidAsOfDates(equityHolder, fieldTitles) {

            var isValidAsOfDate = true;
            var equityHolderHolderInfo = equityHolder.equityHolderInfo;
            var equityHolderCompanyInfo = equityHolder.equityHolderCompanyInfo;

            equityHolderCompanyInfo.earliestHireStatusAsOf.setHours(0, 0, 0, 0);
            var earliestHireStatusTime = equityHolderCompanyInfo.earliestHireStatusAsOf.getTime();

            // for profile tab
            if (!vm.participantService.isComponentMasked('f_COMPENSATION SOURCE')) {
                var compensationSourceAsOf = equityHolderHolderInfo.compensationSourceAsOf;
                if (compensationSourceAsOf) {
                    compensationSourceAsOf.setHours(0, 0, 0, 0);
                    if (compensationSourceAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Compensation Source");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_CITIZENSHIP')) {
                var citizenshipAsOf = equityHolderHolderInfo.citizenshipAsOf;
                if (citizenshipAsOf) {
                    citizenshipAsOf.setHours(0, 0, 0, 0);
                    if (citizenshipAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Citizenship");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_EXERCISE TAX TREATMENT')) {
                var exerciseTaxTreatmentAsOf = equityHolderHolderInfo.exerciseTaxTreatmentAsOf;
                if (exerciseTaxTreatmentAsOf) {
                    exerciseTaxTreatmentAsOf.setHours(0, 0, 0, 0);
                    if (exerciseTaxTreatmentAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Exercise Tax Treatment");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_HOME COUNTRY')) {
                var homeCountryAsOf = equityHolderHolderInfo.homeCountryAsOf;
                if (homeCountryAsOf) {
                    homeCountryAsOf.setHours(0, 0, 0, 0);
                    if (homeCountryAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Home Country");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (vm.participantService.isComponentMasked('f_HOST COUNTRY')) {
                var hostCountryAsOf = equityHolderHolderInfo.hostCountryAsOf;
                if (hostCountryAsOf) {
                    hostCountryAsOf.setHours(0, 0, 0, 0);
                    if (hostCountryAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Host Country");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_EXPATRIATE TAX STATUS')) {
                var expatriateTaxStatusAsOf = equityHolderHolderInfo.expatriateTaxStatusAsOf;
                if (expatriateTaxStatusAsOf) {
                    expatriateTaxStatusAsOf.setHours(0, 0, 0, 0);
                    if (expatriateTaxStatusAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Expatriate Tax Status");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_ANNUAL SALARY')) {
                var annualSalaryAsOf = equityHolderHolderInfo.annualSalaryAsOf;
                if (annualSalaryAsOf) {
                    annualSalaryAsOf.setHours(0, 0, 0, 0);
                    if (annualSalaryAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Annual Salary");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_STATUS')) {
                var statusAsOf = equityHolderCompanyInfo.statusAsOf;
                statusAsOf.setHours(0, 0, 0, 0);
                if (statusAsOf.getTime() < earliestHireStatusTime) {
                    if (!(vm.participantService.equityHolder.equityHolderCompanyInfo.status === 'Active' && vm.participantService.neverBeTerminated)) {
                        fieldTitles.push("Status");
                        isValidAsOfDate = false;
                    }
                }
            }

            if (!vm.participantService.isComponentMasked('f_RELATIONSHIP')) {
                var relationshipAsOf = equityHolderHolderInfo.relationshipAsOf;
                if (relationshipAsOf) {
                    relationshipAsOf.setHours(0, 0, 0, 0);
                    if (relationshipAsOf.getTime() < earliestHireStatusTime) {
                        fieldTitles.push("Relationship");
                        isValidAsOfDate = false;
                    }
                }
            }

            // for employment tab
            if (vm.participantService.isComponentMasked('g_Employment')) { return isValidAsOfDate; }

            var isBlackoutInsiderAsOf = equityHolderCompanyInfo.isBlackoutInsiderAsOf;
            if (isBlackoutInsiderAsOf) {
                isBlackoutInsiderAsOf.setHours(0, 0, 0, 0);
                if (isBlackoutInsiderAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Blackout Insider");
                    isValidAsOfDate = false;
                }
            }

            var isSection16InsiderAsOf = equityHolderCompanyInfo.isSection16InsiderAsOf;
            if (isSection16InsiderAsOf) {
                isSection16InsiderAsOf.setHours(0, 0, 0, 0);
                if (isSection16InsiderAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Section 16 Insider");
                    isValidAsOfDate = false;
                }
            }

            var isOver10PercentOwnerAsOf = equityHolderCompanyInfo.isOver10PercentOwnerAsOf;
            if (isOver10PercentOwnerAsOf) {
                isOver10PercentOwnerAsOf.setHours(0, 0, 0, 0);
                if (isOver10PercentOwnerAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Over 10% Shareholder");
                    isValidAsOfDate = false;
                }
            }

            var isOfficerAsOf = equityHolderCompanyInfo.isOfficerAsOf;
            if (isOfficerAsOf) {
                isOfficerAsOf.setHours(0, 0, 0, 0);
                if (isOfficerAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Officer");
                    isValidAsOfDate = false;
                }
            }

            var isNamedExecutiveAsOf = equityHolderCompanyInfo.isNamedExecutiveAsOf;
            if (isNamedExecutiveAsOf) {
                isNamedExecutiveAsOf.setHours(0, 0, 0, 0);
                if (isNamedExecutiveAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Named Executive");
                    isValidAsOfDate = false;
                }
            }

            var isDirectorAsOf = equityHolderCompanyInfo.equityHolderCompanyInfo;
            if (isDirectorAsOf) {
                isDirectorAsOf.setHours(0, 0, 0, 0);
                if (isDirectorAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Director");
                    isValidAsOfDate = false;
                }
            }

            var titleAsOf = equityHolderCompanyInfo.titleAsOf;
            if (titleAsOf) {
                titleAsOf.setHours(0, 0, 0, 0);
                if (titleAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Title");
                    isValidAsOfDate = false;
                }
            }

            var departmentAsOf = equityHolderCompanyInfo.departmentAsOf;
            if (departmentAsOf) {
                departmentAsOf.setHours(0, 0, 0, 0);
                if (departmentAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Department");
                    isValidAsOfDate = false;
                }
            }

            var branchAsOf = equityHolderCompanyInfo.branchAsOf;
            if (branchAsOf) {
                branchAsOf.setHours(0, 0, 0, 0);
                if (branchAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Branch/Location");
                    isValidAsOfDate = false;
                }
            }

            var sectionAsOf = equityHolderCompanyInfo.sectionAsOf;
            if (sectionAsOf) {
                sectionAsOf.setHours(0, 0, 0, 0);
                if (sectionAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Section");
                    isValidAsOfDate = false;
                }
            }

            var subsidiaryAsOf = equityHolderCompanyInfo.subsidiaryAsOf;
            if (subsidiaryAsOf) {
                subsidiaryAsOf.setHours(0, 0, 0, 0);
                if (subsidiaryAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Subsidiary");
                    isValidAsOfDate = false;
                }
            }

            var taxEntityIDAsOf = equityHolderCompanyInfo.taxEntityIDAsOf;
            if (taxEntityIDAsOf) {
                taxEntityIDAsOf.setHours(0, 0, 0, 0);
                if (taxEntityIDAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Tax Entity Code");
                    isValidAsOfDate = false;
                }
            }

            var experienceGroupAsOf = equityHolderCompanyInfo.experienceGroupAsOf;
            if (experienceGroupAsOf) {
                experienceGroupAsOf.setHours(0, 0, 0, 0);
                if (experienceGroupAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Experience Group");
                    isValidAsOfDate = false;
                }
            }

            return isValidAsOfDate;
        }

        function isNewParticipant(equityholderId) {
            if (isNaN(equityholderId)) {
                return true;
            } else if (equityholderId > 0) {
                return false;
            }
            return true;
        }

        function hasNoId() {
            var currentPathArray = window.location.pathname.split('/');
            var pathId = Number(currentPathArray.pop());
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }

        function matchTaxEntityId(taxEntityCode) {
            var matchedId = 0;
            vm.participantService.options.taxEntities.forEach(function (tax) {
                if (tax.value === taxEntityCode) {
                    matchedId = tax.id;
                }
            });

            return matchedId;
        }

        const validateAttribute = (newAttr) => {

            if (!vm.oldAttributes.length) {
                vm.oldAttributes = vm.participantService.oldEquityHolderAttributes;
            }

            const oldAttr = vm.oldAttributes.find(oldAttr => oldAttr.attributeId === newAttr.attributeId);

            if (((newAttr?.asOfDate == null && newAttr.value === undefined) || newAttr?.value?.trim() === "")
                && (oldAttr?.value === undefined || oldAttr.value.trim() === "")) {
                return false;
            }

            return true;
        };

        const validateEquityHolderAttributeValues = () => {

            const newAttributes = vm.participantService.equityHolderAttributes.filter(pa => pa.isDirty);

            const filteredAttributes = newAttributes.filter(newAttr => {

                return validateAttribute(newAttr);

            });

            return filteredAttributes;
        }
    }
})();