(function () {
    angular.module('admin.grants').service('grantService', svcFn);

    svcFn.$inject = ["grantGateway", "gatewaySvc", "$q"];
    function svcFn(grantGateway, gatewaySvc, $q) {
        var me = this;
        me.grant = {};
        me.grantId = 0;
        me.isInitialized = { intialized: false };
        me.isAward = false;
        me.isPerformanceAward = false;
        me.isOption = false;
        me.isPerformanceOption = false;
        me.assignAwardType = setAwardType;
        me.initialize = initFn;
        me.loadOptions = initOptionsFn;
        me.isLoadingDetails = true;
        me.isLoadingGrid = { active: true };
        me.awardOptions = {
            plans: [], vestingTemplates: [], singleSegmentVestingTemplates: [], grantPackageCodes: [], performanceSchedules: [],
            awardLabels: [], grantTypes: [], grantActionSetup: [], performanceTypes: [], RSEventTypes: [],
            performanceEventTypes: [], divEquivalentConfigs: []
        };
        me.grantPackageModels = {};
        me.retirementEligibilityDateHolder = null;

        //setting fixed options
        me.awardOptions.grantTypes = ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"];
        me.awardOptions.grantActionSetup = ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required", "Acceptance Enforced"];
        me.awardOptions.specialInstructions = ["None", "Bypass", "No Reporting", "Special Process"];
        me.awardOptions.performanceTreatmentTypes = ["Market", "Performance"];
        me.awardOptions.cancellationReasons = ["Termination", "Performance", "Expiration", "Modification"];
        me.awardOptions.terminationActions = ["Forfeit", "Accelerate", "Continue Vest"];
        me.awardOptions.performanceAwardTypes = ["Multiplier", "Banking"];
        me.awardOptions.isoddSources = ["At Exercise (SDS)", "At Exercise (WHTC)", "At Exercise (SDS/WHTC)", "Sale", "Gift", "Other"];

        me.schedule = {};

        // new grant variables
        me.totalAvailableRows = 0;
        me.currentDisplayedRows = [];
        me.preselectedGrantees = { rows: [] };
        me.isGranteeListTouched = false;
        // entry point init
        createDefaultGrant();

        // get participant list
        me.getParticipantList = function (pageSize, pageNum, asOfDate, filters, sort) {
            var participantListPromise = grantGateway.getParticipantListPromise(pageSize, pageNum, asOfDate, filters, sort);
            return participantListPromise;
        }

        me.getResidenceAddressHistory = function (equityHolderId) {
            var getPromise = grantGateway.getResidenceAddressHistory(equityHolderId);
            return getPromise;
        }

        // get performance cycle list 
        me.getPerfcycleParameters = function () {
            var getPromise = grantGateway.getPerfcycleParameters();
            return getPromise;
        }

        me.getDocuments = function (grantPackageCodeId) {
            var getPromise = grantGateway.getDocuments(grantPackageCodeId);
            return getPromise;
        }

        me.getDocumentFile = function (documentId, viewGrantPackage, grantId, grantType) {
            var getPromise = grantGateway.getDocumentFile(documentId, viewGrantPackage, grantId, grantType);
            return getPromise;
        }

        me.initializeForNewGrant = function () {
            initOptionsFn();
            createDefaultGrant();
            //set the following properties to empty for required field validations
            me.grant.planId = "";
            me.grant.vestingTemplateId = "";
        };

        me.initForRSViewProcessEvents = function () {
            me.isInitialized.intialized = false;

            me.processAward = {};

            var getOptionPromise = grantGateway.getEventOptionsForRS();
            getOptionPromise.then(function (result) {
                var eventItems = gatewaySvc.propToArray(result.eventTypes);
                eventItems.forEach(function (item) {
                    item.id = item.id;
                    me.awardOptions.RSEventTypes.push(item);
                });

                me.isInitialized.intialized = true;

            });
        }

        me.initForPerformanceEvents = function () {
            me.isInitialized.intialized = false;

            me.processPerformanceAward = {};
            me.selectedEventType = "";
            me.selectedModel = null;
            me.performanceFactor = null;

            me.processPerfAwardFilters = {};

            // for Performance NQ Vesting (1), vest with release (2), vest with deferral (3), CPSU Payout with Release 
            me.vestBeginDate = new Date("1/1/1990");
            me.vestEndDate = new Date();
            
            // for Performance Banking (0), vest with deferral, vest with release, CPSU Payout with Release (4), deferred release (5)
            me.grantTypes = "";

            // for Performance Banking
            me.beginDate = new Date("1/1/1990");
            me.endDate = new Date();

            // for performance view records
            me.perfGrantNumber = null;

            var getOptionPromise = grantGateway.getEventTypesForPerf();
            getOptionPromise.then(function (result) {
                var eventItems = gatewaySvc.propToArray(result.eventTypes);
                eventItems.forEach(function (item) {
                    item.id = Number(item.id);
                    me.awardOptions.performanceEventTypes.push(item);
                });

                var modelItems = gatewaySvc.propToArray(result.performanceModel);
                me.awardOptions.performanceAwardTypes = [];
                modelItems.forEach(function (item) {
                    item.id = Number(item.id);
                    me.awardOptions.performanceAwardTypes.push(item);
                });

                me.isInitialized.intialized = true;

            });
        }

        me.getAwardSharesOutstanding = function (awardId, asOfDate) {
            var sharesOutstandingPromise = grantGateway.getAwardSharesOutstanding(awardId, asOfDate);
            return sharesOutstandingPromise;
        };

        me.getOptionsSharesOutstanding = function (awardId, asOfDate) {
            var sharesOutstandingPromise = grantGateway.getOptionsSharesOutstanding(awardId, asOfDate);
            return sharesOutstandingPromise;
        };

        me.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType) {
            var marketPricePromise = grantGateway.getMarketPrice(asOfDate, stockOptionPlanId, grantType);
            return marketPricePromise;
        };

        me.getPlan = function (planId) {
            var getPromise = grantGateway.getPlan(planId);
            return getPromise;
        }

        function initOptionsFn() {

            var optionsPromise = grantGateway.getAwardOptions();
            optionsPromise.then(function (result) {

                me.awardOptions.plans = [];
                me.awardOptions.vestingTemplates = [];
                me.awardOptions.singleSegmentVestingTemplates = [];
                me.awardOptions.nonBankingVestingTemplates = []; // vesting templates for cancel/replace grant page, for non-banking performance grant type 
                me.awardOptions.grantPackageCodes = [];
                me.awardOptions.performanceSchedules = [];
                me.awardOptions.cancelReplacePerformanceSchedules = []; // used to store the performance schedules for cancel/replace 
                me.awardOptions.awardLabels = [];

                var planItems = gatewaySvc.propToArray(result.plans);
                planItems.forEach(function (item) {
                    item.id = parseInt(item.id);
                    me.awardOptions.plans.push(item);
                });
                me.awardOptions.vestingTemplates = result.vestingTemplates;

                // this will be overridden by singleSegmentVestingTemplates if performance grant type is banking, so deep copy it.
                me.awardOptions.nonBankingVestingTemplates = angular.copy(result.vestingTemplates);

                me.awardOptions.vestingTemplates.forEach(function (template) {

                    if (template.vestingTemplateSegments &&
                        template.vestingTemplateSegments.length === 1 &&
                        template.vestingTemplateSegments[0].vestFrequency === 'Once at End') {
                        me.awardOptions.singleSegmentVestingTemplates.push(template);
                    }
                });

                var gpcItems = gatewaySvc.propToArray(result.grantPackageCodes);
                //sort alphabetically
                gpcItems = _.sortBy(gpcItems, 'value');
                gpcItems.forEach(function (item) {
                    item.id = parseInt(item.id);
                    me.awardOptions.grantPackageCodes.push(item);
                });
                var perfItems = result.performanceSchedules;
                perfItems.forEach(function (item) {
                    item.id = parseInt(item.id);
                    item.value = item.cycleScheduleName;
                    me.awardOptions.performanceSchedules.push(item);
                });

                me.awardOptions.cancelReplacePerformanceSchedules = angular.copy(me.awardOptions.performanceSchedules);
                me.awardOptions.awardLabels = result.awardLabels;
                me.isLoadingDetails = false;
            });
            return optionsPromise;
        }

        function initFn() {

            if (me.isInitialized.initialized === true) {
                return null;
            }

            initOptionsFn();
            var dataPromises = {};
            if (me.isPerformanceAward) {

                dataPromises.grant = grantGateway.getPerformanceAward(me.grantId);
                dataPromises.taxableEvents = grantGateway.getTaxableEvents(me.grantId);
                dataPromises.securityTransactions = grantGateway.getSecurityTransactions(me.grantId);
                dataPromises.dividendEquivalents = grantGateway.getDividendEquivalents(me.grantId);

            } else if (me.isAward) {

                dataPromises.grant = grantGateway.getAward(me.grantId);
                dataPromises.taxableEvents = grantGateway.getTaxableEvents(me.grantId);
                dataPromises.securityTransactions = grantGateway.getSecurityTransactions(me.grantId);
                dataPromises.dividendEquivalents = grantGateway.getDividendEquivalents(me.grantId);

            } else if (me.isPerformanceOption) {

                dataPromises.grant = grantGateway.getPerformanceGrant(me.grantId);
                dataPromises.exercises = grantGateway.getExercises(me.grantId);

            } else if (me.isOption) {

                dataPromises.grant = grantGateway.getGrant(me.grantId);
                dataPromises.exercises = grantGateway.getExercises(me.grantId);
                dataPromises.isodds = grantGateway.getISODDs(me.grantId);

            } else {
                // default empty object
                createDefaultGrant();
                me.isInitialized.initialized = true;
                return null;
            }

            $q.all(dataPromises).then(function (results) {

                // store grant
                me.grant = results.grant;
                me.grant.cancellations.forEach(function (item) {
                    item.cancellationDate = new Date(item.cancellationDate);
                    item.systemEntryDate = new Date(item.systemEntryDate);
                    item.effectiveDate = new Date(item.effectiveDate);
                });
                me.grant.accountingCreateDate = new Date(me.grant.accountingCreateDate);
                me.grant.grantDate = new Date(me.grant.grantDate);
                if (me.grant.grantActionStatusChangedByDate) {
                    me.grant.grantActionStatusChangedByDate = moment(new Date(me.grant.grantActionStatusChangedByDate)).format('MM/DD/YYYY h:mm a');
                }
                if (me.grant.grantActionDate) {
                    me.grant.grantActionDate = new Date(me.grant.grantActionDate);
                }
                if (me.grant.exerciseExpirationDate) {
                    me.grant.exerciseExpirationDate = new Date(me.grant.exerciseExpirationDate);
                }
                if (!me.grant.dividendEquivalentType) {
                    me.grant.dividendEquivalentType = 'N/A';
                }

                if (['CPSU', 'CPSUM', 'CPSUB', 'CRSU', 'PSU', 'PSUM', 'PSUB', 'RSU'].indexOf(me.grant.awardType) >= 0) {
                    var promise = grantGateway.getDividendEquivalentOptions(me.grant.planId);
                    promise.then(function(divConfig) {
                        var awardType;
                        if (me.grant.awardType === 'CPSUM' || me.grant.awardType === 'CPSUB') {
                            awardType = 'CPSU';
                        } else if (me.grant.awardType === 'PSUM' || me.grant.awardType === 'PSUB') {
                            awardType = 'PSU';
                        } else {
                            awardType = me.grant.awardType;
                        }
                        var planDivEquiSetting = _.find(divConfig.data,
                            function(item) { return item.awardType === awardType; });
                        if (planDivEquiSetting) {
                            var divOptions = [];
                            if (planDivEquiSetting.dividendEquivalentType === 'N/A') {
                                divOptions.push('N/A');
                                if (me.grant.dividendEquivalentType !== planDivEquiSetting.dividendEquivalentType) {
                                    divOptions.push(me.grant.dividendEquivalentType);
                                }
                            } else if (planDivEquiSetting.dividendEquivalentType === 'Cash') {
                                divOptions.push('N/A');
                                if (me.grant.dividendEquivalentType === 'Either Cash Or Stock') {
                                    divOptions.push('Either Cash Or Stock');
                                }
                                divOptions.push('Cash');
                                if (me.grant.dividendEquivalentType === 'Stock') {
                                    divOptions.push('Stock');
                                }
                            } else if (planDivEquiSetting.dividendEquivalentType === 'Stock') {
                                divOptions.push('N/A');
                                if (me.grant.dividendEquivalentType === 'Either Cash Or Stock') {
                                    divOptions.push('Either Cash Or Stock');
                                }
                                if (me.grant.dividendEquivalentType === 'Cash') {
                                    divOptions.push('Cash');
                                }
                                divOptions.push('Stock');
                            } else {
                                divOptions.push('N/A');
                                divOptions.push('Either Cash Or Stock');
                                divOptions.push('Cash');
                                divOptions.push('Stock');
                            }

                            me.awardOptions.divEquivalentConfigs = divOptions;
                        }
                    });
                } else {
                    me.awardOptions.divEquivalentConfigs = [];
                    me.awardOptions.divEquivalentConfigs.push('N/A');
                }

                // If there are no grant code labels then defines the default labels 
                if (me.grant.grantCodes) {
                    var grantCodes = [];
                    for (var i = 1; i <= 10; i++) {
                        var grantItem = null;
                        for (var k = 0; k < me.grant.grantCodes.length; k++) {
                            if (me.grant.grantCodes[k].objectKey && me.grant.grantCodes[k].objectKey.indexOf("GRANTCODE" + i) > -1) {
                                grantItem = me.grant.grantCodes[k];
                                break;
                            }
                        }
                        if (grantItem === null) {
                            grantItem = { objectKey: "GRANTCODE" + i, controlType: "text", isChecked: false, isRequired: false, objectValue: "GRANT FIELD " + i };
                        }
                        grantCodes.push(grantItem);
                    }
                    me.grant.grantCodes = grantCodes;
                }

                if (me.grant.optionExpirationDate) {
                    me.grant.optionExpirationDate = new Date(me.grant.optionExpirationDate);
                }
                if (me.grant.systemEntryDate) {
                    me.grant.systemEntryDate = new Date(me.grant.systemEntryDate);
                }
                if (me.grant.vestingStartDate) {
                    me.grant.vestingStartDate = new Date(me.grant.vestingStartDate);
                }
                if (me.grant.filingDate83b) {
                    me.grant.filingDate83b = new Date(me.grant.filingDate83b);
                }
                if (me.grant.retirementEligibilityDate) {
                    //me.retirementEligibilityDateHolder = angular.copy(new Date(me.grant.retirementEligibilityDate));
                    me.grant.retirementEligibilityDate = new Date(me.grant.retirementEligibilityDate);
                }
                //} else if (me.grant.equityHolder.retirementEligibilityDate) {
                    //me.retirementEligibilityDateHolder = angular.copy(new Date(me.grant.equityHolder.retirementEligibilityDate););
                //    me.grant.retirementEligibilityDate = angular
                //        .copy(new Date(me.grant.equityHolder.retirementEligibilityDate));
                //}
                if (me.grant.suspenseEffectiveDate) {
                    me.grant.suspenseEffectiveDate = new Date(me.grant.suspenseEffectiveDate);
                }
                if (me.grant.suspenseReleaseDate) {
                    me.grant.suspenseReleaseDate = new Date(me.grant.suspenseReleaseDate);
                }
                if (me.grant.releaseDateAfterDeferral) {
                    me.grant.releaseDateAfterDeferral = new Date(me.grant.releaseDateAfterDeferral);
                }
                if (me.grant.equityHolder.equityHolderCompanyInfo.terminationDate) {
                    me.grant.equityHolder.equityHolderCompanyInfo.terminationDate = new Date(me.grant.equityHolder.equityHolderCompanyInfo.terminationDate);
                }
                if (me.grant.equityHolder.equityHolderCompanyInfo.hireDate) {
                    me.grant.equityHolder.equityHolderCompanyInfo.hireDate = new Date(me.grant.equityHolder.equityHolderCompanyInfo.hireDate);
                }

                // rearrange termination overrides 
                if (me.grant.planProvisionOverride.terminationOverrides) {
                    var newTerms = [];
                    var voluntaryIndex = _.findIndex(me.grant.planProvisionOverride.terminationOverrides, { terminationType: 'Voluntary' });
                    var involuntaryIndex = _.findIndex(me.grant.planProvisionOverride.terminationOverrides, { terminationType: 'Involuntary' });
                    var causeIndex = _.findIndex(me.grant.planProvisionOverride.terminationOverrides, { terminationType: 'For Cause' });
                    var retirementIndex = _.findIndex(me.grant.planProvisionOverride.terminationOverrides, { terminationType: 'Retirement' });
                    var disabilityIndex = _.findIndex(me.grant.planProvisionOverride.terminationOverrides, { terminationType: 'Disability' });
                    var deathIndex = _.findIndex(me.grant.planProvisionOverride.terminationOverrides, { terminationType: 'Death' });
                    newTerms.push(me.grant.planProvisionOverride.terminationOverrides[voluntaryIndex]);
                    newTerms.push(me.grant.planProvisionOverride.terminationOverrides[involuntaryIndex]);
                    newTerms.push(me.grant.planProvisionOverride.terminationOverrides[causeIndex]);
                    newTerms.push(me.grant.planProvisionOverride.terminationOverrides[retirementIndex]);
                    newTerms.push(me.grant.planProvisionOverride.terminationOverrides[disabilityIndex]);
                    newTerms.push(me.grant.planProvisionOverride.terminationOverrides[deathIndex]);
                    me.grant.planProvisionOverride.terminationOverrides = newTerms;
                }


                // store taxableEvent
                if (results.taxableEvents) {
                    me.grant.taxableEvents = results.taxableEvents.data;
                }

                // store security transaction
                if (results.securityTransactions) {
                    me.grant.securityTransactions = results.securityTransactions.data;
                }

                // store dividend 
                if (results.dividendEquivalents) {
                    me.grant.dividendEquivalents = results.dividendEquivalents.data;
                }

                // store exercise
                if (results.exercises) {
                    me.grant.exercises = results.exercises.data;
                }

                // store ISODDs
                if (results.isodds) {
                    results.isodds.data.forEach(function (item) {

                        item.exerciseDate = item.exerciseDate ? new Date(item.exerciseDate) : null;
                        item.dispositionDate = item.dispositionDate ? new Date(item.dispositionDate) : null;
                    });
                    me.grant.isoDisqualifyingDispositions = results.isodds.data;

                }

                me.grant.originaVestingTemplateId = angular.copy(me.grant.vestingTemplateId);

                if (me.grant.vestingSchedules) {

                    me.schedule.effectiveDate = new Date();
                    me.schedule.awardNumber = me.grant.awardNumber;
                    me.schedule.vestingSchedules = [];

                    me.grant.vestingSchedules.forEach(function (itemSchedule) {
                        var vestingSchedule = {};
                        vestingSchedule.id = itemSchedule.id;
                        vestingSchedule.awardId = itemSchedule.awardId;
                        vestingSchedule.shares = itemSchedule.shares;
                        vestingSchedule.vestingStart = itemSchedule.vestingStart;
                        vestingSchedule.isOriginal = itemSchedule.isOriginal;
                        vestingSchedule.isgaapModified = itemSchedule.isgaapModified;
                        vestingSchedule.isisoNonComplicance = itemSchedule.isisoNonComplicance;
                        vestingSchedule.isAwardLocked = itemSchedule.isAwardLocked;
                        vestingSchedule.isPerformanceStockOptionsLocked = itemSchedule.isPerformanceStockOptionsLocked;
                        vestingSchedule.lockAll = itemSchedule.lockAll;
                        vestingSchedule.grantType = itemSchedule.grantType;
                        vestingSchedule.vestingSegments = [];

                        if (itemSchedule.vestingSegments) {
                            itemSchedule.vestingSegments.forEach(function (itemSegment) {
                                var segment = {};
                                segment.segmentNumber = itemSegment.segmentNumber;
                                segment.shares = itemSegment.shares;
                                segment.vestDate = new Date(itemSegment.vestDate);
                                segment.vestFrequency = itemSegment.vestFrequency;
                                segment.datePerformanceFactorApplied = itemSegment.datePerformanceFactorApplied;
                                segment.processed = itemSegment.processed;
                                segment.noDeleteRequired = false;
                                vestingSchedule.vestingSegments.push(segment);
                            });
                        }
                        me.schedule.vestingSchedules.push(vestingSchedule);
                    });
                }

                // set up data for vesting templates 
                if (me.grant.performanceAwardType) {

                    if (me.grant.performanceAwardType === 'Banking' || me.grant.awardType === 'PNQ') {
                        me.awardOptions.vestingTemplates = angular.copy(me.awardOptions.singleSegmentVestingTemplates);
                    }
                    else if (me.grant.performanceAwardType === 'Multiplier') {
                        me.grant.originialPerformanceScheduleId = me.grant.performanceScheduleId;

                        me.awardOptions.performanceSchedules = angular.copy(me.awardOptions.vestingTemplates);
                        me.grant.performanceScheduleId = me.grant.vestingTemplateId;

                        me.awardOptions.performanceSchedules.forEach(function (performanceSchedule) {
                            performanceSchedule.value = performanceSchedule.scheduleName;
                        });
                        me.awardOptions.performanceSchedules.unshift({ id: 0, value: "-- Custom --", scheduleName: "-- Custom --" });
                    }
                }

                var customTemplates = _.any(me.awardOptions.vestingTemplates, function(item){return item.id === 0;});
                if (me.grant.vestingTemplateId === 0 && !customTemplates) {
                    me.awardOptions.vestingTemplates.unshift({ id: 0, value: "-- Custom --", scheduleName: "-- Custom --" });
                }

                me.isInitialized.initialized = true;
            });


            return dataPromises;
        }

        function createDefaultGrant() {
            me.grant = {};
            me.grant.accountingCreateDate = null;
            me.grant.awardComment = '';
            me.grant.awardLabels = [];
            me.grant.awardNumber = '';
            me.grant.awardProcessingDefaults = [];
            me.grant.awardStatus = "Pending";
            me.grant.awardSuspensionType = "None";
            me.grant.awardType = null;
            me.grant.cancelledShares = 0;
            me.grant.deferCertificateUntilPurchase = false;
            me.grant.dividendEquivalentType = '';
            //me.grant.companyId = x; // do we need this?
            me.grant.employeeAwardAccountingMethod = "Fixed";
            me.grant.equityHolder = {};
            me.grant.exerciseRequiresApproval = false;
            me.grant.exercisableSharesVested = 0;
            me.grant.expenseOverrides = [];
            me.grant.expenseStartType = "Grant Date";
            me.grant.fairValueOverrides = [];
            me.grant.filingDate83b = null;
            me.grant.fmVatGrant = 0;
            me.grant.forfeitureRateOverrides = [];
            me.grant.grantActionSetup = "None";
            me.grant.grantActionStatus = "None";
            me.grant.grantDate = null;
            me.grant.grantPackageCode = "";
            me.grant.grantPrice = 0;
            me.grant.grantStatus = "Pending";
            me.grant.id = 0;
            me.grant.grantIdModified = 0;
            me.grant.incrementalShares = 0;
            me.grant.linkedGAAPModifiedCancelledOptions = [];
            me.grant.linkedCancelledGrant = "";
            me.grant.linkedRegrant = "";
            me.grant.marketPrice = 0;
            me.grant.marketPriceAtAward = 0;
            me.grant.minimumPerformanceFactor = 0;
            me.grant.maximumPerformanceFactor = 150;
            me.grant.opted83bElection = false;
            me.grant.optionExpirationDate = null;
            me.grant.performanceMetricSegments = [];
            me.grant.performanceSchedule = null;
            me.grant.performanceTreatmentType = "";
            me.grant.planId = 0;
            me.grant.planProvisionOverride = {
                allowEarlyExercise: false,
                requireExerciseApproval: false,
                terminationOverrides: []
            };
            me.grant.purchasePrice = 0;
            me.grant.releaseAtTermination = false;
            me.grant.releaseDateAfterDeferral = null;
            me.grant.retirementEligibilityDate = null;
            me.grant.servicePeriodOverrides = [];
            me.grant.shareBalance = 0;
            me.grant.sharesCancelled = 0;
            me.grant.sharesGranted = 0;
            me.grant.sharesCancelledDueToPerformance = 0;
            me.grant.sharesScheduledToVest = 0;
            me.grant.sharesWithheldForTaxes = 0;
            me.grant.specialInstructions = "None";
            me.grant.supportsEarlyExercise = false;
            me.grant.suspenseEffectiveDate = null;
            me.grant.suspenseReleaseDate = null;
            me.grant.systemEntryDate = new Date();
            me.grant.targetSharesGranted = 0;
            me.grant.treatmentOfUnvestedSharesOnTerm = {};
            me.grant.vestingScheduleId = 0;
            me.grant.vestingStartDate = null;
            me.grant.vestingTemplateId = 0;
            me.grant.performanceAwardType = ""; // for new grant
            me.grant.validationMessage = "";
            me.grant.originalSharesGranted = 0;
            me.grant.originalSharesAwarded = 0;
        }

        function setAwardType(awardType) {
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
                default:
                    updateGrantSettings(false, false, false, false);
            }
        }

        function updateGrantSettings(isAward, isPerformanceAward, isOption, isPerformanceOption) {
            me.isAward = isAward;
            me.isPerformanceAward = isPerformanceAward;
            me.isOption = isOption;
            me.isPerformanceOption = isPerformanceOption;
        }

        // create new stock options
        me.createISO = function (newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
            var createPromise = grantGateway.createISO(newGrantDTO, isValidateOnly, isCancelReplace, alsoValidateIRC422);
            return createPromise;
        }

        me.createNQSO = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createNQSO(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createSSAR = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createSSAR(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createCSAR = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createCSAR(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        // create new restricted awards
        me.createRSU = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createRSU(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createRSA = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createRSA(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createRSP = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createRSP(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createCRSU = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createCRSU(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        // create new performance awards
        me.createCPSUB = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createCPSUB(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createCPSUM = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createCPSUM(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createPSSB = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createPSSB(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createPSSM = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createPSSM(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createPSUB = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createPSUB(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        me.createPSUM = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createPSUM(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        // Delete grants
        me.deleteOption = function (grantId) {
            var deletePromise = grantGateway.deleteOption(grantId);
            return deletePromise;
        }

        me.deletePerformanceOption = function (grantId) {
            var deletePromise = grantGateway.deletePerformanceOption(grantId);
            return deletePromise;
        }

        me.deleteRestrictedAward = function (grantId) {
            var deletePromise = grantGateway.deleteRestrictedAward(grantId);
            return deletePromise;
        }

        me.deletePerformanceAward = function (grantId) {
            var deletePromise = grantGateway.deletePerformanceAward(grantId);
            return deletePromise;
        }

        // create performance options
        me.createPNQ = function (newGrantDTO, isValidateOnly, isCancelReplace) {
            var createPromise = grantGateway.createPNQ(newGrantDTO, isValidateOnly, isCancelReplace);
            return createPromise;
        }

        // isodd CRUD
        me.createISODD = function (awardId, isoddDTO) {
            var createPromise = grantGateway.createISODD(awardId, isoddDTO);
            return createPromise;
        }

        me.getISODDs = function (awardId) {
            var getPromise = grantGateway.getISODDs(awardId);
            return getPromise;
        }

        me.updateISODD = function (awardId, isoddId, isoddDTO) {
            var updatePromise = grantGateway.updateISODD(awardId, isoddId, isoddDTO);
            return updatePromise;
        }

        me.deleteISODD = function (awardId, isoddId) {
            var deletePromise = grantGateway.deleteISODD(awardId, isoddId);
            return deletePromise;
        }

        // grant udpate functions
        // performance option update
        me.updatePNQ = function (grantId, pnqObj) {
            var updatePromise = grantGateway.updatePNQ(grantId, pnqObj);
            return updatePromise;
        }

        // restricted awards update
        me.updateRSU = function (grantId, rsuObj) {
            var updatePromise = grantGateway.updateRSU(grantId, rsuObj);
            return updatePromise;
        }

        me.updateRSA = function (grantId, rsaObj) {
            var updatePromise = grantGateway.updateRSA(grantId, rsaObj);
            return updatePromise;
        }

        me.updateRSP = function (grantId, rspObj) {
            var updatePromise = grantGateway.updateRSP(grantId, rspObj);
            return updatePromise;
        }

        me.updateCRSU = function (grantId, crsuObj) {
            var updatePromise = grantGateway.updateCRSU(grantId, crsuObj);
            return updatePromise;
        }

        // performance award update
        me.updateCPSUB = function (grantId, cpsubObj) {
            var updatePromise = grantGateway.updateCPSUB(grantId, cpsubObj);
            return updatePromise;
        }

        me.updateCPSUM = function (grantId, cpsumObj) {
            var updatePromise = grantGateway.updateCPSUM(grantId, cpsumObj);
            return updatePromise;
        }

        me.updatePSSB = function (grantId, pssbObj) {
            var updatePromise = grantGateway.updatePSSB(grantId, pssbObj);
            return updatePromise;
        }

        me.updatePSSM = function (grantId, pssmObj) {
            var updatePromise = grantGateway.updatePSSM(grantId, pssmObj);
            return updatePromise;
        }

        me.updatePSUB = function (grantId, psubObj) {
            var updatePromise = grantGateway.updatePSUB(grantId, psubObj);
            return updatePromise;
        }

        me.updatePSUM = function (grantId, psumObj) {
            var updatePromise = grantGateway.updatePSUM(grantId, psumObj);
            return updatePromise;
        }

        // options update 
        me.updateISO = function (grantId, isoObj) {
            var updatePromise = grantGateway.updateISO(grantId, isoObj);
            return updatePromise;
        }

        me.updateNQSO = function (grantId, nqsoObj) {
            var updatePromise = grantGateway.updateNQSO(grantId, nqsoObj);
            return updatePromise;
        }

        me.updateSSAR = function (grantId, ssarObj) {
            var updatePromise = grantGateway.updateSSAR(grantId, ssarObj);
            return updatePromise;
        }

        me.updateCSAR = function (grantId, csarObj) {
            var updatePromise = grantGateway.updateCSAR(grantId, csarObj);
            return updatePromise;
        }

        // Cancellations
        me.cancelOptions = function (grantId, cancellationDate) {
            var cancelPromise = grantGateway.cancelOptions(grantId, cancellationDate);
            return cancelPromise;
        }

        me.cancelPerformanceOptions = function (grantId, cancellationDate) {
            var cancelPerformanceOptions = grantGateway.cancelPerformanceOptions(grantId, cancellationDate);
            return cancelPerformanceOptions;
        }

        me.cancelRestrictedAwards = function (grantId, sharesToCancel, cancellationDate) {
            var cancelRestrictedAwards = grantGateway.cancelRestrictedAwards(grantId, sharesToCancel, cancellationDate);
            return cancelRestrictedAwards;
        }

        me.cancelPerformanceAwards = function (grantId, sharesToCancel, cancellationDate) {
            var cancelPerformanceAwards = grantGateway.cancelPerformanceAwards(grantId, sharesToCancel, cancellationDate);
            return cancelPerformanceAwards;
        }

        me.modifyVestingSchedule = function (schedule) {
            var modifyPromise = grantGateway.modifyVestingSchedule(schedule);
            return modifyPromise;
        }

        me.createNewVestingSchedule = function (schedule) {
            var createNewSchedulePromise = grantGateway.createNewVestingSchedule(schedule);
            return createNewSchedulePromise;
        }

        me.deleteVestingSchedule = function (vestingScheduleid, vestingStart) {
            var deletePromise = grantGateway.deleteVestingSchedule(vestingScheduleid, vestingStart);
            return deletePromise;
        }

        // activate RS and Options
        me.activateAllRS = function () {
            var activatePromise = grantGateway.activateAllRS();
            return activatePromise;
        }

        me.activateAllOptions = function () {
            var activatePromise = grantGateway.activateAllOptions();
            return activatePromise;
        }

        me.activateRS = function (grantId) {
            var activatePromise = grantGateway.activateRS(grantId);
            return activatePromise;
        }

        me.activateOption = function (grantId) {
            var activatePromise = grantGateway.activateOption(grantId);
            return activatePromise;
        }

        // view/process event for RS
        me.getEventOptionsForRS = function () {
            var getPromise = grantGateway.getEventOptionsForRS();
            return getPromise;
        }

        me.getAwardsForRs = function (eventFilters) {
            var getPromise = grantGateway.getAwardsForRS(eventFilters);
            return getPromise;
        }

        me.processAwardsForRS = function (processInterimSelectedAward) {
            var savePromise = grantGateway.processAwardsForRS(processInterimSelectedAward);
            return savePromise;
        }

        //me.deleteEventsForRS = function (awardTypeCode, fromDate, toDate, grantPackageCodeId, dateType) {
        //    var deletePromise = grantGateway.deleteEventsForRS(awardTypeCode, fromDate, toDate, grantPackageCodeId, dateType);
        //    return deletePromise;
        //}

        // view/process event for performance
        me.getEventTypesForPerf = function () {
            var getPromise = grantGateway.getEventTypesForPerf();
            return getPromise;
        }

        me.getRecordsForPerfEvents = function (processPerfAwardFilters) {
            var getPromise = grantGateway.getRecordsForPerfEvents(processPerfAwardFilters);
            return getPromise;
        }

        me.processPerfEvents = function (processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor) {
            var getPromise = grantGateway.processPerfEvents(processPerformanceAward, performanceEventType, performanceAwardType, performanceFactor);
            return getPromise;
        }

        me.deleteTaxableEvents = function (taxableEventId) {
            var deletePromise = grantGateway.deleteTaxableEvents(taxableEventId);
            return deletePromise;
        }

        me.deleteExercise = function (exerciseId) {
            var deletePromise = grantGateway.deleteExercise(exerciseId);
            return deletePromise;
        };

        // update grant status 
        me.updateGrantActionStatusForRs = function (awardId, specialInstructionsCode, statusCode) {
            var putPromise = grantGateway.updateGrantActionStatusForRs(awardId, specialInstructionsCode, statusCode);
            return putPromise;
        }

        me.updateGrantActionStatusForOption = function (grantId, specialInstructionsCode, statusCode) {
            var putPromise = grantGateway.updateGrantActionStatusForOption(grantId, specialInstructionsCode, statusCode);
            return putPromise;
        }

        me.getGrantPackageResponseForOption = function (grantId) {
            var getPromise = grantGateway.getGrantPackageResponseForOption(grantId);
            return getPromise;
        }

        me.getGrantPackageResponseForRs = function (awardId) {
            var getPromise = grantGateway.getGrantPackageResponseForRs(awardId);
            return getPromise;
        }


        // delete grant function switcher
        me.deleteMethodCaller = function (grantee) {
            switch (grantee.awardType) {
                case 'ISO':
                case 'NQSO':
                case 'SSAR':
                case 'CSAR':
                    return me.deleteOption(grantee.id);
                case 'RSA':
                case 'RSP':
                case 'RSU':
                case 'CRSU':
                    return me.deleteRestrictedAward(grantee.id);
                case 'PSS':
                case 'PSSM':
                case 'PSSB':
                case 'PSU':
                case 'PSUM':
                case 'PSUB':
                case 'CPSU':
                case 'CPSUM':
                case 'CPSUB':
                    return me.deletePerformanceAward(grantee.id);
                case 'PNQ':
                    return me.deletePerformanceOption(grantee.id);
            }
            return null;
        };

        // update grant function switcher
        me.updateMethodCaller = function (grantId, grantObj) {
            switch (grantObj.awardType) {
                case 'ISO':
                    return me.updateISO(grantId, grantObj);
                case 'NQSO':
                    return me.updateNQSO(grantId, grantObj);
                case 'SSAR':
                    return me.updateSSAR(grantId, grantObj);
                case 'CSAR':
                    return me.updateCSAR(grantId, grantObj);
                case 'RSA':
                    return me.updateRSA(grantId, grantObj);
                case 'RSP':
                    return me.updateRSP(grantId, grantObj);
                case 'RSU':
                    return me.updateRSU(grantId, grantObj);
                case 'CRSU':
                    return me.updateCRSU(grantId, grantObj);
                case 'PSSM':
                    return me.updatePSSM(grantId, grantObj);
                case 'PSSB':
                    return me.updatePSSB(grantId, grantObj);
                case 'PSUM':
                    return me.updatePSUM(grantId, grantObj);
                case 'PSUB':
                    return me.updatePSUB(grantId, grantObj);
                case 'CPSUM':
                    return me.updateCPSUM(grantId, grantObj);
                case 'CPSUB':
                    return me.updateCPSUB(grantId, grantObj);
                case 'PNQ':
                    return me.updatePNQ(grantId, grantObj);
            }
            return null;
        };

        me.getGrantPriceForISO = function (models) {
            var postPromise = grantGateway.getGrantPriceForISO(models);
            return postPromise;
        };

        me.propToArray = function (objects) {
            return gatewaySvc.propToArray(objects);
        };

        me.isOptionGrant = function(grantType) {
            return ["ISO", "PNQ", "NQSO", "SSAR", "CSAR"].indexOf(grantType) > -1;
        }

        // deu vesting schedule
        me.getDEUVestingScheduleDetails = function(divEquivId) {
            var getPromise = grantGateway.getDEUVestingScheduleDetails(divEquivId);
            return getPromise;
        }

        me.getDEVestingSegments = function(divEquivId, asOfDate, deVestingSegments) {
            var getPromise = grantGateway.getDEVestingSegments(divEquivId, asOfDate, deVestingSegments);
            return getPromise;
        };

        //get deu cancellation details for cancellation screen
        me.getDeuCancellationDetails = function(awardId, asOfDate) {
            var getPromise = grantGateway.getDeuCancellationDetails(awardId, asOfDate);
            return getPromise;
        };

        me.updateDEVestingSegments = function (divEquivId, asOfDate, deVestingSegments) {
            var putPromise = grantGateway.updateDEVestingSegments(divEquivId, asOfDate, deVestingSegments);
            return putPromise;
        }


        me.getAvailableSharesToCancelForAwards = function (awardId, cancellationDate) {
            var promise = grantGateway.getAvailableSharesToCancelForAwards(awardId, cancellationDate);
            return promise;
        };


        me.cancelAward = function(awardId, cancellation) {
            var promise = grantGateway.cancelAward(awardId, cancellation);
            return promise;
        };


        me.cancelPerformanceAward = function(awardId, cancellation) {
            var promise = grantGateway.cancelPerformanceAward(awardId, cancellation);
            return promise;
        };


        me.cancelOption = function(grantId, cancellation) {
            var promise = grantGateway.cancelOption(grantId, cancellation);
            return promise;
        };


        me.cancelPerformanceOption = function(grantId, cancellation) {
            var promise = grantGateway.cancelPerformanceOption(grantId, cancellation);
            return promise;
        };


        // build data for the view grant package modal page.
        // It is to make the data independent in the modal so that any unsaved change in the grant detail will bind
        // to the fields in the modal.
        me.buildModelsForViewPackageModal = function () {
            var price = me.grant.marketPriceAtAward;

            return {

                displayName: me.grant.equityHolder.displayName,
                equityHolderCode: me.grant.equityHolder.equityHolderCode,
                awardNumber: me.grant.awardNumber,
                awardType: me.grant.awardType,
                grantDate: me.grant.grantDate,
                grantPrice: price || price === 0 ? price : me.grant.grantPrice,
                sharesGranted: me.grant.sharesGranted,
                grantActionSetup: me.grant.grantActionSetup,
                grantActionStatus: me.grant.grantActionStatus,
                grantActionStatusChangedBy: me.grant.grantActionStatusChangedBy,
                grantActionStatusChangedByName: me.grant.grantActionStatusChangedByName,
                grantActionStatusChangedByDate: me.grant.grantActionStatusChangedByDate,
                specialInstructions: me.grant.specialInstructions,
                shouldUpdatePackageData: false

            }

        }

        // returning a new isodd
        me.getEmptyISODD = function () {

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