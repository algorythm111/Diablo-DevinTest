(function() {
    angular.module("settings.securities").controller("blackoutPeriodGroupsController", ctrlFn);

    ctrlFn.$inject = ["securitySvc", "$uibModalInstance", "blackoutPeriod", "$localStorage", "$scope", "$timeout", "validationService", "modalAlertService"];

    function ctrlFn(securitySvc, $uibModalInstance, blackoutPeriod, $localStorage, $scope, $timeout , validationService, modalAlertService) {

        // for blackout method checkbox select all
        var blackoutMethods = [
            "Sell All",
            "Sell Remaining",
            "Sell to Cover",
            "Stock Swap",
            "Withhold to Cover",
            "Cash/Check",
            "From Account",
            "Payroll Withholding",
            "Loan"
        ];
        
        modalAlertService.clearAlerts();
        
        var vm = this;
        vm.lsEnabled = typeof($localStorage.userProfileLocal.enableLongShares) === "boolean" &&
            $localStorage.userProfileLocal.enableLongShares;
        if (vm.lsEnabled) {
            blackoutMethods.push("Long Shares");
        }

        vm.modalName = "";
        vm.securitySvc = securitySvc;
        vm.valSvc = validationService;
        vm.validationContext = {};
        vm.validationContext.updateBlackoutPeriodForm = true;
        vm.validationContext.isValid = function () {
            return vm.validationContext.updateBlackoutPeriodForm;
        }
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.initialized = false;
        vm.transactionTypesCheckbox = false;
        vm.insiderGroupsCheckbox = false;
        vm.departmentsCheckbox = false;
        vm.titlesCheckbox = false;
        vm.branchesCheckbox = false;
        vm.sectionsCheckbox = false;
        vm.experienceGroupsCheckbox = false;

        // Using an array of string as the model rather than vm.period.participantGroups, array of objects, because securityOptions contains the property id and 
        // the vm.period.participantGroups contains the key lookUpId. checklist-model will try to match by the key names to check for values.
        vm.participantGroups = [];

        vm.departmentGroups = [];
        vm.titleGroups = [];
        vm.branchGroups = [];
        vm.sectionGroups = [];
        vm.experienceGroups = [];

        vm.allDepartments = {};
        vm.allTitles = {};
        vm.allBranches = {};
        vm.allSections = {};
        vm.allExperienceGroups = {};
        vm.period = angular.copy(blackoutPeriod);
        vm.period.blackoutMethods = [];
        vm.period.blackoutAssignment = {};

        vm.setUpModal = function() {
            vm.blackoutStart = new Date(vm.blackoutStart);
            vm.blackoutEnd = new Date(vm.blackoutEnd);

            vm.securitySvc.securityOptions.departments.forEach(function(department) {
                vm.allDepartments[department.id] = true;
            });
    
            vm.securitySvc.securityOptions.titles.forEach(function(title) {
                vm.allTitles[title.id] = true;
            });
    
            vm.securitySvc.securityOptions.branches.forEach(function(branch) {
                vm.allBranches[branch.id] = true;
            });
    
            vm.securitySvc.securityOptions.sections.forEach(function(section) {
                vm.allSections[section.id] = true;
            });
    
            vm.securitySvc.securityOptions.experienceGroups.forEach(function(experienceGroup) {
                vm.allExperienceGroups[experienceGroup.id] = true;
            });
    
            vm.period.participantGroups.forEach(function (group) {
                //vm.participantGroups.push(group.lookUpId.toString());    
                var lookUpId = group.lookUpId;
                if (vm.allDepartments[lookUpId]) {
                    vm.departmentGroups.push(lookUpId.toString());
                }else if (vm.allTitles[lookUpId]) {
                    vm.titleGroups.push(lookUpId.toString());
                }else if (vm.allBranches[lookUpId]) {
                    vm.branchGroups.push(lookUpId.toString());
                }else if (vm.allSections[lookUpId]) {
                    vm.sectionGroups.push(lookUpId.toString());
                } else if(vm.allExperienceGroups[lookUpId]){
                    vm.experienceGroups.push(lookUpId.toString());
                }
            });
        }

        if (blackoutPeriod && blackoutPeriod.id) {
            vm.modalName = "Blackout Period - " + vm.period.name;
            var promise = vm.securitySvc.getBlackoutPeriodDetails(vm.securitySvc.securityId, blackoutPeriod.id);
            promise.then(function(result) {
                vm.period = result.data;
                if(vm.period.blackoutStart) {
                    vm.period.blackoutStart = new Date(vm.period.blackoutStart);
                }
                if(vm.period.blackoutEnd) {
                    vm.period.blackoutEnd = new Date(vm.period.blackoutEnd);
                }
                // Check for legacy, if a blackout was created there and is empty then it means all is selected. 
                if (vm.period.blackoutMethods === undefined || vm.period.blackoutMethods.length === 0) {
                    vm.period.blackoutMethods = angular.copy(blackoutMethods);
                }
                vm.setUpModal();
            });
            promise.catch(function(result) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert(result);
            });
            promise.finally(function() {
                vm.initialized = true;
            });
        } else {
            vm.initialized = true;
            // set object properties for create
            vm.period.blackoutAssignment.namedExecutives = false;
            vm.period.blackoutAssignment.allEquityHolders = false;
            vm.period.blackoutAssignment.officers = false;
            vm.period.blackoutAssignment.insiders = false;
            vm.period.blackoutAssignment.section16Insiders = false;
            vm.period.blackoutAssignment.directors = false;
            vm.period.blackoutAssignment.tenPercentShareholders = false;
            vm.modalName = "New Blackout Period";
            vm.period.blackoutMethods = angular.copy(blackoutMethods);
            vm.setUpModal();
        }    

        vm.checkAllBlackoutMethods = function () {
            vm.period.blackoutMethods = vm.transactionTypesCheckbox ? angular.copy(blackoutMethods) : [];
        }

        vm.checkAllInsiderGroups = function () {
            $timeout(function() {
                for (var key in vm.period.blackoutAssignment) {
                    if(vm.period.blackoutAssignment.hasOwnProperty(key) && key !== "allEquityHolders") {
                        vm.period.blackoutAssignment[key]= vm.insiderGroupsCheckbox;
                    }
                }
            }, 0);
        }

        vm.checkAllDepartments = function() {
            var departments = [];
            vm.securitySvc.securityOptions.departments.forEach(function (department) {
                departments.push(department.id);
            });
            vm.departmentGroups = vm.departmentsCheckbox ? angular.copy(departments) : [];
        }

        vm.checkAllTitles = function() {
            var titles = [];
            vm.securitySvc.securityOptions.titles.forEach(function(title) {
                titles.push(title.id);
            });
            vm.titleGroups = vm.titlesCheckbox ? angular.copy(titles) : [];
        }

        vm.checkAllBranches = function() {
            var branches = [];
            vm.securitySvc.securityOptions.branches.forEach(function(branch) {
                branches.push(branch.id);
            });
            vm.branchGroups = vm.branchesCheckbox ? angular.copy(branches) : [];
        }

        vm.checkAllSections = function() {
            var sections = [];
            vm.securitySvc.securityOptions.sections.forEach(function(section) {
                sections.push(section.id);
            });
            vm.sectionGroups = vm.sectionsCheckbox ? angular.copy(sections) : [];
        }

        vm.checkAllExperienceGroups = function() {
            var experienceGroups = [];
            vm.securitySvc.securityOptions.experienceGroups.forEach(function(experienceGroup) {
                experienceGroups.push(experienceGroup.id);
            });
            vm.experienceGroups = vm.experienceGroupsCheckbox ? angular.copy(experienceGroups) : [];
        }

        vm.markAsChecked = function (lookUpId) {
            var check = vm.period.participantGroups.some(function (group) {
                return group.lookUpId == lookUpId;
            });
            return check;
        }

        vm.saveAndClose = function () {
            modalAlertService.clearAlerts();
            var alert = {};
            if(!vm.period.name) {
                alert.type = "danger";
                alert.message = "Name is required";
                modalAlertService.addNewAlert(alert);
                return;
            }
            if(!vm.period.blackoutStart) {
                alert.type = "danger";
                alert.message = "Begin date is required";
                modalAlertService.addNewAlert(alert);
                return;
            }
            if(!vm.period.blackoutEnd) {
                alert.type = "danger";
                alert.message = "End date is required";
                modalAlertService.addNewAlert(alert);
                return;
            }
            if (vm.period.blackoutMethods.length === 0) {
                alert.type = "danger";
                alert.message = "You must either check all Transaction Types or select specific Transaction Types";
                modalAlertService.addNewAlert(alert);
                return;
            }
            if (vm.validationContext.isValid()) {
                if (vm.period.blackoutStart.getTime() > vm.period.blackoutEnd.getTime()) {

                    alert.type = "danger";
                    alert.message =
                        "Begin date should be before the End date";
                    modalAlertService.addNewAlert(alert);
                    $scope.$broadcast("updateBlackoutPeriodForm", true);
                } else {
                    var participantGroups = [];
                    // Convert the array of strings back to the array of objects to send it for saving. We loose the GroupName attribute this way but that's ok.
                    // We are only concerned with ID here.
                    var combinedGroups = vm.departmentGroups.concat(vm.titleGroups,
                        vm.branchGroups,
                        vm.sectionGroups,
                        vm.experienceGroups);

                    combinedGroups.forEach(function (group) {
                        participantGroups.push({
                            lookUpId: Number(group)
                        });
                    });
                    vm.period.participantGroups = participantGroups;
                    $uibModalInstance.close(vm.period);
                }
            } else {
                modalAlertService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See fields indicated below.";
                modalAlertService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }       
        }

        vm.cancel = function() {
            $uibModalInstance.dismiss('cancel');
        }

        //add watch for validation
        $scope.$watch('updateBlackoutPeriodForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.updateBlackoutPeriodForm = value;
            }
        });

        //broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.updateBlackoutPeriodForm);
        });

        $scope.$watch(function() {
            return vm.period.blackoutMethods.length;
            },
            function(newVal, oldVal) {
                vm.transactionTypesCheckbox = vm.period.blackoutMethods.length === blackoutMethods.length;
            });

        $scope.$watchCollection(function () {
            return vm.period.blackoutAssignment;
            },
            function(newVal, oldVal) {
                var trueCounter = 0;
                for (var key in vm.period.blackoutAssignment) {
                    if (vm.period.blackoutAssignment.hasOwnProperty(key) && key !== "allEquityHolders" && vm.period.blackoutAssignment[key]) {
                        trueCounter += 1;
                    }
                }
                vm.insiderGroupsCheckbox = trueCounter !== 0 && trueCounter === Object.keys(vm.period.blackoutAssignment).length -1; // skip allEquityHolders
            });

        $scope.$watchCollection(function () {
            return vm.departmentGroups.length;
            },
            function(newVal, oldVal) {
                vm.departmentsCheckbox = vm.departmentGroups.length === vm.securitySvc.securityOptions.departments.length;
            });

        $scope.$watchCollection(function () {
            return vm.titleGroups.length;
            },
            function (newVal, oldVal) {
                vm.titlesCheckbox = vm.titleGroups.length === vm.securitySvc.securityOptions.titles.length;
            });


        $scope.$watchCollection(function () {
            return vm.branchGroups.length;
            },
            function (newVal, oldVal) {
                vm.branchesCheckbox = vm.branchGroups.length === vm.securitySvc.securityOptions.branches.length;
            });

        $scope.$watchCollection(function () {
            return vm.sectionGroups.length;
            },
            function (newVal, oldVal) {
                vm.sectionsCheckbox = vm.sectionGroups.length === vm.securitySvc.securityOptions.sections.length;
            });

        $scope.$watchCollection(function () {
            return vm.experienceGroups.length;
            },
            function (newVal, oldVal) {
                vm.experienceGroupsCheckbox = vm.experienceGroups.length === vm.securitySvc.securityOptions.experienceGroups.length;
            });
    }
})();