(function () {
    angular.module("admin.participants")
    .controller("adminParticipantProfileController", ctrlFn);

	//Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "$log", "pptChangeTrackerSvc", "$localStorage", "$timeout", "roleEnum", "uiAlertsService"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, $log, pptChangeTrackerSvc, $localStorage, $timeout, roleEnum, uiAlertsService) {
        var vm = this;
        vm.valSvc = validationService;
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.participantService.validationContext.activeForm = 'Profile';
        vm.ctSvc = pptChangeTrackerSvc;
        vm.taxIdVisible = false;
        vm.latestTaxIdBuffer = "";
        vm.latestEqhCodeBuffer = "";
        vm.eqhCodeBuffer = "";
        vm.taxIdBuffer = "";
        vm.particiantInfoDisabled = false; // this is to disable all the regular fields for the participant info
        uiAlertsService.clearAlerts();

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

        vm.taxIdViewValue = function() {
            var taxIdToReturn = "";
            if (vm.taxIdVisible) {
                taxIdToReturn = vm.participantService.equityHolder.taxID;
            } else {
                var taxId = vm.participantService.equityHolder.taxID;
                taxIdToReturn = "*".repeat(taxId.length - 4) + taxId.substr(Math.max(0, taxId.length - 4), 4);
            }
            return taxIdToReturn;
        };

        vm.viewGrants = function() {
            console.log('not implemented');
        };

        vm.viewTransactions = function() {
            console.log('not implemented');
        };

        vm.viewHoldings = function() {
            console.log('not implemented');
        };

        vm.exerciseOptions = function() {
            console.log('not implemented');
        };

        vm.updateTermDates = function() {
            var status = vm.participantService.equityHolder.equityHolderCompanyInfo.status;
            if (vm.participantService.latestStatus !== status) {
                vm.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = null;
            } else { // changing back to the latest saved
                vm.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = new Date(vm.participantService.latestStatusAsOf);
            }
        };

        vm.concealPassword = function() {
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

        vm.revealPassword = function() {
            vm.latestTaxIdBuffer = vm.taxIdVisible ? vm.participantService.equityHolder.taxID : vm.taxIdBuffer;
            vm.taxIdVisible = !vm.taxIdVisible;
        };

        vm.revealEqhCode = function() {
            vm.latestEqhCodeBuffer = !vm.eqhCodeVisible ? vm.participantService.equityHolder.equityHolderCode : vm.eqhCodeBuffer;
            vm.eqhCodeVisible = !vm.eqhCodeVisible;
        };

        vm.concealEqhCode = function() {
            vm.eqhCodeBuffer = "**********";
            if (angular.isDefined(vm.latestEqhCodeBuffer)) {
                vm.participantService.equityHolder.equityHolderCode = vm.latestEqhCodeBuffer;
            }
            if (!vm.eqhCodeVisible) {
                vm.latestEqhCodeBuffer = vm.eqhCodeBuffer;
            }
        };

        // TERMINATION PREVIEW
        vm.runTerminationPreview = function(isClosingStatement) {
            var now = new Date().toISOString().split('T')[0];
            RunModalPromise(
                vm.participantGateway.getEquityholderReport(vm.participantService.equityHolder.id, now),
                '/em/Areas/Administration/Angular/Participants/admin.part.modal.closingStatementView.html',
                'closingStatementReportCtrl',
                isClosingStatement);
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

        vm.relationshipHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getRelationshipHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.relationships;
                    },
                    label: function() {
                        return 'RELATIONSHIP';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                if (result == null) {
                    return;
                }
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteRelationshipHistory(vm.participantService.equityHolderId, item.asOfDate);
                });

                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateRelationshipHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });

                vm.participantService.equityHolder.equityHolderCompanyInfo.relationship = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderCompanyInfo.relationshipAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('relationship');

                // if isoCount > 0, will reload from the employment relation confirm modal
                if (result.isoCount === 0) {
	                window.location.reload(true);
                }
            });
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
		        if (result == null) { return; }
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            vm.participantGateway.deleteHireDateHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            vm.participantGateway.updateHireDateHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });

		        vm.participantService.equityHolder.equityHolderCompanyInfo.hireDate = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderCompanyInfo.hireDateAsOf = null;

                window.location.reload(true);
		    });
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
		        if (result == null) { return; }
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            vm.participantGateway.deleteTerminationDateHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            vm.participantGateway.updateTerminationDateHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });

		        vm.participantService.equityHolder.equityHolderCompanyInfo.terminationDate = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderCompanyInfo.terminationDateAsOf = null;

                window.location.reload(true);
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
		            forceReadOnly: false,
		            hireDate: function () {
		                return null;
		            }
		        }
		    });

		    modalInstance.result.then(function (result) {
		        if (result == null) { return; }
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            vm.participantGateway.deleteTerminationTypeHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            vm.participantGateway.updateTerminationTypeHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
		        });

		        vm.participantService.equityHolder.equityHolderCompanyInfo.terminationType = result.currentItem.value;
		        vm.participantService.equityHolder.equityHolderCompanyInfo.terminationTypeAsOf = null;
                vm.ctSvc.deRegister('terminationType');

                window.location.reload(true);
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
					historicalItems: function() {
						return vm.participantGateway.getStatusHistory(vm.participantService.equityHolderId);
					},
					availableOptions: function() {
						return vm.participantService.options.statuses;
					},
					label: function() {
						return 'STATUS';
					},
					controlType: function() {
						return 'dropdown';
					},
					forceReadOnly: false,
					hireDate: function() {
						return vm.participantService.equityHolder.equityHolderCompanyInfo.hireDate;
					}
		        }
            });
            modalInstance.result.then(function (result) {
	            uiAlertsService.clearAlerts();
		        if (result == null) { return; }
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            vm.participantGateway.deleteStatusHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });
		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
			        var promise =
				        vm.participantGateway.updateStatusHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
			        promise.then(function result(resp) {
				        if (!resp.successful) {
					        uiAlertsService.createErrorAlert(resp);
					        return;
				        }
                    });
			        promise.catch(function (err) {
				        uiAlertsService.createErrorAlert(err.data.message);
			        });
		        });
		        vm.participantService.equityHolder.equityHolderCompanyInfo.status = result.currentItem.value;
		        vm.ctSvc.deRegister('status');
		        vm.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = result.currentItem.asOfDate;
		        if (vm.participantService.equityHolder.equityHolderCompanyInfo.status === 'Active') {
		            vm.ctSvc.deRegister('terminationType');
		            vm.participantService.equityHolder.equityHolderCompanyInfo.terminationType = '';
		            vm.participantService.equityHolder.equityHolderCompanyInfo.terminationTypeAsOf = null;
		            
		        }

		        // update the latest
		        vm.participantService.latestStatus = result.currentItem.value;
		        vm.participantService.latestStatusAsOf = new Date(result.currentItem.asOfDate);

		        // disable the date field if there is only a hire date left
                vm.participantService.neverBeTerminated = result.onlyOneDateLeft;

                window.location.reload(true);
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
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            vm.participantGateway.deleteAnnualSalaryHistory(vm.participantService.equityHolderId, item.asOfDate);
		        });
		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            vm.participantGateway.updateAnnualSalaryHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
		        });
		        vm.participantService.equityHolder.equityHolderInfo.annualSalary = result.currentItem.value;
		        vm.participantService.equityHolder.equityHolderInfo.annualSalaryAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('annualSalary');

                window.location.reload(true);
		    });
		};

        vm.compensationSourceHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getCompensationSourceHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.compensationSources;
                    },
                    label: function() {
                        return 'COMPENSATION SOURCE';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteCompensationSourceHistory(vm.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateCompensationSourceHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                vm.participantService.equityHolder.equityHolderInfo.compensationSource = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderInfo.compensationSourceAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('compensationSource');

                window.location.reload(true);
            });
        };

        vm.citizenshipHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getCitizenHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.citizenship;
                    },
                    label: function() {
                        return 'CITIZENSHIP';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteCitizenHistory(vm.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateCitizenHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                vm.participantService.equityHolder.equityHolderInfo.citizenship = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderInfo.citizenshipAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('citizenship');

                window.location.reload(true);
            });
        };

        vm.exerciseTaxTreatmentHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getExerciseTaxTreatmentHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.exerciseTaxTreatments;
                    },
                    label: function() {
                        return 'EXERCISE TAX TREATMENT';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteExerciseTaxTreatmentHistory(vm.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateExerciseTaxTreatmentHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                vm.participantService.equityHolder.equityHolderInfo.exerciseTaxTreatment = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderInfo.exerciseTaxTreatmentAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('exerciseTaxTreatment');

                window.location.reload(true);
            });
        };

        vm.homeCountryHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getHomeCountryHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.homeCountries;
                    },
                    label: function() {
                        return 'HOME COUNTRY';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteHomeCountryHistory(vm.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateHomeCountryHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                vm.participantService.equityHolder.equityHolderInfo.homeCountry = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderInfo.homeCountryAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('homeCountry');

                window.location.reload(true);
            });
        };

        vm.hostCountryHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getHostCountryHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.hostCountries;
                    },
                    label: function() {
                        return 'HOST COUNTRY';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteHostCountryHistory(vm.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateHostCountryHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                vm.participantService.equityHolder.equityHolderInfo.hostCountry = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderInfo.hostCountryAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('hostCountry');

                window.location.reload(true);
            });
        };

        vm.expatriateTaxStatusHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return vm.participantGateway.getExpatriateTaxStatusHistory(vm.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return vm.participantService.options.expatriateTaxStatuses;
                    },
                    label: function() {
                        return 'EXPATRIATE TAX STATUS';
                    },
                    controlType: function() {
                        return 'dropdown';
                    },
                    forceReadOnly: false,
                    hireDate: function() {
                        return null;
                    }
                }
            });

            modalInstance.result.then(function(result) {
                // process deleted items first
                result.deletedItems.forEach(function(item) {
                    vm.participantGateway.deleteExpatriateTaxStatusHistory(vm.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    vm.participantGateway.updateExpatriateTaxStatusHistory(vm.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                vm.participantService.equityHolder.equityHolderInfo.expatriateTaxStatus = result.currentItem.value;
                vm.participantService.equityHolder.equityHolderInfo.expatriateTaxStatusAsOf = result.currentItem.asOfDate;
                vm.ctSvc.deRegister('expatriateTaxStatus');

                window.location.reload(true);

            });
        };

        vm.isLongSharesEnabled = function() {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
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
    }
})();
