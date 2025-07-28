(function () {
    angular.module("admin.participants")
        .service("participantSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["participantGatewaySvc", "gatewaySvc", "$q", "$localStorage", "roleEnum", "$state", "$rootScope"];



    function svcFn(participantGatewaySvc, gatewaySvc, $q, $localStorage, roleEnum, $state, $rootScope: ng.IRootScopeService) {

        var me = this;
        me.participantGateway = participantGatewaySvc;

        // we track which plan ID we are on
        me.equityHolderId = 0;

        // tracking whether we're a new participant or not
        me.isnewppt = false;

        // keeps track of loaded value for Totango 
        me.participantLoadedStatus = "";
        me.applyRetirementDatetoAllGrants = false;
        me.applyTaxRetirementDatetoAllGrants = false;
        // data structures of the whole participant
        me.isInitialized = { initialized: false };
        me.equityHolder = {};
        me.mobilityAddressList = [];
        initializeEmptyEquityHolder();
        me.options = {};
        me.currencies = [];
        me.compensationCurrency = "";
        me.taxItemOptions = [];
        clearOptions();

        // contact options for UI. 
        me.contactOptions = {};
        me.contactOptions.addressStates = [];
        me.contactOptions.addressDistricts = [];
        me.contactOptions.addressCountries = [];
        me.contactOptions.workAddressStates = [];
        me.contactOptions.workAddressDistricts = [];
        me.contactOptions.workAddressCountries = [];
        me.participantAtributes = [];
        me.oldEquityHolderAttributes = [];
        // shared validation context
        me.validationContext = {};
        me.validationContext.activeForm = "Profile"; // which form are we looking at?
        me.validationContext.persistTabErrors = false; // should the tabs stay an ugly red due to errors?
        me.validationContext.profileForm = true;
        me.validationContext.employmentForm = true;
        me.validationContext.contactForm = true;
        me.validationContext.beneficiariesForm = true;
        me.validationContext.taxForm = true;
        me.validationContext.compensationForm = true;
        me.validationContext.piuTaxDistributionsForm = true;
        me.validationContext.isValid = function () {
            return me.validationContext.profileForm
                && me.validationContext.employmentForm
                && me.validationContext.contactForm
                && me.validationContext.beneficiariesForm
                && me.validationContext.taxForm
                && me.validationContext.compensationForm
                && me.validationContext.piuTaxDistributionsForm;
        }

        // statusAsOf buffer. Since statusAsOf is used for status Active and Terminated, we need a buffer to store the latest saved statusAsOf info when changing the UI. 
        me.latestStatus = "";
        me.latestStatusAsOf = null;

        // we only disable the statusAsOf field when the participant has not ever been terminated.
        me.neverBeTerminated = true;

        // If onboarding set to on will show Account Acivation Setting
        me.isOnboardingFeatureEnabled = $localStorage.userProfileLocal.onBoardingEnabled;

        // termination review / closing statment button text. Default is TERMINATION PREVIEW, used for create.
        me.statusReportButtonLabel = "TERMINATION PREVIEW";

        me.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        me.accessRestrictionConfigurations = $localStorage.userProfileLocal.accessRestrictionConfigurations;


        // api calls
        me.getParticipantList = function (pageSize, pageNum, asOfDate, filters, sort) {
            var participantListPromise = me.participantGateway.getParticipantListPromise(pageSize, pageNum, asOfDate, filters, sort);
            return participantListPromise;
        }

        me.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantPromise = me.participantGateway.getParticipant(equityHolderId, asOfDate);
            return getParticipantPromise;
        }

        me.getParticipantAdvisor = function (equityHolderId) {
            var getParticipantAdvisorPromise = me.participantGateway.getParticipantAdvisor(equityHolderId);
            return getParticipantAdvisorPromise;
        }

        me.bulkUpdate = function (dto) {
            var bulkUpdatePromise = me.participantGateway.bulkUpdate(dto);
            return bulkUpdatePromise;
        }

        me.getOptions = function () {
            var getOptionsPromise = me.participantGateway.getOptions();
            return getOptionsPromise;
        }

        me.updateParticipant = function (participant) {
            var updatePromise = me.participantGateway.updateParticipant(participant, me.applyRetirementDatetoAllGrants, me.applyTaxRetirementDatetoAllGrants);
            return updatePromise;
        }


        me.createParticipant = function (participant) {
            var createPromise = me.participantGateway.createParticipant(participant);
            return createPromise;
        }

        me.deleteParticipant = function (equityHolderId) {
            var deletePromise = me.participantGateway.deleteParticipant(equityHolderId);
            return deletePromise;
        }

        me.deleteParticipants = function (equityHolderIds: number[]) {
            var deletePromise = me.participantGateway.deleteParticipants(equityHolderIds);
            return deletePromise;
        }

        me.deleteContact = function (id: number) {
            var deletePromise = me.participantGateway.deleteContact(id);
            return deletePromise;
        }

        me.getCompensationHistory = function (equityHolderId) {
            var getCompensationHistoryPromise = me.participantGateway.getCompensationHistory(equityHolderId);
            return getCompensationHistoryPromise;
        }

        me.getTaxDistributions = function (equityHolderId) {
            return me.participantGateway.getTaxDistributions(equityHolderId);
        }

        me.createTaxDistribution = function (taxDistribution) {
            return me.participantGateway.createTaxDistribution(me.equityHolderId, taxDistribution);
        }

        me.updateTaxDistribution = function (taxDistribution) {
            return me.participantGateway.updateTaxDistribution(me.equityHolderId, taxDistribution);
        }

        me.deleteTaxDistributions = function (taxDistributions) {
            return me.participantGateway.deleteTaxDistributions(me.equityHolderId, taxDistributions.map(d => d.id));
        }

        me.getTaxWithholdingHistory = function (equityHolderId) {
            var getTaxWithholdingHistoryPromise = me.participantGateway.getTaxWithholdingHistory(equityHolderId);
            return getTaxWithholdingHistoryPromise;
        }

        me.saveTaxWithholding = function (withholding, columnField, oldValue) {
            var savePromise = me.participantGateway.saveTaxWithholding(me.equityHolderId, withholding, columnField, oldValue);
            return savePromise;
        }

        me.deleteTaxWithholding = function (withholdingId, equityHolderId, taxYear, ytdAmount) {
            var deletePromise = me.participantGateway.deleteTaxWithholding(withholdingId, equityHolderId, taxYear, ytdAmount);
            return deletePromise;
        }

        me.saveCompensationEntry = function (compensation) {
            var savePromise = me.participantGateway.saveCompensationEntry(me.equityHolderId, compensation);
            return savePromise;
        }

        me.saveBrokerageInformation = function (participantAdvisor) {
            const savePromise = me.participantGateway.saveBrokerageInformation(me.equityHolderId, participantAdvisor);
            return savePromise;
        }

        me.saveLongSharesInformation = function (longShares) {
            const savePromise = me.participantGateway.saveLongSharesInformation(me.equityHolderId, longShares);
            return savePromise;
        }

        me.getTaxItemList = function () {
            var getTaxItemListPromise = me.participantGateway.getTaxItemList();
            return getTaxItemListPromise;
        }

        me.getSimpleTaxItemList = function () {
            var getPromise = me.participantGateway.getSimpleTaxItemList();
            return getPromise;
        }

        me.getLookUpCategoryValues = function (categoryId: number, searchText?: string, limit?: number) {
            var getLookUpCategoryValuesPromise = me.participantGateway.getLookUpCategoryValues(categoryId, searchText, limit);
            return getLookUpCategoryValuesPromise;
        }

        me.getIsFeatureEnabled = function (featureCode) {
            var getPromise = me.participantGateway.getIsFeatureEnabled(featureCode);
            return getPromise;
        }

        me.getAllGrantsWithOutstandingSharesList = function (equityHolderId: number) {
            const filters = {
                equityHolderId: [equityHolderId],
                shareBalance: [">", 0],
                grantStatus: ["Active", "Repriced"],
            } as uic.types.IFilters;
            const sort = {
                sortColumn: "grantDate",
                sortDescending: true,
            } as uic.types.ISort;
            return me.participantGateway.getAllGrantsList(0, 0, 0, new Date(), filters, sort, true);
        }

        me.getIsMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
        }


        me.setCompensationCurrency = function (countryName, currencies) {
            me.compensationCurrency = currencies[countryName.toLowerCase()];
            $rootScope.$broadcast('compensationCurrency', me.compensationCurrency);
        }

        me.isComponentMasked = (componentName) => {
            return me.maskingRestrictions.includes(componentName);
        }

        function hasNoId() {
            let currentPathArray = window.location.pathname.split('/');
            let pathId = Number(currentPathArray.pop());
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }

        // data initialization
        var initializeEquityHolder = function () {
            var asOfDate = new Date();
            var getEquityHolderPromise = me.getParticipant(me.equityHolderId, asOfDate)
                .catch((error) => {
                    if (error.status === 401) {
                        console.log(error.status);
                        if (hasNoId()) {
                            window.location.href = './Index';
                        } else {
                            window.location.href = '../Index';
                        }
                    }
                });
            getEquityHolderPromise.then(function (result) {

                me.equityHolder = angular.copy(result);

                me.oldEquityHolderAttributes = me.equityHolder.equityHolderAttributes;
                if (!me.equityHolder.equityHolderInfo) {
                    me.equityHolder.equityHolderInfo = {};
                }
                if (!me.equityHolder.equityHolderCompanyInfo) {
                    me.equityHolder.equityHolderCompanyInfo = {};
                }
                if (me.equityHolder.equityHolderCompanyInfo.status) {
                    me.participantLoadedStatus = me.equityHolder.equityHolderCompanyInfo.status;
                }

                if (me.equityHolder.equityHolderAttributes) {
                    me.equityHolderAttributes = me.equityHolder.equityHolderAttributes.map(pa => {
                        return {
                            ...pa,
                            asOfDate: pa.asOfDate !== undefined ? new Date(pa.asOfDate) : '',
                            isDirty: false
                        };
                    });
                }
                resetAsOfDates();

                // If there is no user codes labels then defines the default labels
                if (angular.isDefined(result.equityHolderBrokerData.userCodes) && result.equityHolderBrokerData.userCodes != null) {
                    var userCodes = [];
                    for (var i = 1; i <= 12; i++) {
                        var codeItem = null;
                        for (var k = 0; k < result.equityHolderBrokerData.userCodes.length; k++) {
                            if (result.equityHolderBrokerData.userCodes[k].objectKey && result.equityHolderBrokerData.userCodes[k].objectKey.indexOf("USERCODE" + i) > -1) {
                                codeItem = result.equityHolderBrokerData.userCodes[k];
                                break;
                            }
                        }
                        if (codeItem === null) {
                            codeItem = { objectKey: "USERCODE" + i, controlType: "text", isChecked: false, isRequired: false, objectValue: "PARTICIPANT FIELD " + i };
                        }
                        userCodes.push(codeItem);
                    }
                    me.equityHolder.equityHolderBrokerData.userCodes = userCodes;
                }

                if (angular.isDefined(result.dateOfBirth) && result.dateOfBirth !== null) {
                    me.equityHolder.dateOfBirth = new Date(result.dateOfBirth);
                }
                if (angular.isDefined(result.participantRetEligibilityDate) && result.participantRetEligibilityDate !== null) {
                    me.equityHolder.participantRetEligibilityDate = new Date(result.participantRetEligibilityDate);
                }
                if (angular.isDefined(result.retirementEligibilityDate) && result.retirementEligibilityDate !== null) {
                    me.equityHolder.retirementEligibilityDate = new Date(result.retirementEligibilityDate);
                }
                if (angular.isDefined(result.taxationREDate) && result.taxationREDate !== null) {
                    me.equityHolder.taxationREDate = new Date(result.taxationREDate);
                }
                if (angular.isDefined(result.asOfDate) && result.asOfDate !== null) {
                    me.equityHolder.asOfDate = new Date(result.asOfDate);
                }
                if (angular.isDefined(result.equityHolderCompanyInfo.hireDate) && result.equityHolderCompanyInfo.hireDate !== null) {
                    me.equityHolder.equityHolderCompanyInfo.hireDate = new Date(result.equityHolderCompanyInfo.hireDate);
                    me.equityHolder.equityHolderCompanyInfo.hireDateAsOf = new Date(result.equityHolderCompanyInfo.hireDate);
                }
                if (angular.isDefined(result.equityHolderCompanyInfo.terminationDate) && result.equityHolderCompanyInfo.terminationDate !== null) {
                    me.equityHolder.equityHolderCompanyInfo.terminationDate = new Date(result.equityHolderCompanyInfo.terminationDate);
                }
                if (angular.isDefined(result.equityHolderCompanyInfo.relationshipAsOf) && result.equityHolderCompanyInfo.relationshipAsOf !== null) {
                    me.equityHolder.equityHolderCompanyInfo.relationshipAsOf = new Date(result.equityHolderCompanyInfo.relationshipAsOf);
                }

                if (me.equityHolder.equityHolderCompanyInfo.status === "Transferred" || me.equityHolder.equityHolderCompanyInfo.status === "Leave of Absence") {
                    me.equityHolder.equityHolderCompanyInfo.status = "Active";
                }

                // set status as of date (dates here are not nullable, so we can check the for empty string of the status)
                if (result.equityHolderInfo.compensationSource) {
                    me.equityHolder.equityHolderInfo.compensationSourceAsOf = new Date(result.equityHolderInfo.compensationSourceAsOf);
                }

                if (result.equityHolderInfo.citizenship) {
                    me.equityHolder.equityHolderInfo.citizenshipAsOf = new Date(result.equityHolderInfo.citizenshipAsOf);
                }

                if (result.equityHolderInfo.exerciseTaxTreatment) {
                    me.equityHolder.equityHolderInfo.exerciseTaxTreatmentAsOf = new Date(result.equityHolderInfo.exerciseTaxTreatmentAsOf);
                }

                if (result.equityHolderInfo.homeCountry) {
                    me.equityHolder.equityHolderInfo.homeCountryAsOf = new Date(result.equityHolderInfo.homeCountryAsOf);
                }

                if (result.equityHolderInfo.hostCountry) {
                    me.equityHolder.equityHolderInfo.hostCountryAsOf = new Date(result.equityHolderInfo.hostCountryAsOf);
                }

                if (angular.isDefined(result.equityHolderInfo.annualSalary)) { // this is number
                    me.equityHolder.equityHolderInfo.annualSalaryAsOf = new Date(result.equityHolderInfo.annualSalaryAsOf);
                }

                if (result.equityHolderInfo.taxGroup) {
                    me.equityHolder.equityHolderInfo.taxGroupAsOf = new Date(result.equityHolderInfo.taxGroupAsOf);
                }

                if (result.equityHolderInfo.expatriateTaxStatus) {
                    me.equityHolder.equityHolderInfo.expatriateTaxStatusAsOf = new Date(result.equityHolderInfo.expatriateTaxStatusAsOf);
                }

                if (result.equityHolderInfo.is10b51) {
                    me.equityHolder.equityHolderInfo.is10b51AsOf = new Date(result.equityHolderInfo.is10b51AsOf);
                }
                if (result.equityHolderInfo.isMobileTaxGroup) {
                    me.equityHolder.equityHolderInfo.isMobileTaxGroupAsOf = new Date(result.equityHolderInfo.isMobileTaxGroupAsOf);
                }

                // set employment info dates (dates here are nullable, so we can check the existence of dates)
                // this is a different logic and design from above, but result should be the same.
                if (angular.isDefined(result.equityHolderCompanyInfo.titleAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.titleAsOf = new Date(result.equityHolderCompanyInfo.titleAsOf);
                }

                if (angular.isDefined(result.equityHolderCompanyInfo.departmentAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.departmentAsOf = new Date(result.equityHolderCompanyInfo.departmentAsOf);
                }

                if (angular.isDefined(result.equityHolderCompanyInfo.branchAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.branchAsOf = new Date(result.equityHolderCompanyInfo.branchAsOf);
                }

                if (angular.isDefined(result.equityHolderCompanyInfo.sectionAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.sectionAsOf = new Date(result.equityHolderCompanyInfo.sectionAsOf);
                }

                if (angular.isDefined(result.equityHolderCompanyInfo.subsidiaryAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.subsidiaryAsOf = new Date(result.equityHolderCompanyInfo.subsidiaryAsOf);
                }

                if (angular.isDefined(result.equityHolderCompanyInfo.taxEntityIDAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.taxEntityIDAsOf = new Date(result.equityHolderCompanyInfo.taxEntityIDAsOf);
                }

                if (angular.isDefined(result.equityHolderCompanyInfo.experienceGroupAsOf)) {
                    me.equityHolder.equityHolderCompanyInfo.experienceGroupAsOf = new Date(result.equityHolderCompanyInfo.experienceGroupAsOf);
                }

                //to Track the employment relationship change
                me.isEmployee = me.equityHolder.equityHolderCompanyInfo.relationship === "Employee";

                // load the mandadtory dates
                // TODO: we will find out if we need to loop the result.data only to get the latest status and statusAsOf, because all it does is to get the last element of result.data...
                me.participantGateway.getStatusHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.status = item.value;
                        me.equityHolder.equityHolderCompanyInfo.statusAsOf = asOf;
                    });

                    if (result.data.length > 0) {
                        me.neverBeTerminated = result.data.length === 1;
                        // set the earliest hire date here. It will be passed back to the backend for validation
                        me.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf = new Date(result.data[0].asOfDate);

                        var latestStatusHistory = result.data[result.data.length - 1];
                        me.latestStatus = latestStatusHistory.value;
                        me.latestStatusAsOf = new Date(latestStatusHistory.asOfDate);

                        if (me.latestStatus === "Active") {
                            me.statusReportButtonLabel = "TERMINATION PREVIEW";
                            me.hasTerminated = false;
                        } else {
                            me.statusReportButtonLabel = "CLOSING STATEMENT";
                            me.hasTerminated = true;

                            var terminationTypeId = latestStatusHistory.customData.find(o => o.name === 'TerminationTypeId').value;
                            me.equityHolder.equityHolderCompanyInfo.terminationTypeId = parseInt(terminationTypeId, 10);
                        }
                    }
                });
                me.participantGateway.getBlackoutInsiderHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.isBlackoutInsider = item.value === 'true';
                        me.equityHolder.equityHolderCompanyInfo.isBlackoutInsiderAsOf = asOf;
                    });
                });
                me.participantGateway.getIsOfficerHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.isOfficer = item.value === 'true';
                        me.equityHolder.equityHolderCompanyInfo.isOfficerAsOf = asOf;
                    });
                });
                me.participantGateway.getIsSection16InsiderHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.isSection16Insider = item.value === 'true';
                        me.equityHolder.equityHolderCompanyInfo.isSection16InsiderAsOf = asOf;
                    });
                });
                me.participantGateway.getIsNamedExecutiveHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.isNamedExecutive = item.value === 'true';
                        me.equityHolder.equityHolderCompanyInfo.isNamedExecutiveAsOf = asOf;
                    });
                });
                me.participantGateway.getIsOver10PercentOwnerHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.isOver10PercentOwner = item.value === 'true';
                        me.equityHolder.equityHolderCompanyInfo.isOver10PercentOwnerAsOf = asOf;
                    });
                });
                me.participantGateway.getIsDirectorHistory(me.equityHolderId).then(function (result) {
                    result.data.forEach(function (item) {
                        var asOf = new Date(item.asOfDate);
                        me.equityHolder.equityHolderCompanyInfo.isDirector = item.value === 'true';
                        me.equityHolder.equityHolderCompanyInfo.isDirectorAsOf = asOf;
                    });
                });
                me.setCompensationCurrency(me.equityHolder.equityHolderInfo.compensationSource, me.currencies);

            });
            return getEquityHolderPromise;
        }

        var tempComp = [];
        var initializeCompensation = function () {

            var compensationPromise = me.getCompensationHistory(me.equityHolderId);
            compensationPromise.then(function (result2) {
                tempComp = result2.data;
            });
            return compensationPromise;
        }

        var tempTaxDistributions = [];
        var initializeTaxDistributions = function () {
            return me.getTaxDistributions(me.equityHolderId)
                .then(function (result) {
                    tempTaxDistributions = result.data;
                });
        }

        var tempParticipantAdvisor: any = {};
        var initializeBrokerageInformation = function () {
            if ($localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor) {
                var ParticipantAdvisorPromise = me.getParticipantAdvisor(me.equityHolderId);
                ParticipantAdvisorPromise.then(function (result3) {
                    if (result3.id != 0) {
                        var dateOpenedasOf = result3.hasOwnProperty("dateOpened") ? new Date(result3.dateOpened) : null;
                        var dateClosedasof = result3.hasOwnProperty("dateClosed") ? new Date(result3.dateClosed) : null;
                        tempParticipantAdvisor = result3;
                        tempParticipantAdvisor.dateOpened = dateOpenedasOf;
                        tempParticipantAdvisor.dateClosed = dateClosedasof;
                    }
                    else {
                        tempParticipantAdvisor = result3;
                    }

                });
                return ParticipantAdvisorPromise;
            }
        }

        var tempTaxWithholdings = [];
        var initializeWithholdings = function () {
            var taxPromise = me.getTaxWithholdingHistory(me.equityHolderId);
            taxPromise.then(function (result2) {
                tempTaxWithholdings = result2.data;
            });
            return taxPromise;
        }

        var initializeTaxItemOptions = function () {
            var taxPromise = me.getSimpleTaxItemList();
            taxPromise.then(function (result) {
                me.taxItemOptions = result.data;
            });
            return taxPromise;
        }

        var initializeOptions = function (isBulkEdit = false) {
            var optionsPromise = me.getOptions();
            optionsPromise.then(function (result) {
                me.options.citizenship = gatewaySvc.propToArray(result.citizenship);
                me.options.expatriateTaxStatuses = gatewaySvc.propToArray(result.expatriateTaxStatuses);
                me.options.compensationSources = gatewaySvc.propToArray(result.compensationSources);
                me.options.exerciseTaxTreatments = gatewaySvc.propToArray(result.exerciseTaxTreatments);
                me.options.homeCountries = gatewaySvc.propToArray(result.homeCountries);
                me.options.hostCountries = gatewaySvc.propToArray(result.hostCountries);
                me.options.titles = gatewaySvc.propToArray(result.titles);
                me.options.terminationTypes = gatewaySvc.propToArray(result.terminationTypes);
                me.options.departments = gatewaySvc.propToArray(result.departments);
                me.options.beneficiaries = gatewaySvc.propToArray(result.beneficiaries);
                me.options.branches = gatewaySvc.propToArray(result.branches);
                me.options.sections = gatewaySvc.propToArray(result.sections);
                me.options.subsidiaries = gatewaySvc.propToArray(result.subsidiaries);
                me.options.taxEntities = gatewaySvc.propToArray(result.taxEntities);
                me.options.experienceGroups = gatewaySvc.propToArray(result.experienceGroups);
                me.options.securityHolderCategories = gatewaySvc.propToArray(result.securityHolderCategories);
                me.options.relationships = gatewaySvc.propToArray(result.relationships);
                me.options.statuses = gatewaySvc.propToArray(result.statuses);
                me.currencies = result.countryCurrency;
                me.options.accountType = gatewaySvc.propToArray(result.accountType).map(function (a) {
                    if (typeof a.id === "string") {
                        a.id = a.id.toUpperCase();
                        return a;
                    }
                });
                me.options.accountAssociation = gatewaySvc.propToArray(result.accountAssociation).map(function (a) {
                    if (typeof a.id === "string") {
                        a.id = a.id.charAt(0).toUpperCase() + a.id.slice(1);
                        return a;
                    }
                });


                me.options.citizenship.unshift({ id: 0, value: "" });
                me.options.expatriateTaxStatuses.unshift({ id: 0, value: "" });
                me.options.compensationSources.unshift({ id: 0, value: "--None--" });
                if (isBulkEdit)
                    me.options.exerciseTaxTreatments.unshift({ id: 0, value: "" });
                me.options.homeCountries.unshift({ id: 0, value: "" });
                me.options.hostCountries.unshift({ id: 0, value: "" });
                me.options.titles.unshift({ id: 0, value: "" });
                me.options.terminationTypes.unshift({ id: 0, value: "" });
                me.options.departments.unshift({ id: 0, value: "" });
                me.options.branches.unshift({ id: 0, value: "" });
                me.options.sections.unshift({ id: 0, value: "" });
                me.options.subsidiaries.unshift({ id: 0, value: "" });
                me.options.taxEntities.unshift({ id: 0, value: "" });
                me.options.experienceGroups.unshift({ id: 0, value: "" });
                me.options.securityHolderCategories.unshift({ id: 0, value: "" });
                me.setCompensationCurrency(me.equityHolder.equityHolderInfo.compensationSource, me.currencies);
            });
            return optionsPromise;
        }

        function initializeContactOptions() {
            var deferred = $q.defer();
            var statesPromise = me.getLookUpCategoryValues(1);
            var countriesPromise = me.getLookUpCategoryValues(6);
            var districtsPromise = me.getLookUpCategoryValues(22);
            $q.all([statesPromise, countriesPromise, districtsPromise]).then(function (results) {
                var addressStates = _.sortBy(results[0].data.lookupValues, 'description');
                var addressCountries = _.sortBy(results[1].data.lookupValues, 'description');
                var addressDistricts = _.sortBy(results[2].data.lookupValues, 'value');

                me.options.addressStates = angular.copy(addressStates);
                me.options.addressDistricts = angular.copy(addressDistricts);
                me.options.addressCountries = angular.copy(addressCountries);

                // init contact options
                me.contactOptions.addressStates = angular.copy(addressStates);
                me.contactOptions.addressDistricts = angular.copy(addressDistricts);
                me.contactOptions.addressCountries = angular.copy(addressCountries);
                me.contactOptions.workAddressStates = angular.copy(addressStates);
                me.contactOptions.workAddressDistricts = angular.copy(addressDistricts);
                me.contactOptions.workAddressCountries = angular.copy(addressCountries);
                me.updateDropdownsBasedOnSelection();
                me.updateWorkAddressDropdowns();

                deferred.resolve();
                return deferred.promise;
            }, function () {
                deferred.reject();
                return deferred.promise;
            });
        }

        var taxGroupsOptionsCache = [] as LookupValue[];
        function cacheTaxGroupsForEmptySearchTerm() {
            return getAvailableTaxGroups().then(x => taxGroupsOptionsCache = x);
        }

        // synchronizer that will wait for all async promises to resolve
        var initializeData = function () {

            var deferredValue = $q.defer();
            var equityholderpromise = initializeEquityHolder();
            var brokerinformationpromise = initializeBrokerageInformation();
            var optionspromise = initializeOptions();
            var taxitemoptionspromise = initializeTaxItemOptions();
            var compensationpromise = initializeCompensation();
            var withholdingpromise = initializeWithholdings();
            var contactoptionspromise = initializeContactOptions();
            var taxDistributionsPromise = initializeTaxDistributions();
            var taxGroupsPromise = cacheTaxGroupsForEmptySearchTerm();
            var mobilityAddressHistoryPromise = getMobilityAddressHistory();
            // everything in here will run after all data loads have finished
            $q.all([
                equityholderpromise,
                brokerinformationpromise,
                optionspromise,
                taxitemoptionspromise,
                compensationpromise,
                withholdingpromise,
                contactoptionspromise,
                taxDistributionsPromise,
                taxGroupsPromise,
                mobilityAddressHistoryPromise,
            ]).then(function () {
                // done!

                me.equityHolder.taxWithholdings = tempTaxWithholdings;
                me.equityHolder.compensationHistory = tempComp;
                me.equityHolder.taxDistributions = tempTaxDistributions;
                me.equityHolder.participantAdvisor = tempParticipantAdvisor;
                me.updateDropdownsBasedOnSelection();
                me.updateWorkAddressDropdowns();
                me.initializeEquityHolderBeneficiaries();
                me.isInitialized.initialized = true;
                deferredValue.resolve();
                $rootScope.$digest();
            });
            return deferredValue.promise;
        }

        // initialization entry point
        me.initializeData = function (equityHolderId) {
            if (me.isInitialized.initialized === true) {
                return true;
            }
            me.equityHolderId = equityHolderId;
            me.equityHolder = {};
            clearOptions();

            if (equityHolderId === 0) {
                me.loadDefaults();
                return true;
            } else {
                var promise = initializeData();
                return promise;
            }

        };

        me.reloadAndReinitializeData = function () {
            $state.go($state.current, null, { reload: true });
            initializeData();
        }

        // load default data for new plans
        me.loadDefaults = function () {
            if (me.isInitialized.initialized === true) {
                return true;
            }
            var deferredValue = $q.defer();
            var promise1 = initializeTaxItemOptions();
            var promise2 = initializeOptions();
            var promise3 = initializeContactOptions();
            var taxGroupsPromise = cacheTaxGroupsForEmptySearchTerm();
            //initializeTaxItemOptions();
            //initializeOptions();
            me.equityHolderId = -1;
            me.equityHolder = {};
            initializeEmptyEquityHolder();
            clearOptions();
            resetAsOfDates();

            // everything in here will run after all data loads have finished
            $q.all([promise1, promise2, promise3, taxGroupsPromise]).then(function () {
                me.initializeEquityHolderBeneficiaries();
                me.isInitialized.initialized = true;
                deferredValue.resolve();
            });
            return deferredValue.promise;
        }

        // load default data for bulk edit
        me.loadDefaultsBulkEdit = function () {
            var deferredValue = $q.defer();
            var promise1 = initializeTaxItemOptions();
            var promise2 = initializeOptions(true);
            // everything in here will run after all data loads have finished
            $q.all([promise1, promise2]).then(function () {
                me.isInitialized.initialized = true;
                deferredValue.resolve();
            });
            return deferredValue.promise;
        }

        me.updateDropdownsBasedOnSelection = function () {
            var currentCountry = me.equityHolder?.residentialAddress?.country;
            var currentState = me.equityHolder?.residentialAddress?.state;
            var possibleStates = [];
            var possibleDistricts = [];
            if (currentCountry) {
                me.options.addressStates.forEach(function (state) {
                    if (state.parentLookupValue && state.parentLookupValue.description === currentCountry) {
                        possibleStates.push(state);
                    }
                });
            }

            if (currentState) {
                me.options.addressDistricts.forEach(function (district) {
                    if (district.parentLookupValue && district.parentLookupValue.description === currentState) {
                        possibleDistricts.push(district);
                    }
                });
            }
            if (currentCountry) {
                me.contactOptions.addressStates = possibleStates;
            }
            me.contactOptions.addressDistricts = possibleDistricts;
        }

        me.updateWorkAddressDropdowns = function () {

            var currentCountry = me.equityHolder.businessAddress.country;
            var currentState = me.equityHolder.businessAddress.state;
            var possibleStates = [];
            var possibleDistricts = [];
            if (currentCountry) {
                me.options.addressStates.forEach(function (state) {
                    if (state.parentLookupValue && state.parentLookupValue.description === currentCountry) {
                        possibleStates.push(state);
                    }
                });
            }

            if (currentState) {
                me.options.addressDistricts.forEach(function (district) {
                    if (district.parentLookupValue && district.parentLookupValue.description === currentState) {
                        possibleDistricts.push(district);
                    }
                });
            }

            if (currentCountry) {
                me.contactOptions.workAddressStates = possibleStates;
            }

            me.contactOptions.workAddressDistricts = possibleDistricts;
        }

        me.initializeEquityHolderBeneficiaries = function () {
            me.equityHolder.beneficiaries = me.options.beneficiaries.map(lookup => {
                const beneficiary = me.equityHolder.beneficiaries?.find(x => x.lookup?.id === Number(lookup.id));
                return beneficiary || { lookup: { id: Number(lookup.id), value: lookup.value } };
            });
        }

        me.showTaxGroups = () => {
            return taxGroupsOptionsCache?.length || me.equityHolder.equityHolderInfo?.taxGroup;
        }

        me.getTaxGroups = (searchText: string) => {
            const promise = searchText
                ? getAvailableTaxGroups(searchText)
                : $q.resolve(taxGroupsOptionsCache);

            return promise;
        };

        function getAvailableTaxGroups(searchText?: string) {
            return me.getLookUpCategoryValues(38 /*LookupCategory.TaxGroup*/, searchText, 10).then(res => {
                return res.data.lookupValues;
            });
        };
        function getMobilityAddressHistory() {
            return me.participantGateway.getMobilityAddressHistory(me.equityHolderId)
                .then(function (result) {
                    me.mobilityAddressList = result.data;
                    return me.mobilityAddressList; // Optionally return the data
                })
                .catch(function (err) {
                    me.mobilityAddressList = [];
                    // Optionally handle/log the error
                    return me.mobilityAddressList;
                });
        }
        function resetAsOfDates() {
            me.equityHolder.equityHolderInfo.compensationSourceAsOf = null;
            me.equityHolder.equityHolderInfo.exerciseTaxTreatmentAsOf = null;
            me.equityHolder.equityHolderInfo.citizenshipAsOf = null;
            me.equityHolder.equityHolderInfo.homeCountryAsOf = null;
            me.equityHolder.equityHolderInfo.hostCountryAsOf = null;
            me.equityHolder.equityHolderInfo.taxGroupAsOf = null;
            me.equityHolder.equityHolderInfo.expatriateTaxStatusAsOf = null;
            me.equityHolder.equityHolderInfo.securityHolderGroupAsOf = null;
            me.equityHolder.equityHolderInfo.securityHolderCategoryAsOf = null;
            me.equityHolder.equityHolderInfo.annualSalaryAsOf = null;
            me.equityHolder.equityHolderInfo.is10b51AsOf = null;
            me.equityHolder.equityHolderInfo.isMobileTaxGroupAsOf = null;            
            me.equityHolder.equityHolderCompanyInfo.relationshipAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.hireDateAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.terminationDateAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.terminationTypeAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.statusAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.isBlackoutInsiderAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.isOfficerAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.isSection16InsiderAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.isNamedExecutiveAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.isOver10PercentOwnerAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.isDirectorAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.titleAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.departmentAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.branchAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.sectionAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.subsidiaryAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.taxEntityIDAsOf = null;
            me.equityHolder.equityHolderCompanyInfo.experienceGroupAsOf = null;
            me.equityHolder.residentialAddress.asOfDate = null;
            me.equityHolder.businessAddress.asOfDate = null;
            me.equityHolder.mobilityAddress.asOfDate = null;
            me.equityHolder.mobilityAddress.toDate = null;
        }

        function clearOptions() {
            me.options = {
                citizenship: [],
                expatriateTaxStatuses: [],
                compensationSources: [],
                exerciseTaxTreatments: [],
                homeCountries: [],
                hostCountries: [],
                titles: [],
                terminationTypes: [],
                departments: [],
                beneficiaries: [],
                branches: [],
                sections: [],
                subsidiaries: [],
                taxEntities: [],
                experienceGroups: [],
                securityHolderCategories: [],
                relationships: [],
                statuses: [],
                addressStates: [],
                addressDistricts: [],
                addressCountries: [],
                workAddressStates: [],
                workAddressDistricts: [],
                workAddressCountries: [],
                accountType: [],
                accountAssociation: []
            };
        }

        function initializeEmptyEquityHolder() {
            me.equityHolder = {
                id: 0,
                firstName: '',
                middleName: '',
                lastName: '',
                displayName: '',
                equityHolderCode: '',
                ownerName: '',
                nickName: '',
                taxID: '',
                emailAddress: '',
                referenceField: '',
                dateOfBirth: null,
                participantRetEligibilityDate: null,
                retirementEligibilityDate: null,
                taxationREDate: null,
                transferAgentAccountNumber: '',
                comments: '',
                userId: '',
                companyId: '',
                hasLongShareLot: false,
                accActivationSetting: 'requireOneShare',
                taxWithholdings: [],
                compensationHistory: [],
                taxDistributions: [],
                residentialAddress: {
                    addressLine1: '',
                    addressLine2: '',
                    addressLine3: '',
                    addressLine4: '',
                    city: '',
                    state: null,
                    district: null,
                    postalCode: '',
                    country: null,
                    phone: '',
                    fax: '',
                    addressType: 'residential',
                    asOfDate: new Date()
                },
                businessAddress: {
                    addressLine1: '',
                    addressLine2: '',
                    addressLine3: '',
                    city: '',
                    state: null,
                    district: null,
                    postalCode: '',
                    country: null,
                    phone: '',
                    fax: '',
                    addressType: 'work',
                    asOfDate: new Date()
                },
                mobilityAddress: {
                    addressLine1: '',
                    city: '',
                    state: null,
                    district: null,
                    postalCode: '',
                    country: null,
                    addressType: 'mobility',
                    asOfDate: new Date(),
                    toDate: new Date(),
                    taxGroup: null
                },
                equityHolderInfo: {
                    securityHolderGroup: '',
                    securityHolderCategory: '',
                    annualSalary: 0,
                    compensationSource: '',
                    citizenship: '',
                    exerciseTaxTreatment: 'Pay With Exercise',
                    expatriateTaxStatus: '',
                    taxGroup: '',
                    homeCountry: '',
                    hostCountry: '',
                    is10b51: false,
                    isMobileTaxGroup : false,
                },
                equityHolderCompanyInfo: {
                    relationship: 'Employee',
                    status: 'Active',
                    title: '',
                    department: '',
                    branch: '',
                    section: '',
                    subsidiary: '',
                    taxEntityID: 0,
                    experienceGroup: '',
                    hireDate: null,
                    terminationDate: null,
                    terminationType: '',
                    terminationTypeId: 0,
                    isBlackoutInsider: false,
                    isSection16Insider: false,
                    isOfficer: false,
                    isNamedExecutive: false,
                    isOver10PercentOwner: false,
                    isDirector: false,
                    suspendAwardVestUponTerm: false,
                    ownershipPercent: 0
                },
                participantAdvisor: {
                    accountActive: false,
                    accountAssociationCode: 'X',
                    accountNumber: '',
                    accountTypeCode: 'X',
                    advisorId: 0,
                    brokerId: 0,
                    equityHolderId: 0,
                    onlineTradingAgreementOnFile: false,
                    sloaOnFile: false,
                    w8OnFile: false,
                    w9OnFile: false,
                    dateOpened: null,
                    dateClosed: null,
                    wireRoutingNumber: '',
                    defaultFixBroker: '',
                    accActivationSetting: 'requireOneShare'
                }
            };
        }
    }
})();