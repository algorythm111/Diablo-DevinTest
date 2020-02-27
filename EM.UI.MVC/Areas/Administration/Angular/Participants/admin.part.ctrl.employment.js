(function () {
    angular.module("admin.participants")
    .controller("adminParticipantEmploymentController", ctrlFn);

	//Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$uibModal", "$location", "$filter", "uiAlertsService", "pptChangeTrackerSvc"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $uibModal, $location, $filter, uiAlertsService, pptChangeTrackerSvc) {
        var me = this;
        me.valSvc = validationService;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.participantService.validationContext.activeForm = 'Employment';
        me.ctSvc = pptChangeTrackerSvc;
        me.statementText = '';

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var historyTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Participants/admin.part.modal.history.html";

        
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteBlackoutInsiderHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateBlackoutInsiderHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.isBlackoutInsider = result.currentItem.isChecked;
                me.participantService.equityHolder.equityHolderCompanyInfo.isBlackoutInsiderAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('isBlackoutInsider');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteIsOfficerHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateIsOfficerHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.isOfficer = result.currentItem.isChecked;
                me.participantService.equityHolder.equityHolderCompanyInfo.isOfficerAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('isOfficer');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteIsSection16InsiderHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateIsSection16InsiderHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.isSection16Insider = result.currentItem.isChecked;
                me.participantService.equityHolder.equityHolderCompanyInfo.isSection16InsiderAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('isSection16Insider');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteIsNamedExecutiveHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateIsNamedExecutiveHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.isNamedExecutive = result.currentItem.isChecked;
                me.participantService.equityHolder.equityHolderCompanyInfo.isNamedExecutiveAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('isNamedExecutive');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteIsOver10PercentOwnerHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateIsOver10PercentOwnerHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.isOver10PercentOwner = result.currentItem.isChecked;
                me.participantService.equityHolder.equityHolderCompanyInfo.isOver10PercentOwnerAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('isOver10PercentOwner');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteIsDirectorHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateIsDirectorHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.isDirector = result.currentItem.isChecked;
                me.participantService.equityHolder.equityHolderCompanyInfo.isDirectorAsOf = result.currentItem.asOfDate;
                me.ctSvc.deRegister('isDirector');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteTitleHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateTitleHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.title = result.currentItem ? result.currentItem.value : "";
                me.participantService.equityHolder.equityHolderCompanyInfo.titleAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('title');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteDepartmentHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateDepartmentHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.department = result.currentItem ? result.currentItem.value : "";
                me.participantService.equityHolder.equityHolderCompanyInfo.departmentAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('department');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteBranchHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateBranchHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.branch = result.currentItem ? result.currentItem.value : "";
                me.participantService.equityHolder.equityHolderCompanyInfo.branchAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('branch');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteSectionHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateSectionHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.section = result.currentItem ? result.currentItem.value : "";
                me.participantService.equityHolder.equityHolderCompanyInfo.sectionAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('section');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteSubsidiaryHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateSubsidiaryHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.subsidiary = result.currentItem ? result.currentItem.value : "";
                me.participantService.equityHolder.equityHolderCompanyInfo.subsidiaryAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('subsidiary');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteTaxEntityCodeHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateTaxEntityCodeHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.taxEntityID = result.currentItem ? result.currentItem.identifier * 1 : 0;
                me.participantService.equityHolder.equityHolderCompanyInfo.taxEntityIDAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('taxEntityCode');

                window.location.reload(true);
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
                // process deleted items first
                result.deletedItems.forEach(function (item) {
                    me.participantGateway.deleteExperienceGroupHistory(me.participantService.equityHolderId, item.asOfDate);
                });
                // process updates in chronological order (sorted on the modal)
                result.changedItems.forEach(function (item) {
                    me.participantGateway.updateExperienceGroupHistory(me.participantService.equityHolderId, item.asOfDate, item.identifier);
                });
                me.participantService.equityHolder.equityHolderCompanyInfo.experienceGroup = result.currentItem ? result.currentItem.value : "";
                me.participantService.equityHolder.equityHolderCompanyInfo.experienceGroupAsOf = result.currentItem ? result.currentItem.asOfDate : null;
                me.ctSvc.deRegister('experienceGroup');

                window.location.reload(true);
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