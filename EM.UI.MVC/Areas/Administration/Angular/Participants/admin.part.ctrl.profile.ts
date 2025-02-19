(function () {
    angular.module("admin.participants")
        .controller("adminParticipantProfileController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "$window", "validationService", "$location", "$uibModal", "$log", "pptChangeTrackerSvc", "$localStorage", "$timeout", "roleEnum", "uiAlertsService", "$q", "$sessionStorage", "$confirm"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, $window, validationService, $location, $uibModal: ng.ui.bootstrap.IModalService, $log, pptChangeTrackerSvc, $localStorage, $timeout, roleEnum, uiAlertsService, $q, $sessionStorage, $confirm) {
        var vm = this;
        vm.valSvc = validationService;
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.participantService.validationContext.activeForm = 'Profile';
        vm.ctSvc = pptChangeTrackerSvc;
        vm.taxIdVisible = false;
        vm.applyRetirementDatetoAllGrants = false;
        vm.applyTaxRetirementDatetoAllGrants = false;
        vm.participantValueMaxLength = 100;
        vm.latestTaxIdBuffer = "";
        vm.latestEqhCodeBuffer = "";
        vm.participantAttributeSection = { open: false };
        vm.eqhCodeBuffer = "";
        vm.taxIdBuffer = "";
        vm.particiantInfoDisabled = false; // this is to disable all the regular fields for the participant info
        var pathArray = $window.location.pathname.split('/');
        var equityholderId = pathArray.pop();
        vm.isNewParticipant = isNaN(equityholderId) || !(equityholderId > 0);
        vm.datasourcepromise;
        vm.AutoCompleteResult;

        if (!vm.participantService.isnewppt && $localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            vm.showIcon = true;
            vm.eqhCodeVisible = false;
        } else {
            vm.showIcon = false;
            vm.eqhCodeVisible = true;
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var historyTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.history.html";

        // validation
        $scope.$watch('profileForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.participantService.validationContext.profileForm = value;

                //Force the field validation
                if (vm.participantService.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.profileForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.profileForm);
        });

        vm.taxIdViewValue = function () {
            var taxIdToReturn = "";
            if (vm.taxIdVisible) {
                taxIdToReturn = vm.participantService.equityHolder.taxID;
            } else {
                var taxId = vm.participantService.equityHolder.taxID;
                taxIdToReturn = "*".repeat(taxId.length - 4) + taxId.substr(Math.max(0, taxId.length - 4), 4);
            }
            return taxIdToReturn;
        };

        vm.isMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0;
        }

        vm.viewGrants = function () {
            console.log('not implemented');
        };

        vm.viewTransactions = function () {
            console.log('not implemented');
        };

        vm.viewHoldings = function () {
            console.log('not implemented');
        };

        vm.exerciseOptions = function () {
            console.log('not implemented');
        };

        vm.updateTermDates = function () {
            var status = vm.participantService.equityHolder.equityHolderCompanyInfo.status;
            if (vm.participantService.latestStatus !== status) {
                vm.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = null;
            } else { // changing back to the latest saved
                vm.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = new Date(vm.participantService.latestStatusAsOf);
            }
        };

        vm.concealPassword = function () {
            var buffer = "";
            for (var i = 0; i < vm.latestTaxIdBuffer.length; i++) {
                buffer += "*";
            }
            vm.taxIdBuffer = buffer;
            if (angular.isDefined(vm.latestTaxIdBuffer)) {
                vm.participantService.equityHolder.taxID = vm.latestTaxIdBuffer;
            }
            if (vm.taxIdVisible) {
                vm.latestTaxIdBuffer = vm.taxIdBuffer;
            }
        };

        vm.revealPassword = function () {
            vm.latestTaxIdBuffer = vm.taxIdVisible ? vm.participantService.equityHolder.taxID : vm.taxIdBuffer;
            vm.taxIdVisible = !vm.taxIdVisible;
        };

        vm.revealEqhCode = function () {
            vm.latestEqhCodeBuffer = !vm.eqhCodeVisible ? vm.participantService.equityHolder.equityHolderCode : vm.eqhCodeBuffer;
            vm.eqhCodeVisible = !vm.eqhCodeVisible;
        };

        vm.concealEqhCode = function () {
            vm.eqhCodeBuffer = "**********";
            if (angular.isDefined(vm.latestEqhCodeBuffer)) {
                vm.participantService.equityHolder.equityHolderCode = vm.latestEqhCodeBuffer;
            }
            if (!vm.eqhCodeVisible) {
                vm.latestEqhCodeBuffer = vm.eqhCodeBuffer;
            }
        };

        $scope.showEmploymentChangeAlert = function (value, result1) {
            uiAlertsService.clearAlerts();

            if (result1.isoCount > 0) {
                var uibModalObj = $uibModal.open({
                    templateUrl: "/em/Areas/Administration/Angular/Participants/admin.part.modal.employmentRelationConfirm.html",
                    controller: "employmentRelationConfirmController",
                    controllerAs: "ctrl",
                    size: "sm"
                });
                uibModalObj.result.then(function (result) {
                    if (result && value === "save") {
                        $uibModalInstance.close(result1);
                    }
                });
            }
            return result1;
        }

        // TERMINATION PREVIEW
        vm.runTerminationPreview = function (isClosingStatement) {
            var now = new Date().toISOString().split('T')[0];
            //RunModalPromise(
            //    vm.participantGateway.getEquityholderReport(vm.participantService.equityHolder.id, now),
            //    '/em/Areas/Administration/Angular/Participants/admin.part.modal.closingStatementView.html',
            //    'closingStatementReportCtrl',
            //    isClosingStatement);
            vm.storage = $sessionStorage;
            vm.storage["fromParticipantRecord"] = "1";
            vm.storage["equityHolderId"] = vm.participantService.equityHolder.id;
            vm.storage["equityHolderCode"] = vm.participantService.equityHolder.displayName + "(" + vm.participantService.equityHolder.equityHolderCode + ")";
            window.location.href = '/EM/Reports/LaunchReport/futureClosingStatement';
        };

        function RunModalPromise(promise, templateUrl, ctrlName, resolveObj) {
            var reportPromise = promise;
            reportPromise.then(function (response) {
                if (response.successful) {
                    var modalInstance = $uibModal.open({
                        templateUrl: templateUrl,
                        controller: ctrlName,
                        controllerAs: 'ctrl',
                        size: 'bulk-edit',
                        resolve: {
                            reportData: function () { return response.reportDataSet; },
                            headerInfo: function () { return response.headerInfo; },
                            columnData: function () { return response.columnInformation; },
                            isPreTermination: function () { return resolveObj; }
                        }
                    });
                } else {
                    uiAlertsService.addNew("error", "", "Report failed to load: " + response.messages[0]);
                }
            }, function (fail) {
                vm.participantService.isInitialized.initialized = true;
                uiAlertsService.addNew("error", "", "Oops! An unexpected error has occurred... ");
                console.log(fail.data.exceptionMessage);
            });
        }

        vm.relationshipHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getRelationshipHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.relationships;
                    },
                    label: function () {
                        return 'RELATIONSHIP';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                if (result == null) {
                    return;
                }

                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteRelationshipHistory(vm.participantService.equityHolderId, item.asOfDate));
                });

                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateRelationshipHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    //show iso warning if changed to non-employee and has > 0 Iso
                    if (result.isoCount > 0) {
                        var promise = $scope.showEmploymentChangeAlert("save", result);
                        promise.resolve();
                    } else {
                        vm.participantService.reloadAndReinitializeData();
                        vm.participantService.isInitialized.initialized = false;
                    }

                });
            });
        };

        vm.showTerminationOverride = () => {
            const modal = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Participants/admin.part.modal.termOverride.html',
                controller: 'participantTermOverrideController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'ppt-term-override',
                resolve: {
                    equityHolder: () => vm.participantService.equityHolder,
                },
            });
            return modal.result.then((data) => {
                vm.participantService.equityHolder.terminationOverride = data;
                return $q.resolve();
            });
        };

        
        vm.isCustomTermitaionSelected = function () {
            var terminationTypeId = vm.participantService.equityHolder.equityHolderCompanyInfo?.terminationTypeId;
            var defaultTerminationTypes = [1, 2, 3, 4, 5, 459];
            return terminationTypeId != null && terminationTypeId != 0 && defaultTerminationTypes.indexOf(terminationTypeId) === -1;
        };

        vm.hireDateHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getHireDateHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return undefined;
                    },
                    label: function () {
                        return 'HIRE DATE';
                    },
                    controlType: function () {
                        return 'date';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                if (result == null) { return; }
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteHireDateHistory(vm.participantService.equityHolderId, item.asOfDate));
                });

                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateHireDateHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                });
            });
        };
        vm.onRetirementEligibilityDateChange = function (itemType) {
            if ($localStorage.userProfileLocal != null && $localStorage.userProfileLocal.enableRetirementEligibilityRule) {
                $timeout(function () {
                    var msg = '';
                    var showDialog = false;
                    if (itemType === 'RetirementDate') {
                        msg = `Do you want to apply this RETIREMENT ELIGIBILITY DATE to participant's grants without Retirement Eligibility date?`;
                        vm.participantService.equityHolder?.retirementEligibilityDate !== null ? showDialog = true : vm.participantService.applyRetirementDatetoAllGrants = false;
                    }
                    else {
                        msg = `Do you want to apply this TAXATION RETIREMENT ELIGIBILITY DATE to participant's grants without Taxation Retirement Eligibility date?`;
                        vm.participantService.equityHolder?.taxationREDate !== null ? showDialog = true : vm.participantService.applyTaxRetirementDatetoAllGrants = false;
                    }
                    if (showDialog) {
                        $confirm({
                            text: msg, ok: 'Yes', cancel: 'No'
                        }, {
                            size: 'sm'
                        }).then(() => {
                            if (itemType === 'RetirementDate') {
                                vm.participantService.applyRetirementDatetoAllGrants = true;
                            }
                            else {
                                vm.participantService.applyTaxRetirementDatetoAllGrants = true;
                            }
                        }).catch(() => {
                            if (itemType === 'RetirementDate') {
                                vm.participantService.applyRetirementDatetoAllGrants = false;
                            }
                            else {
                                vm.participantService.applyTaxRetirementDatetoAllGrants = false;
                            }
                        });
                    }
                }, 0);
            }

        };
        vm.terminationDateHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getTerminationDateHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return undefined;
                    },
                    label: function () {
                        return 'TERMINATION DATE';
                    },
                    controlType: function () {
                        return 'date';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                if (result == null) { return; }
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteTerminationDateHistory(vm.participantService.equityHolderId, item.asOfDate));
                });

                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateTerminationDateHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                });
            });
        };

        vm.terminationTypeHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getTerminationTypeHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.terminationTypes;
                    },
                    currentItem: function () {
                        return vm.participantService.equityHolder.equityHolderCompanyInfo.terminationType;
                    },
                    label: function () {
                        return 'TERMINATION TYPE';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: true,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                if (result == null) { return; }
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteTerminationTypeHistory(vm.participantService.equityHolderId, item.asOfDate));
                });

                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateTerminationTypeHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.statusHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getStatusHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.statuses;
                    },
                    label: function () {
                        return 'STATUS';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return vm.participantService.equityHolder.equityHolderCompanyInfo.hireDate;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                uiAlertsService.clearAlerts();
                if (result == null) { return; }
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteStatusHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateStatusHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function (results) {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                }).catch(function (resp) {
                    var alert = {
                        type: 'danger',
                        message: resp.data.message.split("|").join("\r\n")
                    }
                    uiAlertsService.addNewAlert(alert);
                });
            });
        };

        vm.annualSalaryHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getAnnualSalaryHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.annualSalaries;
                    },
                    label: function () {
                        return 'ANNUAL SALARY';
                    },
                    controlType: function () {
                        return 'numberInput';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteAnnualSalaryHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateAnnualSalaryHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                });
            });
        };

        vm.taxGroupHistory = function () {
            const modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: () => {
                        return vm.participantGateway.getTaxGroupHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: () => vm.participantService.getTaxGroups,
                    label: () => 'TAX GROUP',
                    controlType: () => 'typeahead',
                    forceReadOnly: false,
                    hireDate: () => null,
                }
            });

            modalInstance.result.then((result) => {
                const promises = [];
                // process deleted items first
                result.deletedItems.forEach((item) => {
                    promises.push(vm.participantGateway.deleteTaxGroupHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach((item) => {
                    promises.push(vm.participantGateway.updateTaxGroupHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(() => {
                    vm.participantService.reloadAndReinitializeData();
                });
            });
        };

        vm.compensationSourceHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getCompensationSourceHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.compensationSources;
                    },
                    label: function () {
                        return 'COMPENSATION SOURCE';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteCompensationSourceHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateCompensationSourceHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.GetAutocompleteValues = function () {
            if (!vm.participantAttributeSection.open) {
                const deferred = $q.defer();
                const promises = [];
                promises.push(vm.participantGateway.getParticipantAttributesForAutocomplete());
                vm.participantService.isInitialized.initialized = false;
                $q.all(promises).then(function (paMapping) {
                    vm.participantService.isInitialized.initialized = true;
                    deferred.resolve();
                    vm.AutoCompleteResult = paMapping[0].data;
                });
            }
        }

        vm.participantTypeAheadDataSource = function (name) {
            if (vm.AutoCompleteResult != null && vm.AutoCompleteResult != undefined) {
                return vm.AutoCompleteResult.find(x => x.name == name)?.attributeValues;
            }
        }

        vm.ParticipantAttributeHistory = function (participant) {
            let historyResult;
            const modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        historyResult = vm.participantGateway.getParticipantAttributeHistory(vm.participantService.equityHolderId, participant.attributeId);
                        return historyResult;
                    },
                    availableOptions: function () {
                        return [{ 'isRequired': true, 'allowDeleteItem': participant.name, 'isParticpanAttribute': true }];
                    },
                    label: function () {
                        return participant.name;
                    },
                    controlType: function () {
                        return 'textInput';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                let mappingId;
                let historyIds = [];
                let historyToUpdates = { "histories": [] };

                // Process deleted items first
                result.deletedItems.forEach(function (item) {
                    mappingId = item.mappingId;
                    historyIds.push({
                        id: item.id,
                        valueType: item.valueType
                    });
                });

                // Process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    historyToUpdates.histories.push({
                        id: item.id,
                        mappingId: item.mappingId,
                        value: item.value,
                        valueType: item.valueType
                    });
                });

                const handleResultWarnings = (res: any) => {
                    if (res && res.successfulWithWarnings && res.warnings && res.warnings.length > 0) {
                        // Display warnings to the user 
                        uiAlertsService.createWarningAlerts(res.warnings);
                    }
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                };

                const updateAndDeleteHistories = () => {
                    vm.participantGateway.updatePAHistory(historyToUpdates).then((updateResult) => {
                        handleResultWarnings(updateResult);
                        return vm.participantGateway.deletePAHistory(mappingId, historyIds);
                    }).then((deleteResult) => {
                        handleResultWarnings(deleteResult);
                    });
                };

                const updateHistories = () => {
                    vm.participantGateway.updatePAHistory(historyToUpdates).then((updateResult) => {
                        handleResultWarnings(updateResult);
                    });
                };

                const deleteHistories = () => {
                    vm.participantGateway.deletePAHistory(mappingId, historyIds).then((deleteResult) => {
                        handleResultWarnings(deleteResult);
                    });
                };

                if (_.some(result.changedItems) && _.some(result.deletedItems)) {
                    updateAndDeleteHistories();
                }
                else {
                    if (_.some(result.changedItems)) {
                        updateHistories();
                    }
                    if (_.some(result.deletedItems)) {
                        deleteHistories();
                    }
                }
            });
        };

        vm.citizenshipHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getCitizenHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.citizenship;
                    },
                    label: function () {
                        return 'CITIZENSHIP';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteCitizenHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateCitizenHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.exerciseTaxTreatmentHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getExerciseTaxTreatmentHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.exerciseTaxTreatments;
                    },
                    label: function () {
                        return 'EXERCISE TAX TREATMENT';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteExerciseTaxTreatmentHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateExerciseTaxTreatmentHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.homeCountryHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getHomeCountryHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.homeCountries;
                    },
                    label: function () {
                        return 'HOME COUNTRY';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteHomeCountryHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateHomeCountryHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.hostCountryHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getHostCountryHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.hostCountries;
                    },
                    label: function () {
                        return 'HOST COUNTRY';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteHostCountryHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateHostCountryHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.expatriateTaxStatusHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return vm.participantGateway.getExpatriateTaxStatusHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return vm.participantService.options.expatriateTaxStatuses;
                    },
                    label: function () {
                        return 'EXPATRIATE TAX STATUS';
                    },
                    controlType: function () {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function () {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function (result) {
                var deferred = $q.defer();
                var promises = [];
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.deleteExpatriateTaxStatusHistory(vm.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(vm.participantGateway.updateExpatriateTaxStatusHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
                    deferred.resolve();
                    vm.participantService.reloadAndReinitializeData();
                    vm.participantService.isInitialized.initialized = false;
                });
            });
        };

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        vm.isPreClearanceEnabled = function () {
            return typeof $localStorage.userProfileLocal.preClearanceEnabled === "boolean" &&
                $localStorage.userProfileLocal.preClearanceEnabled;
        };

        vm.isFinancialSupportEnabled = function () {
            var showPIU = typeof $localStorage.userProfileLocal.showPIU === "boolean" &&
                $localStorage.userProfileLocal.showPIU;
            var capTableAnalyticsEnabled = typeof $localStorage.userProfileLocal.capTableAnalyticsEnabled === "boolean" &&
                $localStorage.userProfileLocal.capTableAnalyticsEnabled;
            return showPIU && capTableAnalyticsEnabled;
        };

        vm.isBrokerageInformationEnabled = function () {
            if ($localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor) {
                vm.particiantInfoDisabled = true;
                return true;
            }
            else {
                return false;
            }
        }
        vm.actionList = [
            {
                displayName: "View Grants",
                action: vm.viewGrants
            },
            {
                displayName: "View Transactions",
                action: vm.Viewtransactions
            },
            {
                displayName: "View Holdings",
                action: vm.ViewHoldings
            },
            {
                displayName: "Exercise Options",
                action: vm.exerciseOptions
            }
        ];

        if ($scope.partDataInitalizedPromise) {
            $scope.partDataInitalizedPromise.then(
                function () {
                    vm.taxIdVisible = angular.isDefined(vm.participantService.equityHolder.taxID);
                    vm.latestTaxIdBuffer = angular.isDefined(vm.participantService.equityHolder.taxID) ? vm.participantService.equityHolder.taxID : "";
                    vm.concealPassword();
                    vm.latestEqhCodeBuffer = angular.isDefined(vm.participantService.equityHolder.equityHolderCode) ? vm.participantService.equityHolder.equityHolderCode : "";
                    vm.concealEqhCode();
                });
        }

        vm.setDirty = (pa) => {
            pa.isDirty = true;
        }

        vm.limitTo = (event) => {
            if (event.target.value.length === vm.participantValueMaxLength)
                event.preventDefault();
        };
        vm.isTaxationDateApplicablePart = () => {
            return $localStorage.userProfileLocal.enableRetirementEligibilityRule;
        }
    }
})();
