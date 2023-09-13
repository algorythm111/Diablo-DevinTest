namespace admin.grants {
    (function() {
        angular.module('admin.grants').service('grantService', svcFn);

        svcFn.$inject = ["grantGateway", "gatewaySvc", "$q", "$localStorage"];

        function svcFn(grantGateway, gatewaySvc, $q: ng.IQService, $localStorage) {
            var vm: IGrantService = this;
            vm.grant = {};
            vm.grantId = 0;
            vm.isInitialized = {
                /**
                 * @deprecated THIS PROPERTY IS SPELLED INCORRECTLY! Use 'initialized' instead.
                 */
                get intialized(): boolean {
                    return vm.isInitialized.initialized;
                },
                /**
                 * @deprecated THIS PROPERTY IS SPELLED INCORRECTLY! Use 'initialized' instead.
                 */
                set intialized(value: boolean) {
                    vm.isInitialized.initialized = value;
                },
                initialized: false
            };
            vm.isAward = false;
            vm.isPerformanceAward = false;
            vm.isOption = false;
            vm.isPerformanceOption = false;
            vm.assignAwardType = setAwardType;
            vm.initialize = initFn;
            vm.loadOptions = initOptionsFn;
            vm.isLoadingDetails = true;
            vm.isLoadingGrid = { active: true };
            vm.awardOptions = {
                plans: [],
                vestingTemplates: [],
                singleSegmentVestingTemplates: [],
                grantPackageCodes: [],
                performanceSchedules: [],
                awardLabels: [],
                grantTypes: [],
                grantActionSetup: [],
                performanceTypes: [],
                RSEventTypes: [],
                performanceEventTypes: [],
                piuEventTypes: [],
                divEquivalentConfigs: [],
            };

            vm.grantPackageModels = {};
            vm.retirementEligibilityDateHolder = null;
            vm.piuPlanDistributionMethod = null;
            vm.enablePiu = null;
            vm.showPIU = $localStorage.userProfileLocal.showPIU;
            vm.isPiuDistributionDisabled = false;
            vm.isPerformanceTrueupProcessed = false;
            vm.grantLastVestDate = null;

            //setting fixed options
            vm.awardOptions.grantTypes = [
                "ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"
            ];
            if (vm.showPIU) {
                vm.awardOptions.grantTypes.push("PIU");
            }
            vm.awardOptions.grantActionSetup =
                ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required"];
            vm.awardOptions.specialInstructions = ["None", "Bypass", "No Reporting", "Special Process"];
            vm.awardOptions.performanceTreatmentTypes = ["Market", "Performance"];
            vm.awardOptions.cancellationReasons = ["Termination", "Performance", "Expiration", "Modification"];
            vm.awardOptions.terminationActions = ["Forfeit", "Accelerate", "Continue Vest"];
            vm.awardOptions.performanceAwardTypes = ["Multiplier", "Banking"];
            vm.awardOptions.isoddSources = [
                "At Exercise (SDS)", "At Exercise (WHTC)", "At Exercise (SDS/WHTC)", "Sale", "Gift", "Other"
            ];
            vm.awardOptions.piuVestingTypes = ["Time Based", "Performance Based"];
            vm.awardOptions.piuDistributionMethods = ["Cash", "Stock"];

            vm.schedule = {};
            vm.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
            vm.shareMin = Math.pow(10, vm.sharePrecision * -1);
            vm.shareStep = vm.shareMin;
            vm.formatShareNumber = function() {
                return 'formatNumberLocale:' + vm.sharePrecision;
            }

            // new grant variables
            vm.totalAvailableRows = 0;
            vm.currentDisplayedRows = [];
            vm.preselectedGrantees = { rows: [] };
            vm.isGranteeListTouched = false;
            // entry point init
            createDefaultGrant();

            // get participant list
            vm.getParticipantList = function(pageSize, pageNum, asOfDate, filters, sort) {
                var participantListPromise =
                    grantGateway.getParticipantListPromise(pageSize, pageNum, asOfDate, filters, sort);
                return participantListPromise;
            }

            vm.getResidenceAddressHistory = function(equityHolderId) {
                var getPromise = grantGateway.getResidenceAddressHistory(equityHolderId);
                return getPromise;
            }

            // get performance cycle list 
            vm.getPerfcycleParameters = function() {
                var getPromise = grantGateway.getPerfcycleParameters();
                return getPromise;
            }

            vm.getDocuments = function(grantPackageCodeId) {
                var getPromise = grantGateway.getDocuments(grantPackageCodeId);
                return getPromise;
            }

            vm.getDocumentFile = function(documentId, viewGrantPackage, grantId, grantType) {
                var getPromise = grantGateway.getDocumentFile(documentId, viewGrantPackage, grantId, grantType);
                return getPromise;
            }

            vm.initializeForNewGrant = function() {
                initOptionsFn(true);
                createDefaultGrant();
                //set the following properties to empty for required field validations
                vm.grant.planId = "";
                vm.grant.vestingTemplateId = "";
            };

            vm.initForRSViewProcessEvents = function() {
                vm.isInitialized.intialized = false;

                vm.processAward = {};

                var getOptionPromise = grantGateway.getEventOptionsForRS();
                getOptionPromise.then(function(result) {
                    var eventItems = gatewaySvc.propToArray(result.eventTypes);
                    eventItems.forEach(function(item) {
                        item.id = item.id;
                        vm.awardOptions.RSEventTypes.push(item);
                    });

                    vm.isInitialized.intialized = true;

                });
            }

            vm.initForPerformanceEvents = function() {
                vm.isInitialized.intialized = false;

                vm.processPerformanceAward = {};
                vm.selectedEventType = "";
                vm.selectedModel = null;
                vm.performanceFactor = null;

                vm.processPerfAwardFilters = {};

                // for Performance NQ Vesting (1), vest with release (2), vest with deferral (3), CPSU Payout with Release 
                vm.vestBeginDate = new Date("1/1/1990");
                vm.vestEndDate = new Date();

                // for Performance Banking (0), vest with deferral, vest with release, CPSU Payout with Release (4), deferred release (5)
                vm.grantTypes = "";

                // for Performance Banking
                vm.beginDate = new Date("1/1/1990");
                vm.endDate = new Date();

                // for performance view records
                vm.perfGrantNumber = null;

                var getOptionPromise = grantGateway.getEventTypesForPerf();
                getOptionPromise.then(function(result) {
                    var eventItems = gatewaySvc.propToArray(result.eventTypes);
                    eventItems.forEach(function(item) {
                        item.id = Number(item.id);
                        vm.awardOptions.performanceEventTypes.push(item);
                    });

                    var modelItems = gatewaySvc.propToArray(result.performanceModel);
                    vm.awardOptions.performanceAwardTypes = [];
                    modelItems.forEach(function(item) {
                        item.id = Number(item.id);
                        vm.awardOptions.performanceAwardTypes.push(item);
                    });

                    var modelItems = gatewaySvc.propToArray(result.overrideAcctEffectiveDateTypes);
                    vm.awardOptions.overrideAcctEffectiveDateTypes = [];
                    modelItems.forEach(function(item) {
                        item.id = Number(item.id);
                        vm.awardOptions.overrideAcctEffectiveDateTypes.push(item);
                    });

                    vm.isInitialized.intialized = true;

                });
            }

            vm.initPiuEvents = () => {
                vm.isInitialized.intialized = false;
                vm.processAward = {};
                vm.processPerformanceAward = {};
                vm.processEventsFilters = {};
                vm.processInterimSelectedAward = {};
                vm.selectedEventType;

                var getOptionPromise = grantGateway.getEventTypesForPiu();
                getOptionPromise.then(function (result) {
                    var eventItems = gatewaySvc.propToArray(result.eventTypes);
                    eventItems.forEach(function (item) {
                        item.id = Number(item.id);
                        vm.awardOptions.piuEventTypes.push(item);
                    });

                    var modelItems = gatewaySvc.propToArray(result.performanceModel);
                    vm.awardOptions.performanceAwardTypes = [];
                    modelItems.forEach(function(item) {
                        item.id = Number(item.id);
                        vm.awardOptions.performanceAwardTypes.push(item);
                    });

                    var modelItems = gatewaySvc.propToArray(result.overrideAcctEffectiveDateTypes);
                    vm.awardOptions.overrideAcctEffectiveDateTypes = [];
                    modelItems.forEach(function(item) {
                        item.id = Number(item.id);
                        vm.awardOptions.overrideAcctEffectiveDateTypes.push(item);
                    });

                    vm.isInitialized.intialized = true;
                });
            }

            vm.getAwardSharesOutstanding = function(awardId, asOfDate) {
                var sharesOutstandingPromise = grantGateway.getAwardSharesOutstanding(awardId, asOfDate);
                return sharesOutstandingPromise;
            };

            vm.getOptionsSharesOutstanding = function(awardId, asOfDate) {
                var sharesOutstandingPromise = grantGateway.getOptionsSharesOutstanding(awardId, asOfDate);
                return sharesOutstandingPromise;
            };

            vm.getMarketPrice = function(asOfDate, stockOptionPlanId, grantType) {
                var marketPricePromise = grantGateway.getMarketPrice(asOfDate, stockOptionPlanId, grantType);
                return marketPricePromise;
            };

            vm.getPlan = function(planId) {
                var getPromise = grantGateway.getPlan(planId);
                return getPromise;
            }

            function initOptionsFn(isNew) {

                var optionsPromise = grantGateway.getAwardOptions();
                optionsPromise.then(function(result) {

                    vm.awardOptions.plans = [];
                    vm.awardOptions.vestingTemplates = [];
                    vm.awardOptions.singleSegmentVestingTemplates = [];
                    vm.awardOptions.nonBankingVestingTemplates =
                        []; // vesting templates for cancel/replace grant page, for non-banking performance grant type 
                    vm.awardOptions.grantPackageCodes = [];
                    vm.awardOptions.performanceSchedules = [];
                    vm.awardOptions.cancelReplacePerformanceSchedules =
                        []; // used to store the performance schedules for cancel/replace 
                    vm.awardOptions.awardLabels = [];

                    var planItems = gatewaySvc.propToArray(result.plans);
                    planItems.forEach(function(item) {
                        item.id = parseInt(item.id);
                        vm.awardOptions.plans.push(item);
                    });
                    vm.awardOptions.vestingTemplates = result.vestingTemplates;

                    checkCustomVestingTemplate(isNew);

                    // this will be overridden by singleSegmentVestingTemplates if performance grant type is banking, so deep copy it.
                    vm.awardOptions.nonBankingVestingTemplates = angular.copy(result.vestingTemplates);

                    vm.awardOptions.vestingTemplates.forEach(function(template) {

                        if (template.vestingTemplateSegments &&
                            template.vestingTemplateSegments.length === 1 &&
                            template.vestingTemplateSegments[0].vestFrequency === 'Once at End') {
                            vm.awardOptions.singleSegmentVestingTemplates.push(template);
                        }
                    });

                    var gpcItems = gatewaySvc.propToArray(result.grantPackageCodes);
                    //sort alphabetically
                    gpcItems = _.sortBy(gpcItems, 'value');
                    gpcItems.forEach(function(item) {
                        item.id = parseInt(item.id);
                        vm.awardOptions.grantPackageCodes.push(item);
                    });
                    var perfItems = result.performanceSchedules;
                    perfItems.forEach(function(item) {
                        item.id = parseInt(item.id);
                        item.value = item.cycleScheduleName;
                        vm.awardOptions.performanceSchedules.push(item);
                    });

                    vm.awardOptions.cancelReplacePerformanceSchedules =
                        angular.copy(vm.awardOptions.performanceSchedules);
                    vm.awardOptions.awardLabels = result.awardLabels;
                    vm.isLoadingDetails = false;
                });
                return optionsPromise;
            }

            function initFn() {

                if (vm.isInitialized.initialized === true) {
                    return null;
                }

                initOptionsFn(false);
                var dataPromises = {} as IGrantPromise;
                if (vm.isPerformanceAward) {

                    dataPromises.grant = grantGateway.getPerformanceAward(vm.grantId);
                    dataPromises.taxableEvents = grantGateway.getTaxableEvents(vm.grantId);
                    dataPromises.securityTransactions = grantGateway.getSecurityTransactions(vm.grantId);
                    dataPromises.dividendEquivalents = grantGateway.getDividendEquivalents(vm.grantId);
                    dataPromises.piuRepurchaseEvents = grantGateway.getPiuRepurchaseEvents(vm.grantId);
                    dataPromises.dividendEquivalentsCashAccrued = grantGateway.getDividendEquivalentsCashAccrued(vm.grantId);

                } else if (vm.isAward) {

                    dataPromises.grant = grantGateway.getAward(vm.grantId);
                    dataPromises.taxableEvents = grantGateway.getTaxableEvents(vm.grantId);
                    dataPromises.securityTransactions = grantGateway.getSecurityTransactions(vm.grantId);
                    dataPromises.dividendEquivalents = grantGateway.getDividendEquivalents(vm.grantId);
                    dataPromises.piuRepurchaseEvents = grantGateway.getPiuRepurchaseEvents(vm.grantId);
                    dataPromises.dividendEquivalentsCashAccrued = grantGateway.getDividendEquivalentsCashAccrued(vm.grantId);

                } else if (vm.isPerformanceOption) {

                    dataPromises.grant = grantGateway.getPerformanceGrant(vm.grantId);
                    dataPromises.exercises = grantGateway.getExercises(vm.grantId);

                } else if (vm.isOption) {

                    dataPromises.grant = grantGateway.getGrant(vm.grantId);
                    dataPromises.exercises = grantGateway.getExercises(vm.grantId);
                    dataPromises.isodds = grantGateway.getISODDs(vm.grantId);

                } else {
                    // default empty object
                    createDefaultGrant();
                    vm.isInitialized.initialized = true;
                    return null;
                }

                $q.all(dataPromises).then(function (results) {

                    // store grant
                    vm.grant = results.grant;
                    vm.grant.cancellations.forEach(function (item) {
                        item.displayCancellationDate = item.cancellationDate;
                        item.cancellationDate = new Date(item.cancellationDate);
                        item.displaySysEntryDate = item.systemEntryDate;
                        item.systemEntryDate = new Date(item.systemEntryDate);
                        item.displayEffectiveDate = item.effectiveDate;
                        item.effectiveDate = new Date(item.effectiveDate);
                    });
                    if (vm.grant.performanceCycleSegments) {
                        vm.grant.performanceCycleSegments.forEach(function (item) {
                            if (item.datePerformanceFactorApplied) {
                                item.datePerformanceFactorApplied = moment(new Date(item.datePerformanceFactorApplied))
                                    .format('MM/DD/YYYY');
                            } else {
                                item.datePerformanceFactorApplied = "";
                            }

                        });
                    }
                    vm.grant.accountingCreateDate = new Date(vm.grant.accountingCreateDate);
                    if (vm.grant.piuPerformanceTrueUpProcessedDate) {
                        vm.grant.piuPerformanceTrueUpProcessedDate = new Date(vm.grant.piuPerformanceTrueUpProcessedDate);
                        vm.isPerformanceTrueupProcessed = true;
                    } else {                        
                        vm.isPerformanceTrueupProcessed = false;
                    } 
                    vm.grant.grantDate = new Date(vm.grant.grantDate);
                    vm.grant.dividenEquivalentIsStockDeuAvailable = false;
                    if (vm.grant.grantActionStatusChangedByDate) {
                        vm.grant.grantActionStatusChangedByDate =
                            moment(new Date(vm.grant.grantActionStatusChangedByDate)).format('MM/DD/YYYY h:mm a');
                    }
                    if (vm.grant.grantActionDate) {
                        vm.grant.grantActionDate = new Date(vm.grant.grantActionDate);
                    }
                    if (vm.grant.exerciseExpirationDate) {
                        vm.grant.exerciseExpirationDate = new Date(vm.grant.exerciseExpirationDate);
                    }
                    if (!vm.grant.dividendEquivalentType) {
                        vm.grant.dividendEquivalentType = 'N/A';
                    }
                    if (vm.grant.dividendEquivalentType === 'Cash Payout') {
                        vm.grant.dividendEquivalentType = 'Cash';
                    }

                    if (['CPSU', 'CPSUM', 'CPSUB', 'CRSU', 'PSU', 'PSUM', 'PSUB', 'RSU'].indexOf(vm.grant.awardType) >=
                        0) {
                        var promise = grantGateway.getDividendEquivalentOptions(vm.grant.planId);
                        promise.then(function (divConfig) {
                            var awardType;

                            if (divConfig.data.length > 0) {
                                divConfig.data.forEach(function (item) {
                                    if (item.hasOwnProperty('dividendEquivalentType') &&
                                        !angular.isUndefined(item['dividendEquivalentType']) &&
                                        item['dividendEquivalentType'] === 'Cash Payout') {
                                        item['dividendEquivalentType'] = 'Cash';
                                    }
                                });
                            }

                            if (vm.grant.awardType === 'CPSUM' || vm.grant.awardType === 'CPSUB') {
                                awardType = 'CPSU';
                            } else if (vm.grant.awardType === 'PSUM' || vm.grant.awardType === 'PSUB') {
                                awardType = 'PSU';
                            } else {
                                awardType = vm.grant.awardType;
                            }

                            var planDivEquiSetting: IDividendEquivalentConfiguration = 
                                _.find<IDividendEquivalentConfiguration>(divConfig.data,
                                (item: any) => { return item.awardType === awardType; });

                            if (planDivEquiSetting) {
                                var divOptions = [];
                                if (planDivEquiSetting.dividendEquivalentType === 'N/A') {
                                    divOptions.push('N/A');
                                    if (vm.grant.dividendEquivalentType !== planDivEquiSetting.dividendEquivalentType) {
                                        divOptions.push(vm.grant.dividendEquivalentType);
                                    }
                                } else if (planDivEquiSetting.dividendEquivalentType === 'Cash') {
                                    divOptions.push('N/A');
                                    if (vm.grant.dividendEquivalentType === 'Either Cash Or Stock') {
                                        divOptions.push('Either Cash Or Stock');
                                    }
                                    divOptions.push('Cash');
                                    if (vm.grant.dividendEquivalentType === 'Stock') {
                                        divOptions.push('Stock');
                                    }
                                } else if (planDivEquiSetting.dividendEquivalentType === 'Stock') {
                                    divOptions.push('N/A');
                                    if (vm.grant.dividendEquivalentType === 'Either Cash Or Stock') {
                                        divOptions.push('Either Cash Or Stock');
                                    }
                                    if (vm.grant.dividendEquivalentType === 'Cash') {
                                        divOptions.push('Cash');
                                    }
                                    divOptions.push('Stock');
                                } else {
                                    divOptions.push('N/A');
                                    divOptions.push('Either Cash Or Stock');
                                    divOptions.push('Cash');
                                    divOptions.push('Stock');
                                }

                                vm.awardOptions.divEquivalentConfigs = divOptions;
                            }

                            var isStockDeu = vm.grant.dividendEquivalents.some(function (item) {
                                return item.payoutType === 'Stock';
                            });
                            vm.grant.dividenEquivalentIsStockDeuAvailable =
                                vm.grant.dividendEquivalents.length === 0 || isStockDeu;
                        });
                    } else {
                        vm.awardOptions.divEquivalentConfigs = [];
                        vm.awardOptions.divEquivalentConfigs.push('N/A');
                    }

                    // If there are no grant code labels then defines the default labels 
                    if (vm.grant.grantCodes) {
                        var grantCodes = [];
                        for (var i = 1; i <= 10; i++) {
                            var grantItem = null;
                            for (var k = 0; k < vm.grant.grantCodes.length; k++) {
                                if (vm.grant.grantCodes[k].objectKey &&
                                    vm.grant.grantCodes[k].objectKey === "GRANTCODE" + i) {
                                    grantItem = vm.grant.grantCodes[k];
                                    break;
                                }
                            }
                            if (grantItem === null) {
                                grantItem = {
                                    objectKey: "GRANTCODE" + i,
                                    controlType: "text",
                                    isChecked: false,
                                    isRequired: false,
                                    objectValue: "GRANT FIELD " + i
                                };
                            }
                            grantCodes.push(grantItem);
                        }
                        vm.grant.grantCodes = grantCodes;
                    }

                    if (vm.grant.connectorKeyValues) {
                        const connectorKeyValues = [];
                        let grantItem = null;
                        for (let k = 0; k < vm.grant.connectorKeyValues.length; k++) {
                            if (vm.grant.connectorKeyValues[k].objectKey.length > 0) {
                                grantItem = vm.grant.connectorKeyValues[k];
                                connectorKeyValues.push(grantItem);
                            }
                        }
                        vm.grant.connectorKeyValues = connectorKeyValues;
                    }

                    if (vm.grant.optionExpirationDate) {
                        vm.grant.optionExpirationDate = new Date(vm.grant.optionExpirationDate);
                    }
                    if (vm.grant.systemEntryDate) {
                        vm.grant.systemEntryDate = new Date(vm.grant.systemEntryDate);
                    }
                    if (vm.grant.vestingStartDate) {
                        vm.grant.vestingStartDate = new Date(vm.grant.vestingStartDate);
                    }
                    if (vm.grant.filingDate83b) {
                        vm.grant.filingDate83b = new Date(vm.grant.filingDate83b);
                    }
                    if (vm.grant.retirementEligibilityDate) {
                        //vm.retirementEligibilityDateHolder = angular.copy(new Date(vm.grant.retirementEligibilityDate));
                        vm.grant.retirementEligibilityDate = new Date(vm.grant.retirementEligibilityDate);
                    }
                    //} else if (vm.grant.equityHolder.retirementEligibilityDate) {
                    //vm.retirementEligibilityDateHolder = angular.copy(new Date(vm.grant.equityHolder.retirementEligibilityDate););
                    //    vm.grant.retirementEligibilityDate = angular
                    //        .copy(new Date(vm.grant.equityHolder.retirementEligibilityDate));
                    //}
                    if (vm.grant.suspenseEffectiveDate) {
                        vm.grant.suspenseEffectiveDate = new Date(vm.grant.suspenseEffectiveDate);
                    }
                    if (vm.grant.suspenseReleaseDate) {
                        vm.grant.suspenseReleaseDate = new Date(vm.grant.suspenseReleaseDate);
                    }
                    if (vm.grant.releaseDateAfterDeferral) {
                        vm.grant.releaseDateAfterDeferral = new Date(vm.grant.releaseDateAfterDeferral);
                    }
                    if (vm.grant.equityHolder.equityHolderCompanyInfo.terminationDate) {
                        vm.grant.equityHolder.equityHolderCompanyInfo.terminationDate =
                            new Date(vm.grant.equityHolder.equityHolderCompanyInfo.terminationDate);
                    }
                    if (vm.grant.equityHolder.equityHolderCompanyInfo.hireDate) {
                        vm.grant.equityHolder.equityHolderCompanyInfo.hireDate =
                            new Date(vm.grant.equityHolder.equityHolderCompanyInfo.hireDate);
                    }
                    if (vm.grant.piuDistributionMethod) {
                        vm.piuPlanDistributionMethod = vm.grant.piuDistributionMethod;
                    }
                    if (vm.grant.enablePiu) {
                        vm.enablePiu = vm.grant.enablePiu;
                    }

                    // rearrange termination overrides 
                    if (vm.grant.planProvisionOverride.terminationOverrides) {
                        var newTerms = [];
                        var voluntaryIndex = _.findIndex(vm.grant.planProvisionOverride.terminationOverrides,
                            { terminationType: 'Voluntary' });
                        var involuntaryIndex = _.findIndex(vm.grant.planProvisionOverride.terminationOverrides,
                            { terminationType: 'Involuntary' });
                        var causeIndex = _.findIndex(vm.grant.planProvisionOverride.terminationOverrides,
                            { terminationType: 'For Cause' });
                        var retirementIndex = _.findIndex(vm.grant.planProvisionOverride.terminationOverrides,
                            { terminationType: 'Retirement' });
                        var disabilityIndex = _.findIndex(vm.grant.planProvisionOverride.terminationOverrides,
                            { terminationType: 'Disability' });
                        var deathIndex = _.findIndex(vm.grant.planProvisionOverride.terminationOverrides,
                            { terminationType: 'Death' });
                        newTerms.push(vm.grant.planProvisionOverride.terminationOverrides[voluntaryIndex]);
                        newTerms.push(vm.grant.planProvisionOverride.terminationOverrides[involuntaryIndex]);
                        newTerms.push(vm.grant.planProvisionOverride.terminationOverrides[causeIndex]);
                        newTerms.push(vm.grant.planProvisionOverride.terminationOverrides[retirementIndex]);
                        newTerms.push(vm.grant.planProvisionOverride.terminationOverrides[disabilityIndex]);
                        newTerms.push(vm.grant.planProvisionOverride.terminationOverrides[deathIndex]);
                        vm.grant.planProvisionOverride.terminationOverrides = newTerms;
                    }


                    // store taxableEvent
                    if (results.taxableEvents) {
                        vm.grant.taxableEvents = results.taxableEvents.data;
                    }

                    // store security transaction
                    if (results.securityTransactions) {
                        vm.grant.securityTransactions = results.securityTransactions.data;
                    }

                    // store dividend 
                    if (results.dividendEquivalents) {
                        vm.grant.dividendEquivalents = results.dividendEquivalents.data;
                    }

                    if (results.dividendEquivalentsCashAccrued) {
                        vm.grant.dividendEquivalentsCashAccrued = results.dividendEquivalentsCashAccrued.data;
                    }

                    // PIU repurchase events
                    if (results.piuRepurchaseEvents) {
                        vm.grant.piuRepurchaseEvents = results.piuRepurchaseEvents.data;
                    }

                    // store exercise
                    if (results.exercises) {
                        vm.grant.exercises = results.exercises.data;
                    }

                    // store ISODDs
                    if (results.isodds) {
                        results.isodds.data.forEach(function (item) {

                            item.exerciseDate = item.exerciseDate ? new Date(item.exerciseDate) : null;
                            item.dispositionDate = item.dispositionDate ? new Date(item.dispositionDate) : null;
                        });
                        vm.grant.isoDisqualifyingDispositions = results.isodds.data;

                    }                    

                    if (vm.grant.vestingSchedules) {

                        vm.schedule.effectiveDate = new Date();
                        vm.schedule.awardNumber = vm.grant.awardNumber;
                        vm.schedule.vestingSchedules = [];

                        vm.grant.vestingSchedules.forEach(function (itemSchedule) {
                            var vestingSchedule = {} as IVestingSchedule;
                            vestingSchedule.id = itemSchedule.id;
                            vestingSchedule.awardId = itemSchedule.awardId;
                            vestingSchedule.shares = itemSchedule.shares;
                            vestingSchedule.vestingStart = itemSchedule.vestingStart;
                            vestingSchedule.isOriginal = itemSchedule.isOriginal;
                            vestingSchedule.isGAAPModified = itemSchedule.isGAAPModified;
                            vestingSchedule.isISONonComplicance = itemSchedule.isISONonComplicance;
                            vestingSchedule.isAwardLocked = itemSchedule.isAwardLocked;
                            vestingSchedule.isPerformanceStockOptionsLocked =
                                itemSchedule.isPerformanceStockOptionsLocked;
                            vestingSchedule.lockAll = itemSchedule.lockAll;
                            vestingSchedule.grantType = itemSchedule.grantType;
                            vestingSchedule.vestingSegments = [];

                            if (itemSchedule.vestingSegments) {
                                itemSchedule.vestingSegments.forEach(function (itemSegment) {
                                    var segment = {} as IVestingSegment;
                                    segment.segmentNumber = itemSegment.segmentNumber;
                                    segment.shares = itemSegment.shares;
                                    segment.vestDate = new Date(itemSegment.vestDate);
                                    segment.vestFrequency = itemSegment.vestFrequency;
                                    segment.datePerformanceFactorApplied = itemSegment.datePerformanceFactorApplied;
                                    segment.processed = itemSegment.processed;
                                    segment.cancelledShares = itemSegment.cancelledShares;
                                    segment.noDeleteRequired = false;
                                    vm.grantLastVestDate = segment.vestDate;
                                    vestingSchedule.vestingSegments.push(segment);
                                });
                            }
                            vm.schedule.vestingSchedules.push(vestingSchedule);
                        });
                    }

                    // set up data for vesting templates 
                    if (vm.grant.performanceAwardType) {

                        if (vm.grant.performanceAwardType === 'Banking' || vm.grant.awardType === 'PNQ') {
                            vm.awardOptions.vestingTemplates =
                                angular.copy(vm.awardOptions.singleSegmentVestingTemplates);
                        } else if (vm.grant.performanceAwardType === 'Multiplier') {
                            vm.grant.originialPerformanceScheduleId = vm.grant.performanceScheduleId;

                            vm.awardOptions.performanceSchedules = angular.copy(vm.awardOptions.vestingTemplates);
                            vm.grant.performanceScheduleId = vm.grant.vestingTemplateId;

                            vm.awardOptions.performanceSchedules.forEach(function (performanceSchedule) {
                                performanceSchedule.value = performanceSchedule.scheduleName;
                            });
                            vm.awardOptions.performanceSchedules.unshift({
                                id: 0,
                                value: "-- Custom --",
                                scheduleName: "-- Custom --"
                            });
                        }
                    }

                    checkCustomVestingTemplate(false);
                   
                    if (vm.grant.awardType === 'PIU' && (vm.grant.repurchases.length > 0 || (vm.grant.taxableEvents.length > 0 && vm.grant.taxableEvents.find(x => x.taxEventType != '83b') !== undefined))) {
                        vm.isPiuDistributionDisabled = true;
                    }

                    vm.isInitialized.initialized = true;
                });


                return dataPromises;
            }

            function checkCustomVestingTemplate(isNew) {

                var isCustomTemplate = !_.any<IVestingTemplateDTO>(vm.awardOptions.vestingTemplates,
                    (item: any) => { return item.id === vm.grant.vestingTemplateId; }) || (vm.grant.vestingTemplateId === 0);
                if ((vm.awardOptions.vestingTemplates.length === 0 || isCustomTemplate) && !isNew) {
                    vm.grant.originaVestingTemplateId = 0;
                    if (vm.awardOptions.vestingTemplates.length === 0 || (vm.awardOptions.vestingTemplates.length > 0 && vm.awardOptions.vestingTemplates[0].id !== 0))
                        vm.awardOptions.vestingTemplates.unshift({
                            id: 0,
                            value: "-- Custom --",
                            scheduleName: "-- Custom --"
                        });
                }
                else {
                    if (vm.awardOptions.vestingTemplates.length > 0 && vm.awardOptions.vestingTemplates[0].id === 0)
                        vm.awardOptions.vestingTemplates.shift();
                    vm.grant.originaVestingTemplateId = angular.copy(vm.grant.vestingTemplateId);
                }
            }
            function createDefaultGrant() {
                vm.grant = {};
                vm.grant.accountingCreateDate = null;
                vm.grant.awardComment = '';
                vm.grant.awardLabels = [];
                vm.grant.awardNumber = '';
                vm.grant.awardProcessingDefaults = [];
                vm.grant.awardStatus = "Pending";
                vm.grant.awardSuspensionType = "None";
                vm.grant.awardType = null;
                vm.grant.cancelledShares = 0;
                vm.grant.deferCertificateUntilPurchase = false;
                vm.grant.dividendEquivalentType = '';
                vm.grant.employeeAwardAccountingMethod = "Fixed";
                vm.grant.equityHolder = {};
                vm.grant.exerciseRequiresApproval = false;
                vm.grant.exercisableSharesVested = 0;
                vm.grant.expenseOverrides = [];
                vm.grant.expenseStartType = "Grant Date";
                vm.grant.fairValueOverrides = [];
                vm.grant.filingDate83b = null;
                vm.grant.fmVatGrant = 0;
                vm.grant.forfeitureRateOverrides = [];
                vm.grant.grantActionSetup = "None";
                vm.grant.grantActionStatus = "None";
                vm.grant.grantDate = null;
                vm.grant.grantPackageCode = null;
                vm.grant.grantPrice = 0;
                vm.grant.grantStatus = "Pending";
                vm.grant.id = 0;
                vm.grant.grantIdModified = 0;
                vm.grant.incrementalShares = 0;
                vm.grant.linkedGAAPModifiedCancelledOptions = [];
                vm.grant.linkedCancelledGrant = "";
                vm.grant.linkedRegrant = "";
                vm.grant.marketPrice = 0;
                vm.grant.marketPriceAtAward = 0;
                vm.grant.minimumPerformanceFactor = 0;
                vm.grant.maximumPerformanceFactor = 150;
                vm.grant.opted83bElection = false;
                vm.grant.optionExpirationDate = null;
                vm.grant.performanceMetricSegments = [];
                vm.grant.performanceSchedule = null;
                vm.grant.performanceTreatmentType = "";
                vm.grant.planId = 0;
                vm.grant.planProvisionOverride = {
                    allowEarlyExercise: false,
                    requireExerciseApproval: false,
                    terminationOverrides: []
                };
                vm.grant.purchasePrice = 0;
                vm.grant.releaseAtTermination = false;
                vm.grant.releaseDateAfterDeferral = null;
                vm.grant.retirementEligibilityDate = null;
                vm.grant.servicePeriodOverrides = [];
                vm.grant.shareBalance = 0;
                vm.grant.sharesCancelled = 0;
                vm.grant.sharesGranted = 0;
                vm.grant.sharesCancelledDueToPerformance = 0;
                vm.grant.sharesScheduledToVest = 0;
                vm.grant.sharesWithheldForTaxes = 0;
                vm.grant.specialInstructions = "None";
                vm.grant.supportsEarlyExercise = false;
                vm.grant.suspenseEffectiveDate = null;
                vm.grant.suspenseReleaseDate = null;
                vm.grant.systemEntryDate = new Date();
                vm.grant.targetSharesGranted = 0;
                vm.grant.treatmentOfUnvestedSharesOnTerm = {};
                vm.grant.vestingScheduleId = 0;
                vm.grant.vestingStartDate = null;
                vm.grant.vestingTemplateId = 0;
                vm.grant.performanceAwardType = ""; // for new grant
                vm.grant.validationMessage = "";
                vm.grant.originalSharesGranted = 0;
                vm.grant.originalSharesAwarded = 0;
                vm.grant.piuVestingType = "";
                vm.grant.piuReq100PctVesting = false;
                vm.grant.piuDistributionMethod = "";
            }

            function setAwardType(awardType, isPerformance) {
                switch (awardType) {
                case 'CPSUB':
                    updateGrantSettings(true, true, false, false);
                    break;
                case 'CPSUM':
                    updateGrantSettings(true, true, false, false);
                    break;
                case 'CRSU':
                    updateGrantSettings(true, false, false, false);
                    break;
                case 'CSAR':
                    updateGrantSettings(false, false, true, false);
                    break;
                case 'ISO':
                    updateGrantSettings(false, false, true, false);
                    break;
                case 'NQSO':
                    updateGrantSettings(false, false, true, false);
                    break;
                case 'PNQ':
                    updateGrantSettings(false, false, true, true);
                    break;
                case 'PSSB':
                    updateGrantSettings(true, true, false, false);
                    break;
                case 'PSSM':
                    updateGrantSettings(true, true, false, false);
                    break;
                case 'PSUB':
                    updateGrantSettings(true, true, false, false);
                    break;
                case 'PSUM':
                    updateGrantSettings(true, true, false, false);
                    break;
                case 'A':
                case 'RSA':
                    updateGrantSettings(true, false, false, false);
                    break;
                case 'RSP':
                    updateGrantSettings(true, false, false, false);
                    break;
                case 'U':
                case 'RSU':
                    updateGrantSettings(true, false, false, false);
                    break;
                case 'SSAR':
                    updateGrantSettings(false, false, true, false);
                    break;
                case 'PIU':
                case 'PPIU':
                    updateGrantSettings(true, isPerformance, false, false);
                    break;
                default:
                    updateGrantSettings(false, false, false, false);
                }
            }

            function updateGrantSettings(isAward, isPerformanceAward, isOption, isPerformanceOption) {
                vm.isAward = isAward;
                vm.isPerformanceAward = isPerformanceAward;
                vm.isOption = isOption;
                vm.isPerformanceOption = isPerformanceOption;
            }

            vm.validateIso422d = function(grantId) {
                var isValidPromise = grantGateway.validateIso422d(grantId);
                return isValidPromise;
            };

            // create new stock options
            vm.createISO = function(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
                var createPromise =
                    grantGateway.createISO(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422);
                return createPromise;
            }

            vm.createNQSO = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createNQSO(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createSSAR = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createSSAR(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createCSAR = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createCSAR(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            // create new restricted awards
            vm.createRSU = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createRSU(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createRSA = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createRSA(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createRSP = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createRSP(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createCRSU = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createCRSU(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createPIU = function (newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPIU(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            // create new performance awards
            vm.createCPSUB = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createCPSUB(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createCPSUM = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createCPSUM(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createPSSB = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPSSB(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createPSSM = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPSSM(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createPSUB = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPSUB(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createPSUM = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPSUM(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            vm.createPPIU = function (newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPPIU(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            // Delete grants
            vm.deleteOption = function(grantId) {
                var deletePromise = grantGateway.deleteOption(grantId);
                return deletePromise;
            }

            vm.deletePerformanceOption = function(grantId) {
                var deletePromise = grantGateway.deletePerformanceOption(grantId);
                return deletePromise;
            }

            vm.deleteRestrictedAward = function(grantId) {
                var deletePromise = grantGateway.deleteRestrictedAward(grantId);
                return deletePromise;
            }

            vm.deletePerformanceAward = function(grantId) {
                var deletePromise = grantGateway.deletePerformanceAward(grantId);
                return deletePromise;
            }

            vm.deleteProfitInterest = (grantId, performanceAwardType) => {
                var deletePromise;
                if (["Multiplier", "Banking"].indexOf(performanceAwardType) >= 0) {
                    deletePromise = grantGateway.deletePpiuAward(grantId);
                } else {
                    deletePromise = grantGateway.deletePiuAward(grantId);
                }
                return deletePromise;
            }

            // create performance options
            vm.createPNQ = function(newGrantDTO, isValidateOnly, isCancelReplace) {
                var createPromise = grantGateway.createPNQ(newGrantDTO, isValidateOnly, isCancelReplace);
                return createPromise;
            }

            // isodd CRUD
            vm.createISODD = function(awardId, isoddDTO) {
                var createPromise = grantGateway.createISODD(awardId, isoddDTO);
                return createPromise;
            }

            vm.getISODDs = function(awardId) {
                var getPromise = grantGateway.getISODDs(awardId);
                return getPromise;
            }

            vm.updateISODD = function(awardId, isoddId, isoddDTO) {
                var updatePromise = grantGateway.updateISODD(awardId, isoddId, isoddDTO);
                return updatePromise;
            }

            vm.deleteISODD = function(awardId, isoddId) {
                var deletePromise = grantGateway.deleteISODD(awardId, isoddId);
                return deletePromise;
            }

            // grant udpate functions
            // performance option update
            vm.updatePNQ = function(grantId, pnqObj) {
                var updatePromise = grantGateway.updatePNQ(grantId, pnqObj);
                return updatePromise;
            }

            // restricted awards update
            vm.updateRSU = function(grantId, rsuObj) {
                var updatePromise = grantGateway.updateRSU(grantId, rsuObj);
                return updatePromise;
            }

            vm.updateRSA = function(grantId, rsaObj) {
                var updatePromise = grantGateway.updateRSA(grantId, rsaObj);
                return updatePromise;
            }

            vm.updateRSP = function(grantId, rspObj) {
                var updatePromise = grantGateway.updateRSP(grantId, rspObj);
                return updatePromise;
            }

            vm.updateCRSU = function(grantId, crsuObj) {
                var updatePromise = grantGateway.updateCRSU(grantId, crsuObj);
                return updatePromise;
            }

            vm.updatePIU = function (grantId, piuObj) {
                var updatePromise;
                if (vm.grant.piuVestingType === "Performance Based") {
                    updatePromise = grantGateway.updatePPIU(grantId, piuObj);
                } else { 
                    updatePromise = grantGateway.updatePIU(grantId, piuObj);
                }
                return updatePromise;
            }

            // performance award update
            vm.updateCPSUB = function(grantId, cpsubObj) {
                var updatePromise = grantGateway.updateCPSUB(grantId, cpsubObj);
                return updatePromise;
            }

            vm.updateCPSUM = function(grantId, cpsumObj) {
                var updatePromise = grantGateway.updateCPSUM(grantId, cpsumObj);
                return updatePromise;
            }

            vm.updatePSSB = function(grantId, pssbObj) {
                var updatePromise = grantGateway.updatePSSB(grantId, pssbObj);
                return updatePromise;
            }

            vm.updatePSSM = function(grantId, pssmObj) {
                var updatePromise = grantGateway.updatePSSM(grantId, pssmObj);
                return updatePromise;
            }

            vm.updatePSUB = function(grantId, psubObj) {
                var updatePromise = grantGateway.updatePSUB(grantId, psubObj);
                return updatePromise;
            }

            vm.updatePSUM = function(grantId, psumObj) {
                var updatePromise = grantGateway.updatePSUM(grantId, psumObj);
                return updatePromise;
            }

            vm.updatePPIU = function(grantId, piuObj) {
                var updatePromise = grantGateway.updatePIU(grantId, piuObj);
                return updatePromise;
            }

            // options update 
            vm.updateISO = function(grantId, isoObj) {
                var updatePromise = grantGateway.updateISO(grantId, isoObj);
                return updatePromise;
            }

            vm.updateNQSO = function(grantId, nqsoObj) {
                var updatePromise = grantGateway.updateNQSO(grantId, nqsoObj);
                return updatePromise;
            }

            vm.updateSSAR = function(grantId, ssarObj) {
                var updatePromise = grantGateway.updateSSAR(grantId, ssarObj);
                return updatePromise;
            }

            vm.updateCSAR = function(grantId, csarObj) {
                var updatePromise = grantGateway.updateCSAR(grantId, csarObj);
                return updatePromise;
            }

            // Cancellations
            vm.cancelOptions = function(grantId, cancellationDate) {
                var cancelPromise = grantGateway.cancelOptions(grantId, cancellationDate);
                return cancelPromise;
            }

            vm.cancelPerformanceOptions = function(grantId, cancellationDate) {
                var cancelPerformanceOptions = grantGateway.cancelPerformanceOptions(grantId, cancellationDate);
                return cancelPerformanceOptions;
            }

            vm.cancelRestrictedAwards = function(grantId, sharesToCancel, cancellationDate) {
                var cancelRestrictedAwards =
                    grantGateway.cancelRestrictedAwards(grantId, sharesToCancel, cancellationDate);
                return cancelRestrictedAwards;
            }

            vm.cancelPerformanceAwards = function(grantId, sharesToCancel, cancellationDate) {
                var cancelPerformanceAwards =
                    grantGateway.cancelPerformanceAwards(grantId, sharesToCancel, cancellationDate);
                return cancelPerformanceAwards;
            }

            vm.modifyVestingSchedule = function(schedule) {
                var modifyPromise = grantGateway.modifyVestingSchedule(schedule);
                return modifyPromise;
            }

            vm.createNewVestingSchedule = function(schedule) {
                var createNewSchedulePromise = grantGateway.createNewVestingSchedule(schedule);
                return createNewSchedulePromise;
            }

            vm.deleteVestingSchedule = function(vestingScheduleid, vestingStart) {
                var deletePromise = grantGateway.deleteVestingSchedule(vestingScheduleid, vestingStart);
                return deletePromise;
            }

            // activate RS and Options
            vm.activateAllRS = function() {
                var activatePromise = grantGateway.activateAllRS();
                return activatePromise;
            }

            vm.activateAllOptions = function() {
                var activatePromise = grantGateway.activateAllOptions();
                return activatePromise;
            }

            vm.activateRS = function(grantId) {
                var activatePromise = grantGateway.activateRS(grantId);
                return activatePromise;
            }

            vm.activateRsAwards = function(grantIds) {
                var activatePromise = grantGateway.activateRsAwards(grantIds);
                return activatePromise;
            }

            vm.activateOption = function(grantId) {
                var activatePromise = grantGateway.activateOption(grantId);
                return activatePromise;
            }

            // view/process event for RS
            vm.getEventOptionsForRS = function() {
                var getPromise = grantGateway.getEventOptionsForRS();
                return getPromise;
            }

            vm.getAwardsForRs = function(eventFilters) {
                var getPromise = grantGateway.getAwardsForRS(eventFilters);
                return getPromise;
            }

            vm.processAwardsForRS = function(processInterimSelectedAward) {
                var savePromise = grantGateway.processAwardsForRS(processInterimSelectedAward);
                return savePromise;
            }

            //vm.deleteEventsForRS = function (awardTypeCode, fromDate, toDate, grantPackageCodeId, dateType) {
            //    var deletePromise = grantGateway.deleteEventsForRS(awardTypeCode, fromDate, toDate, grantPackageCodeId, dateType);
            //    return deletePromise;
            //}

            // view/process event for performance
            vm.getEventTypesForPerf = function() {
                var getPromise = grantGateway.getEventTypesForPerf();
                return getPromise;
            }

            vm.getRecordsForPerfEvents = function(processPerfAwardFilters) {
                var getPromise = grantGateway.getRecordsForPerfEvents(processPerfAwardFilters);
                return getPromise;
            }

            vm.processPerfEvents = function(processPerformanceAward,
                performanceEventType,
                performanceAwardType,
                performanceFactor) {
                var getPromise = grantGateway.processPerfEvents(processPerformanceAward,
                    performanceEventType,
                    performanceAwardType,
                    performanceFactor);
                return getPromise;
            }

            // view/process event for PIU
            vm.getEventTypesForPiu = () => {
                const getPromise = grantGateway.getEventTypesForPiu();
                return getPromise;
            }

            vm.getRecordsForPerfPiuEvents = function (eventFilters) {
                var getPromise = grantGateway.getRecordsForPerfPiuEvents(eventFilters);
                return getPromise;
            }

            vm.processPerfPiuEvents = (processInterimSelectedAward, performanceEventType, performanceAwardType, performanceFactor) => {
                const savePromise = grantGateway.processPerfPiuEvents(processInterimSelectedAward, performanceEventType, performanceAwardType, performanceFactor);
                return savePromise;
            }

            vm.getRecordsForPiuEvents = (eventFilters) => {
                const getPromise = grantGateway.getRecordsForPiuEvents(eventFilters);
                return getPromise;
            }

            vm.processPiuEvents = (processInterimSelectedAward) => {
                const savePromise = grantGateway.processPiuEvents(processInterimSelectedAward);
                return savePromise;
            }


            vm.getRecordsForPiuRepurchase = (eventFilters) => {
                const getPromise = grantGateway.getRecordsForPiuRepurchase(eventFilters);
                return getPromise;
            }

            vm.processPiuRepurchase = (processInterimSelectedAward) => {
                const savePromise = grantGateway.processPiuRepurchase(processInterimSelectedAward);
                return savePromise;
            }


            vm.deleteTaxableEvents = function(taxableEventId) {
                var deletePromise = grantGateway.deleteTaxableEvents(taxableEventId);
                return deletePromise;
            }

            vm.deleteExercise = function(exerciseId) {
                var deletePromise = grantGateway.deleteExercise(exerciseId);
                return deletePromise;
            };

            vm.deletePiuRepurchase = (repurchaseEventId: number): ng.IPromise<any> => {
                return grantGateway.deletePiuRepurchase(repurchaseEventId);
            }

            // update grant status 
            vm.updateGrantActionStatusForRs = function(awardId, specialInstructionsCode, statusCode) {
                var putPromise =
                    grantGateway.updateGrantActionStatusForRs(awardId, specialInstructionsCode, statusCode);
                return putPromise;
            }

            vm.updateGrantActionStatusForOption = function(grantId, specialInstructionsCode, statusCode) {
                var putPromise =
                    grantGateway.updateGrantActionStatusForOption(grantId, specialInstructionsCode, statusCode);
                return putPromise;
            }

            vm.getGrantPackageResponseForOption = function(grantId) {
                var getPromise = grantGateway.getGrantPackageResponseForOption(grantId);
                return getPromise;
            }

            vm.getGrantPackageResponseForRs = function(awardId) {
                var getPromise = grantGateway.getGrantPackageResponseForRs(awardId);
                return getPromise;
            }


            // delete grant function switcher
            vm.deleteMethodCaller = grantee => {
                switch (grantee.awardType) {
                case 'ISO':
                case 'NQSO':
                case 'SSAR':
                case 'CSAR':
                    return this.deleteOption(grantee.id);
                case 'RSA':
                case 'RSP':
                case 'RSU':
                case 'CRSU':
                    return this.deleteRestrictedAward(grantee.id);
                case 'PSS':
                case 'PSSM':
                case 'PSSB':
                case 'PSU':
                case 'PSUM':
                case 'PSUB':
                case 'CPSU':
                case 'CPSUM':
                case 'CPSUB':
                    return this.deletePerformanceAward(grantee.id);
                case 'PNQ':
                    return this.deletePerformanceOption(grantee.id);
                case 'PIU':
                    return this.deleteProfitInterest(grantee.id, grantee.performanceAwardType);
                }
                return null;
            };

            // update grant function switcher
            vm.updateMethodCaller = function(grantId, grantObj) {
                switch (grantObj.awardType) {
                case 'ISO':
                    return vm.updateISO(grantId, grantObj);
                case 'NQSO':
                    return vm.updateNQSO(grantId, grantObj);
                case 'SSAR':
                    return vm.updateSSAR(grantId, grantObj);
                case 'CSAR':
                    return vm.updateCSAR(grantId, grantObj);
                case 'RSA':
                    return vm.updateRSA(grantId, grantObj);
                case 'RSP':
                    return vm.updateRSP(grantId, grantObj);
                case 'RSU':
                    return vm.updateRSU(grantId, grantObj);
                case 'CRSU':
                    return vm.updateCRSU(grantId, grantObj);
                case 'PSSM':
                    return vm.updatePSSM(grantId, grantObj);
                case 'PSSB':
                    return vm.updatePSSB(grantId, grantObj);
                case 'PSUM':
                    return vm.updatePSUM(grantId, grantObj);
                case 'PSUB':
                    return vm.updatePSUB(grantId, grantObj);
                case 'CPSUM':
                    return vm.updateCPSUM(grantId, grantObj);
                case 'CPSUB':
                    return vm.updateCPSUB(grantId, grantObj);
                case 'PNQ':
                    return vm.updatePNQ(grantId, grantObj);
                case 'PIU':
                    return vm.updatePIU(grantId, grantObj);
                }
                return null;
            };

            vm.getGrantPriceForISO = function(models) {
                var postPromise = grantGateway.getGrantPriceForISO(models);
                return postPromise;
            };

            vm.propToArray = function(objects) {
                return gatewaySvc.propToArray(objects);
            };

            vm.isOptionGrant = function(grantType) {
                return ["ISO", "PNQ", "NQSO", "SSAR", "CSAR"].indexOf(grantType) > -1;
            }

            // deu vesting schedule
            vm.getDEUVestingScheduleDetails = function(divEquivId) {
                var getPromise = grantGateway.getDEUVestingScheduleDetails(divEquivId);
                return getPromise;
            }

            vm.getDEVestingSegments = function(divEquivId, asOfDate, deVestingSegments) {
                var getPromise = grantGateway.getDEVestingSegments(divEquivId, asOfDate, deVestingSegments);
                return getPromise;
            };

            //get deu cancellation details for cancellation screen
            vm.getDeuCancellationDetails = function(awardId, asOfDate) {
                var getPromise = grantGateway.getDeuCancellationDetails(awardId, asOfDate);
                return getPromise;
            };

            vm.updateDEUVestingScheduleDetails = function(deVestingScheduleDetails) {
                var putPromise = grantGateway.updateDEUVestingScheduleDetails(deVestingScheduleDetails);
                return putPromise;
            }


            vm.getAvailableSharesToCancelForAwards = function(awardId, cancellationDate) {
                var promise = grantGateway.getAvailableSharesToCancelForAwards(awardId, cancellationDate);
                return promise;
            };


            vm.updateAwardCancellationDetails = function(awardId, simpleCancellationDto) {
                var promise = grantGateway.updateAwardCancellationDetails(awardId, simpleCancellationDto);
                return promise;
            };


            vm.cancelAward = function(awardId, cancellation) {
                var promise = grantGateway.cancelAward(awardId, cancellation);
                return promise;
            };


            vm.updatePerformanceRsCancellationDetails = function(awardId, simpleCancellationDto) {
                var promise = grantGateway.updatePerformanceRsCancellationDetails(awardId, simpleCancellationDto);
                return promise;
            };


            vm.cancelPerformanceAward = function(awardId, cancellation) {
                var promise = grantGateway.cancelPerformanceAward(awardId, cancellation);
                return promise;
            };


            vm.updateOptionCancellationDetails = function(grantId, simpleCancellationDto) {
                var promise = grantGateway.updateOptionCancellationDetails(grantId, simpleCancellationDto);
                return promise;
            };

            vm.cancelOption = function(grantId, cancellation) {
                var promise = grantGateway.cancelOption(grantId, cancellation);
                return promise;
            };


            vm.cancelPerformanceOption = function(grantId, cancellation) {
                var promise = grantGateway.cancelPerformanceOption(grantId, cancellation);
                return promise;
            };

            // performance cycle segment
            vm.updateVestingSchedPromise = function(vestSchedObj, vestingSchedId) {
                var promise = grantGateway.updateVestingSchedPromise(vestSchedObj, vestingSchedId);
                return promise;
            };

            vm.deleteAwardCancellations = function(awardId, cancellationId) {
                var promise = grantGateway.deleteAwardCancellations(awardId, cancellationId);
                return promise;
            };

            vm.deletePerformanceAwardCancellations = function(awardId, cancellationId) {
                var promise = grantGateway.deletePerformanceAwardCancellations(awardId, cancellationId);
                return promise;
            };

            vm.deleteOptionCancellations = function(grantId, cancellationId) {
                var promise = grantGateway.deleteOptionCancellations(grantId, cancellationId);
                return promise;
            };


            // build data for the view grant package modal page.
            // It is to make the data independent in the modal so that any unsaved change in the grant detail will bind
            // to the fields in the modal.
            vm.buildModelsForViewPackageModal = function() {
                var price = vm.grant.marketPriceAtAward;

                return {
                    displayName: vm.grant.equityHolder.displayName,
                    equityHolderCode: vm.grant.equityHolder.equityHolderCode,
                    awardNumber: vm.grant.awardNumber,
                    awardType: vm.grant.awardType,
                    grantDate: vm.grant.grantDate,
                    grantPrice: price || price === 0 ? price : vm.grant.grantPrice,
                    sharesGranted: vm.grant.sharesGranted,
                    grantActionSetup: vm.grant.grantActionSetup,
                    grantActionStatus: vm.grant.grantActionStatus,
                    grantActionStatusChangedBy: vm.grant.grantActionStatusChangedBy,
                    grantActionStatusChangedByName: vm.grant.grantActionStatusChangedByName,
                    grantActionStatusChangedByDate: vm.grant.grantActionStatusChangedByDate,
                    specialInstructions: vm.grant.specialInstructions,
                    shouldUpdatePackageData: false

                }

            }

            // returning a new isodd
            vm.getEmptyISODD = function() {

                return {
                    exerciseSequenceNumber: null,
                    clientDispositionNumber: null,
                    exerciseDate: new Date(),
                    fairMarketPriceOnExercise: null,
                    dispositionDate: null,
                    marketPriceOnDispositionDate: null,
                    sharesDisposed: null,
                    source: null,
                    ordinaryIncome: null,
                    transactionAmount: null
                }
            }

        }

    })();
}