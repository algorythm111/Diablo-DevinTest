(function () {
    angular.module("admin.participants")
    .controller("adminParticipantEmploymentController", ctrlFn);

	//Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$uibModal", "$location", "$filter", "uiAlertsService", "pptChangeTrackerSvc", "$localStorage", "roleEnum", "$q"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $uibModal, $location, $filter, uiAlertsService, pptChangeTrackerSvc, $localStorage, roleEnum, $q) {
        var me = this;
        me.valSvc = validationService;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.participantService.validationContext.activeForm = 'Employment';
        me.ctSvc = pptChangeTrackerSvc;
        me.statementText = '';
        me.particiantInfoDisabled = false; // this is to disable all the regular fields for the participant info
        // template locator

        var protocol = $location.protocol();
        var host = $location.host();
        var historyTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.history.html";

        if ($localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor) {
            me.particiantInfoDisabled = true;
        }
        
        me.isBlackoutInsiderHistory = function () {
            var modalInstance = $uibModal.open({                
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getBlackoutInsiderHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        var options = [{ id: "true", value: "true" }, { id: "false", value: "false" }];
                        return options;
                    },
                    label: function () {
                        return 'BLACKOUT INSIDER';
                    },
                    controlType: function () {
                        return 'checkbox';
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
                    promises.push(me.participantGateway.deleteBlackoutInsiderHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateBlackoutInsiderHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.isOfficerHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getIsOfficerHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.officers;
                    },
                    label: function () {
                        return 'OFFICER';
                    },
                    controlType: function () {
                        return 'checkbox';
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
                    promises.push(me.participantGateway.deleteIsOfficerHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateIsOfficerHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.isSection16InsiderHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getIsSection16InsiderHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.section16insiders;
                    },
                    label: function () {
                        return 'SECTION 16 INSIDER';
                    },
                    controlType: function () {
                        return 'checkbox';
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
                    promises.push(me.participantGateway.deleteIsSection16InsiderHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateIsSection16InsiderHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.isNamedExecutiveHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getIsNamedExecutiveHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.namedExecutives;
                    },
                    label: function () {
                        return 'NAMED EXECUTIVE';
                    },
                    controlType: function () {
                        return 'checkbox';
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
                    promises.push(me.participantGateway.deleteIsNamedExecutiveHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateIsNamedExecutiveHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.isOver10PercentOwnerHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getIsOver10PercentOwnerHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.owners;
                    },
                    label: function () {
                        return 'OVER 10% OWNER';
                    },
                    controlType: function () {
                        return 'checkbox';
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
                    promises.push(me.participantGateway.deleteIsOver10PercentOwnerHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateIsOver10PercentOwnerHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
	                me.participantService.reloadAndReinitializeData();
                });
            });
        };
        me.isDirectorHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getIsDirectorHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.directors;
                    },
                    label: function () {
                        return 'DIRECTOR';
                    },
                    controlType: function () {
                        return 'checkbox';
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
                    promises.push(me.participantGateway.deleteIsDirectorHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateIsDirectorHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.titleHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getTitleHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.titles;
                    },
                    label: function () {
                        return 'TITLE';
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
                    promises.push(me.participantGateway.deleteTitleHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateTitleHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.departmentHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getDepartmentHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.departments;
                    },
                    label: function () {
                        return 'DEPARTMENT';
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
                    promises.push(me.participantGateway.deleteDepartmentHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateDepartmentHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.branchHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getBranchHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.branches;
                    },
                    label: function () {
                        return 'BRANCH/LOCATION';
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
                    promises.push(me.participantGateway.deleteBranchHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateBranchHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.sectionHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getSectionHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.sections;
                    },
                    label: function () {
                        return 'SECTION';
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
                    promises.push(me.participantGateway.deleteSectionHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateSectionHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.subsidiaryHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getSubsidiaryHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.subsidiaries;
                    },
                    label: function () {
                        return 'SUBSIDIARY';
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
                    promises.push(me.participantGateway.deleteSubsidiaryHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateSubsidiaryHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
     
        me.taxEntityCodeHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getTaxEntityCodeHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.taxEntities;
                    },
                    label: function () {
                        return 'TAX ENTITY CODE';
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
                    promises.push(me.participantGateway.deleteTaxEntityCodeHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateTaxEntityCodeHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };
        me.experienceGroupHistory = function () {
            var modalInstance = $uibModal.open({
                templateUrl: historyTemplate,
                controller: 'historyController',
                controllerAs: 'ctrl',
                size: '',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    historicalItems: function () {
                        return me.participantGateway.getExperienceGroupHistory(me.participantService.equityHolderId);
                    },
                    availableOptions: function () {
                        return me.participantService.options.experienceGroups;
                    },
                    label: function () {
                        return 'EXPERIENCE GROUP';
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
                    promises.push(me.participantGateway.deleteExperienceGroupHistory(me.participantService.equityHolderId, item.asOfDate));
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    promises.push(me.participantGateway.updateExperienceGroupHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier));
                });
                $q.all(promises).then(function () {
	                deferred.resolve();
                    me.participantService.reloadAndReinitializeData();
                    me.participantService.isInitialized.initialized = false;
                });
            });
        };

		me.updateTermDates = function () {
		    if (me.participantService.equityHolder.equityHolderCompanyInfo.status === 'Terminated') {
		        var targetDate = me.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf;
		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationDateAsOf = targetDate;
		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationTypeAsOf = targetDate;
		        me.participantService.equityHolder.equityHolderCompanyInfo.statusAsOf = targetDate;
		        //me.participantService.equityHolder.equityHolderCompanyInfo.terminationDate = targetDate;
		    } else {
		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationDate = null;
		        me.participantService.equityHolder.equityHolderCompanyInfo.terminationType = undefined;
		    }
		    
		}

        // validation
		$scope.$watch('employmentForm.$valid', function (value) {
		    if (!angular.isUndefined(value)) {
		        me.participantService.validationContext.employmentForm = value;

		        //Force the field validation
		        if (me.participantService.validationContext.persistTabErrors) {
		            me.valSvc.setFormDirty($scope.employmentForm);
		        }
		    }
		});

		$scope.$on("manualValidation", function () {
		    me.valSvc.setFormDirty($scope.employmentForm);
		});
	}
})();