(function () {
    angular.module("admin.participants")
    .controller("adminParticipantProfileController", ctrlFn);

	//Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "$log", "pptChangeTrackerSvc", "$localStorage", "$timeout"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, $log, pptChangeTrackerSvc, $localStorage, $timeout) {
        var me = this;
        me.valSvc = validationService;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.participantService.validationContext.activeForm = 'Profile';
        me.ctSvc = pptChangeTrackerSvc;
        me.taxIdVisible = false;
        me.latestTaxIdBuffer = "";
        me.latestEqhCodeBuffer = "";
        me.eqhCodeBuffer = "";
        me.taxIdBuffer = "";

        if (!me.participantService.isnewppt && $localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === 23 || $localStorage.userProfileLocal.roleId === 30741)) {
            me.showIcon = true;
            me.eqhCodeVisible = false;
        } else {
            me.showIcon = false;
            me.eqhCodeVisible = true;
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var historyTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.history.html";

        // validation
		$scope.$watch('profileForm.$valid', function (value) {
		    if (!angular.isUndefined(value)) {
		        me.participantService.validationContext.profileForm = value;

		        //Force the field validation
		        if (me.participantService.validationContext.persistTabErrors) {
		            me.valSvc.setFormDirty($scope.profileForm);
		        }
		    }
		});

		$scope.$on("manualValidation", function (event, data) {
		    me.valSvc.setFormDirty($scope.profileForm);
		});

        me.taxIdViewValue = function() {
            var taxIdToReturn = "";
            if (me.taxIdVisible) {
                taxIdToReturn = me.participantService.equityHolder.taxID;
            } else {
                var taxId = me.participantService.equityHolder.taxID;
                taxIdToReturn = "*".repeat(taxId.length - 4) + taxId.substr(Math.max(0, taxId.length - 4), 4);
            }
            return taxIdToReturn;
        };

        me.viewGrants = function() {
            console.log('not implemented');
        };

        me.viewTransactions = function() {
            console.log('not implemented');
        };

        me.viewHoldings = function() {
            console.log('not implemented');
        };

        me.exerciseOptions = function() {
            console.log('not implemented');
        };

        me.updateTermDates = function() {
            var status = me.participantService.equityHolder.equityHolderCompanyInfo.status;
            if (me.participantService.latestStatus !== status) {
                me.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = null;
            } else { // changing back to the latest saved
                me.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = new Date(me.participantService.latestStatusAsOf);
            }
        };

        me.concealPassword = function() {
            var buffer = "";
            for (var i = 0; i < me.latestTaxIdBuffer.length; i++) {
                buffer += "*";
            }
            me.taxIdBuffer = buffer;
            if (angular.isDefined(me.latestTaxIdBuffer)) {
                me.participantService.equityHolder.taxID = me.latestTaxIdBuffer;
            }
            if (me.taxIdVisible) {
                me.latestTaxIdBuffer = me.taxIdBuffer;
            }
        };

        me.revealPassword = function() {
            me.latestTaxIdBuffer = me.taxIdVisible ? me.participantService.equityHolder.taxID : me.taxIdBuffer;
            me.taxIdVisible = !me.taxIdVisible;
        };

        me.revealEqhCode = function() {
            me.latestEqhCodeBuffer = !me.eqhCodeVisible ? me.participantService.equityHolder.equityHolderCode : me.eqhCodeBuffer;
            me.eqhCodeVisible = !me.eqhCodeVisible;
        };

        me.concealEqhCode = function() {
            me.eqhCodeBuffer = "**********";
            if (angular.isDefined(me.latestEqhCodeBuffer)) {
                me.participantService.equityHolder.equityHolderCode = me.latestEqhCodeBuffer;
            }
            if (!me.eqhCodeVisible) {
                me.latestEqhCodeBuffer = me.eqhCodeBuffer;
            }
        };

        // TERMINATION PREVIEW
        me.runTerminationPreview = function(isClosingStatement) {
            var now = new Date().toISOString().split('T')[0];
            RunModalPromise(
                me.participantGateway.getEquityholderReport(me.participantService.equityHolder.id, now),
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
		        me.participantService.isInitialized.initialized = true;
		        uiAlertsService.addNew("error", "", "Oops! An unexpected error has occurred... ");
		        console.log(fail.data.exceptionMessage);
		    });
		}

        me.relationshipHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getRelationshipHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.relationships;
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
                    me.participantGateway.deleteRelationshipHistory(me.participantService.equityHolderId, item.asOfDate);
                });

                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateRelationshipHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });

                me.participantService.equityHolder.equityHolderCompanyInfo.relationship = result.currentItem.value;
                me.participantService.equityHolder.equityHolderCompanyInfo.relationshipAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('relationship');
            });
        };

		me.hireDateHistory = function () {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'historyController',
		        controllerAs: 'ctrl',
		        size: '',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getHireDateHistory(me.participantService.equityHolderId);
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
		            me.participantGateway.deleteHireDateHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateHireDateHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        me.participantService.equityHolder.equityHolderCompanyInfo.hireDate = result.currentItem.value;
		        me.participantService.equityHolder.equityHolderCompanyInfo.hireDateAsOf = null;
		    });
		};

		me.terminationDateHistory = function () {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'historyController',
		        controllerAs: 'ctrl',
		        size: '',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getTerminationDateHistory(me.participantService.equityHolderId);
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
		            me.participantGateway.deleteTerminationDateHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateTerminationDateHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationDate = result.currentItem.value;
		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationDateAsOf = null;
		    });
		};

		me.terminationTypeHistory = function () {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'historyController',
		        controllerAs: 'ctrl',
		        size: '',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getTerminationTypeHistory(me.participantService.equityHolderId);
		            },
		            availableOptions: function () {
		                return me.participantService.options.terminationTypes;
		            },
		            currentItem: function () {
		                return me.participantService.equityHolder.equityHolderCompanyInfo.terminationType;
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
		            me.participantGateway.deleteTerminationTypeHistory(me.participantService.equityHolderId, item.asOfDate);
		        });

		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateTerminationTypeHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
		        });

		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationType = result.currentItem.value;
		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationTypeAsOf = null;
		        me.ctSvc.deRegister('terminationType');
		    });
		};

		me.statusHistory = function () {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'historyController',
		        controllerAs: 'ctrl',
		        size: '',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getStatusHistory(me.participantService.equityHolderId);
		            },
		            availableOptions: function () {
		                return me.participantService.options.statuses;
		            },
		            label: function () {
		                return 'STATUS';
		            },
		            controlType: function () {
		                return 'dropdown';
		            },
		            forceReadOnly: false,
                    hireDate: function() {
                        return me.participantService.equityHolder.equityHolderCompanyInfo.hireDate;
                    }
		        }
		    });

		    modalInstance.result.then(function (result) {
		        if (result == null) { return; }
		        // process deleted items first
		        result.deletedItems.forEach(function (item) {
		            me.participantGateway.deleteStatusHistory(me.participantService.equityHolderId, item.asOfDate);
		        });
		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateStatusHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
		        });
		        me.participantService.equityHolder.equityHolderCompanyInfo.status = result.currentItem.value;
		        me.ctSvc.deRegister('status');
		        me.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = result.currentItem.asOfDate;
		        if (me.participantService.equityHolder.equityHolderCompanyInfo.status === 'Active') {
		            me.ctSvc.deRegister('terminationType');
		            me.participantService.equityHolder.equityHolderCompanyInfo.terminationType = '';
		            me.participantService.equityHolder.equityHolderCompanyInfo.terminationTypeAsOf = null;
		            
		        }

		        // update the latest
		        me.participantService.latestStatus = result.currentItem.value;
		        me.participantService.latestStatusAsOf = new Date(result.currentItem.asOfDate);

		        // disable the date field if there is only a hire date left
		        me.participantService.neverBeTerminated = result.onlyOneDateLeft;
		    });
		};

		me.annualSalaryHistory = function () {
		    var modalInstance = $uibModal.open({
		        templateUrl: historyTemplate,
		        controller: 'historyController',
		        controllerAs: 'ctrl',
		        size: '',
		        scope: $scope,
		        // feed these into the controller
		        resolve: {
		            historicalItems: function () {
		                return me.participantGateway.getAnnualSalaryHistory(me.participantService.equityHolderId);
		            },
		            availableOptions: function () {
		                return me.participantService.options.annualSalaries;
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
		            me.participantGateway.deleteAnnualSalaryHistory(me.participantService.equityHolderId, item.asOfDate);
		        });
		        // process updates in chronological order (sorted on the modal)
		        result.changedItems.forEach(function (item) {
		            me.participantGateway.updateAnnualSalaryHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
		        });
		        me.participantService.equityHolder.equityHolderInfo.annualSalary = result.currentItem.value;
		        me.participantService.equityHolder.equityHolderInfo.annualSalaryAsOf = result.currentItem.asOfDate;
		        me.ctSvc.deRegister('annualSalary');
		    });
		};

        me.compensationSourceHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getCompensationSourceHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.compensationSources;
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
                    me.participantGateway.deleteCompensationSourceHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateCompensationSourceHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderInfo.compensationSource = result.currentItem.value;
                me.participantService.equityHolder.equityHolderInfo.compensationSourceAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('compensationSource');
            });
        };

        me.citizenshipHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getCitizenHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.citizenship;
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
                    me.participantGateway.deleteCitizenHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateCitizenHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderInfo.citizenship = result.currentItem.value;
                me.participantService.equityHolder.equityHolderInfo.citizenshipAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('citizenship');
            });
        };

        me.exerciseTaxTreatmentHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getExerciseTaxTreatmentHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.exerciseTaxTreatments;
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
                    me.participantGateway.deleteExerciseTaxTreatmentHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateExerciseTaxTreatmentHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderInfo.exerciseTaxTreatment = result.currentItem.value;
                me.participantService.equityHolder.equityHolderInfo.exerciseTaxTreatmentAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('exerciseTaxTreatment');
            });
        };

        me.homeCountryHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getHomeCountryHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.homeCountries;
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
                    me.participantGateway.deleteHomeCountryHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateHomeCountryHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderInfo.homeCountry = result.currentItem.value;
                me.participantService.equityHolder.equityHolderInfo.homeCountryAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('homeCountry');
            });
        };

        me.hostCountryHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getHostCountryHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.hostCountries;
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
                    me.participantGateway.deleteHostCountryHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateHostCountryHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderInfo.hostCountry = result.currentItem.value;
                me.participantService.equityHolder.equityHolderInfo.hostCountryAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('hostCountry');
            });
        };

        me.expatriateTaxStatusHistory = function() {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function() {
                        return me.participantGateway.getExpatriateTaxStatusHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function() {
                        return me.participantService.options.expatriateTaxStatuses;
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
                    me.participantGateway.deleteExpatriateTaxStatusHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function(item) {
                    me.participantGateway.updateExpatriateTaxStatusHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderInfo.expatriateTaxStatus = result.currentItem.value;
                me.participantService.equityHolder.equityHolderInfo.expatriateTaxStatusAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('expatriateTaxStatus');

            });
        };

        me.isLongSharesEnabled = function() {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        me.actionList = [
            {
                displayName: "View Grants",
                action: me.viewGrants
            },
            {
                displayName: "View Transactions",
                action: me.Viewtransactions
            },
            {
                displayName: "View Holdings",
                action: me.ViewHoldings
            },
            {
                displayName: "Exercise Options",
                action: me.exerciseOptions
            }
        ];

        if ($scope.partDataInitalizedPromise) {
            $scope.partDataInitalizedPromise.then(
                function () {
                    me.taxIdVisible = angular.isDefined(me.participantService.equityHolder.taxID);
                    me.latestTaxIdBuffer = angular.isDefined(me.participantService.equityHolder.taxID) ? me.participantService.equityHolder.taxID : "";
                    me.concealPassword();
                    me.latestEqhCodeBuffer = angular.isDefined(me.participantService.equityHolder.equityHolderCode) ? me.participantService.equityHolder.equityHolderCode : "";
                    me.concealEqhCode();
                });
        }
    }
})();
