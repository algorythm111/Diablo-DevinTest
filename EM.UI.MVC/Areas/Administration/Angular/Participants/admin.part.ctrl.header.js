(function () {
    angular.module("admin.participants")
    .controller("adminParticipantHeaderController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "$scope", "uiAlertsService", "$confirm", "$window", "$sessionStorage", "$localStorage", "$state", "$uibModal", "$q", "participantGatewaySvc"];
    function ctrlFn(participantSvc, $scope, uiAlertsService, $confirm, $window, $sessionStorage, $localStorage, $state, $uibModal, $q, participantGatewaySvc) {
        var me = this;
        //me.isLoading = false;
        me.isoCount = 0;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.saveFormAsOf = new Date();
        uiAlertsService.clearAlerts();
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];

        me.hideAction = false;
        //Hide the menus for ESPP PLan Admin role
        if (me.localStorage.roleId === 23) {
            me.hideAction = true;
        }
        
        

        me.currentState = $state;
        // TODO: update this to use state params
        var pathArray = $window.location.pathname.split('/');
        var equityholderId = pathArray.pop();

        me.freshlyCreated = false; // flag to control update message after a create

        me.isNewParticipant = isNewParticipant(equityholderId);
        if (me.isNewParticipant) {
            me.participantService.isnewppt = true;
        }

        if (equityholderId === "Detail") {
            me.participantService.loadDefaults();
        }
        else if (me.participantService.equityholderId !== equityholderId) {
            $scope.partDataInitalizedPromise = me.participantService.initializeData(equityholderId);
        }
        
        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index); 
        };
        
        //var deferredValue = $q.defer();
        if (equityholderId !== "Detail") {
            getActiveIsoCount();
        }

        //$q.all([promise1]).then(function () {
        //    me.isLoading = false;
        //    deferredValue.resolve();
        //});

        function getActiveIsoCount() {
            me.participantGateway.getActiveIsoCount(equityholderId)
            .then(function (result) {
                me.isoCount = result.data;
            }).catch(function (err) {
                console.log(err);
                me.isoCount = 0;
            });
        }

        me.storage = $sessionStorage;
        me.shouldExitAfterOperation = false;

        me.persistParticipant = function (shouldExit) {
            // clear errors
            uiAlertsService.clearAlerts();

            // check validation            
            var isValid = me.participantService.validationContext.isValid();
            
            var alert = {};
            if (isValid) {

                if (me.isNewParticipant) {
                    me.participantService.equityHolder.residentialAddress.addressType = 'residential';
                    me.participantService.equityHolder.businessAddress.addressType = 'work';
                    me.participantService.validationContext.persistTabErrors = false;
                    me.shouldExitAfterOperation = shouldExit;
                    alert.type = "info";
                    alert.message = "Saving...";
                    uiAlertsService.addNewAlert(alert);

                    me.createParticipant();

                } else {
                    // validate all as of date fields when update. They cannot be earlier than hire date.
                    var fieldTitles = [];
                    var isAllAsOfDatesValid = isValidAsOfDates(me.participantService.equityHolder, fieldTitles);
                    if (isAllAsOfDatesValid) {

                        me.participantService.equityHolder.residentialAddress.addressType = 'residential';
                        me.participantService.equityHolder.businessAddress.addressType = 'work';
                        me.participantService.validationContext.persistTabErrors = false;
                        me.shouldExitAfterOperation = shouldExit;
                        alert.type = "info";
                        alert.message = "Saving...";
                        uiAlertsService.addNewAlert(alert);

                        me.updateParticipant();
                    } else {

                        me.participantService.validationContext.persistTabErrors = true;
                        alert.type = "danger";
                        // as of date field erros. Note fieldTitles are not empty because it was set to true first. If it is false, there is at least one element in the array.
                        var errorMessage = fieldTitles.length > 1 ? "The as of dates of " : "The as of date of ";
                        for (var i = 0, m = fieldTitles.length; i < m; i++) {
                            if (i === m - 1) { // for the case where there is only one, and for the last concatenation
                                errorMessage += fieldTitles[i];
                            } else {
                                errorMessage += fieldTitles[i] + ", ";
                            }
                        }
                        var hireDateFormatted = (me.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf.getMonth() + 1) +
                            '/' +
                            me.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf.getDate() +
                            '/' +
                            me.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf.getFullYear();
                        errorMessage += " cannot be earlier than the effective date " + hireDateFormatted + ".";
                        alert.message = errorMessage;
                        uiAlertsService.addNewAlert(alert);
                        $scope.$broadcast("manualValidation", true);
                    }
                }
                  
            } else {
                me.participantService.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        me.updateParticipant = function () {
            me.participantService.isInitialized.initialized = false;

            var combinedParticipant = {};
            combinedParticipant = me.participantService.equityHolder;
            if (combinedParticipant.equityHolderCompanyInfo.isOver10PercentOwner) {
                combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 10.5;
            } else {
                combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 0;
            }
            //combinedParticipant.equityHolderCompanyInfo.taxEntityID = matchTaxEntityId(combinedParticipant.equityHolderCompanyInfo.taxEntityID);

            var promise = me.participantService.updateParticipant(combinedParticipant);
            promise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                // totango tacking
                if (useTotango) {
                    totango.track("Update Participant", totangoModules.participant);
                    if (me.participantService.equityHolder.equityHolderCompanyInfo.status &&
                            me.participantService.equityHolder.equityHolderCompanyInfo.status.toUpperCase() === "TERMINATED" &&
                            me.participantService.participantLoadedStatus.toUpperCase() === "ACTIVE") {
                        totango.track("Processing Termination", totangoModules.participant);
                    }
                }

                if (me.shouldExitAfterOperation) {
                    if (hasNoId()) {
                        window.location.href = './Index';
                    } else {
                        window.location.href = '../Index';
                    }
                }
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);

                // the code below could be replaced by querying the participant data after saving
                var latestEquityHolderCompanyInfo = me.participantService.equityHolder.equityHolderCompanyInfo;
                if (latestEquityHolderCompanyInfo.status === "Active") {
                    me.participantService.statusReportButtonLabel = "TERMINATION PREVIEW";
                } else {
                    me.participantService.statusReportButtonLabel = "CLOSING STATEMENT";
                }

                me.participantService.latestStatus = latestEquityHolderCompanyInfo.status;
                me.participantService.latestStatusAsOf = new Date(latestEquityHolderCompanyInfo.statusAsOf);

                // This takes care of the case that the participant was never terminated and now is terminated. The statusAsOf field should never be disabled.
                if (latestEquityHolderCompanyInfo.status === "Terminated") {
                    me.participantService.neverBeTerminated = false;
                }
                me.participantService.isEmployee = me.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Employee";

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
                me.participantService.isInitialized.initialized = true;
            });
        }

        me.createParticipant = function () {
            me.participantService.isInitialized.initialized = false;

            var combinedParticipant = {};
            combinedParticipant = me.participantService.equityHolder;
            if (combinedParticipant.equityHolderCompanyInfo.isOver10PercentOwner) {
                combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 10.5;
            } else {
                combinedParticipant.equityHolderCompanyInfo.ownershipPercent = 0;
            }
            //combinedParticipant.equityHolderCompanyInfo.taxEntityID = matchTaxEntityId(combinedParticipant.equityHolderCompanyInfo.taxEntityID);
            combinedParticipant.equityHolderCompanyInfo.statusAsOf = combinedParticipant.equityHolderCompanyInfo.hireDate;


            var promise = me.participantService.createParticipant(combinedParticipant);
            promise.then(function result(resp) {
                if (!resp.successful) {
                    uiAlertsService.createErrorAlert(resp.errors[0]);
                    return;
                }

                // totango tacking
                if (useTotango) {
                    totango.track("Add Participant", totangoModules.participant);
                }
               

                if (me.shouldExitAfterOperation) {
                    window.location.href = './Index';
                }
               
                var alert = {};
                if (me.freshlyCreated) {
                    alert.message = "Update successful";
                } else {
                    alert.message = "Participant created successfully";
                    if (resp.createdIds !== 'undefined' && resp.createdIds[0] !== 'undefined' && !isNaN(resp.createdIds[0]))
                        window.location.href = '/em/Administration/Participants/Detail/' + resp.createdIds[0] + "#/Profile";
                }

                me.participantService.equityHolderId = resp.createdEquityHolderId;
                me.participantService.equityHolder.id = resp.createdEquityHolderId;
                me.participantService.equityHolder.displayName = me.participantService.equityHolder.lastName + ', ' + me.participantService.equityHolder.firstName;
                me.freshlyCreated = true;
                me.isNewParticipant = false;
                me.participantService.isnewppt = false;
                
                alert.type = "success";
                uiAlertsService.addNewAlert(alert);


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
                me.participantService.isInitialized.initialized = true;

            });
        }
        
        $scope.showEmploymentChangeAlert = function (value) {
            uiAlertsService.clearAlerts();
            
            if (me.isoCount > 0) {
                var uibModalInsance = $uibModal.open({
                    templateUrl:"/em/Areas/Administration/Angular/Participants/admin.part.modal.employmentRelationConfirm.html",
                    controller: "employmentRelationConfirmController",
                    controllerAs: "ctrl",
                    size: "sm"
                });
                uibModalInsance.result.then(function (result) {
                    if (result && value === "save")
                        me.persistParticipant(false);
                    if (result && value === "saveandexit")
                        me.persistParticipant(true);
                });
            }
        }

        me.saveParticipant = function () {
            if (me.participantService.latestStatus !== 'Terminated' && me.participantService.equityHolder.equityHolderCompanyInfo.status === "Terminated") {
                var uibModalInsance = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Participants/admin.part.modal.cancellationNotificaton.html",
                    controller: "cancellationNotification",
                    controllerAs: "ctrl",
                    size: "RS-delete-events"
                });
                uibModalInsance.result.then(function (result) {
                    if (result) {
                        if (me.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Non-Employee" && me.participantService.isEmployee && me.isoCount > 0) {
                            $scope.showEmploymentChangeAlert("save");
                        } else {
                            me.persistParticipant(false);
                        }
                    }
                });
            } else {
                if (me.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Non-Employee" && me.participantService.isEmployee && me.isoCount > 0) {
                    $scope.showEmploymentChangeAlert("save");
                } else {
                    me.persistParticipant(false);
                }
            }
        };

        me.saveParticipantAndExit = function () {
            if (me.participantService.latestStatus !== 'Terminated' && me.participantService.equityHolder.equityHolderCompanyInfo.status === "Terminated") {
                var uibModalInsance = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Participants/admin.part.modal.cancellationNotificaton.html",
                    controller: "cancellationNotification",
                    controllerAs: "ctrl",
                    size: "RS-delete-events"
                });
                uibModalInsance.result.then(function (result) {
                    if (result) {
                        if (me.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Non-Employee" && me.participantService.isEmployee && me.isoCount > 0) {
                            $scope.showEmploymentChangeAlert("saveandexit");
                        } else {
                            me.persistParticipant(true);
                        }
                    }
                });
            } else {
                if (me.participantService.equityHolder.equityHolderCompanyInfo.relationship === "Non-Employee" && me.participantService.isEmployee && me.isoCount > 0) {
                    $scope.showEmploymentChangeAlert("saveandexit");
                } else {
                    me.persistParticipant(true);
                }
            }
        };

        me.exit = function () {

            if (hasNoId()) {
                window.location.href = './Index';
            } else {
                window.location.href = '../Index';
            }           
        }

        me.viewGrants = function () {
            me.storage["participant_ids"] = [equityholderId];
            window.location.href = "/em/Administration/Grants/Index";
        }

        me.viewTransactions = function () {
            me.storage["participant_ids"] = [equityholderId];
            window.location.href = "/em/Administration/Transactions/Index";
        }

        me.actionList = [
            {
                displayName: "Save",
                action: me.saveParticipant,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.saveParticipantAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit
            },
            {
                displayName: "View Grants",
                action: me.viewGrants,
                disabled: isNaN(equityholderId),
                hide: me.hideAction

            },
            {
                displayName: "View Transactions",
                action: me.viewTransactions,
                disabled: isNaN(equityholderId),
                hide: me.hideAction
            }
        ];

        function isValidAsOfDates(equityHolder, fieldTitles) {

            var isValidAsOfDate = true;
            var equityHolderHolderInfo = equityHolder.equityHolderInfo;
            var equityHolderCompanyInfo = equityHolder.equityHolderCompanyInfo;

            equityHolderCompanyInfo.earliestHireStatusAsOf.setHours(0, 0, 0, 0);
            var earliestHireStatusTime = equityHolderCompanyInfo.earliestHireStatusAsOf.getTime();

            // for profile tab
            var compensationSourceAsOf = equityHolderHolderInfo.compensationSourceAsOf;
            if (compensationSourceAsOf) {
                compensationSourceAsOf.setHours(0, 0, 0, 0);
                if (compensationSourceAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Compensation Source");
                    isValidAsOfDate = false;
                }
            }

            var citizenshipAsOf = equityHolderHolderInfo.citizenshipAsOf;
            if (citizenshipAsOf) {
                citizenshipAsOf.setHours(0, 0, 0, 0);
                if (citizenshipAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Citizenship");
                    isValidAsOfDate = false;
                }
            }

            var exerciseTaxTreatmentAsOf = equityHolderHolderInfo.exerciseTaxTreatmentAsOf;
            if (exerciseTaxTreatmentAsOf) {
                exerciseTaxTreatmentAsOf.setHours(0, 0, 0, 0);
                if (exerciseTaxTreatmentAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Exercise Tax Treatment");
                    isValidAsOfDate = false;
                }
            }

            var homeCountryAsOf = equityHolderHolderInfo.homeCountryAsOf;
            if (homeCountryAsOf) {
                homeCountryAsOf.setHours(0, 0, 0, 0);
                if (homeCountryAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Home Country");
                    isValidAsOfDate = false;
                }
            }

            var hostCountryAsOf = equityHolderHolderInfo.hostCountryAsOf;
            if (hostCountryAsOf) {
                hostCountryAsOf.setHours(0, 0, 0, 0);
                if (hostCountryAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Host Country");
                    isValidAsOfDate = false;
                }
            }

            var expatriateTaxStatusAsOf = equityHolderHolderInfo.expatriateTaxStatusAsOf;
            if (expatriateTaxStatusAsOf) {
                expatriateTaxStatusAsOf.setHours(0, 0, 0, 0);
                if (expatriateTaxStatusAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Expatriate Tax Status");
                    isValidAsOfDate = false;
                }
            }

            var annualSalaryAsOf = equityHolderHolderInfo.annualSalaryAsOf;
            if (annualSalaryAsOf) {
                annualSalaryAsOf.setHours(0, 0, 0, 0);
                if (annualSalaryAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Annual Salary");
                    isValidAsOfDate = false;
                }
            }

            var statusAsOf = equityHolderCompanyInfo.statusAsOf;
            statusAsOf.setHours(0, 0, 0, 0);
            if (statusAsOf.getTime() < earliestHireStatusTime) {
                if (!(me.participantService.equityHolder.equityHolderCompanyInfo.status === 'Active' && me.participantService.neverBeTerminated)) {
                    fieldTitles.push("Status");
                    isValidAsOfDate = false;
                }
            } 
            
            var relationshipAsOf = equityHolderHolderInfo.relationshipAsOf;
            if (relationshipAsOf) {
                relationshipAsOf.setHours(0, 0, 0, 0);
                if (relationshipAsOf.getTime() < earliestHireStatusTime) {
                    fieldTitles.push("Relationship");
                    isValidAsOfDate = false;
                }
            }

            // for employment tab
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
            var pathId = currentPathArray.pop();
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }

        function matchTaxEntityId(taxEntityCode) {
            var matchedId = 0;
            me.participantService.options.taxEntities.forEach(function(tax) {
                if (tax.value === taxEntityCode) {
                    matchedId = tax.id;
                }
            });

            return matchedId;
        }
    }
})();