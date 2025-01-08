(function() {
    angular.module("admin.esppOfferingPeriods").service("adminEsppOfferingPeriodsService", svcFn);

    svcFn.$inject = ["adminEsppOfferingPeriodsGateway", "$q", "$localStorage", "uiAlertsService"];

    function svcFn(adminEsppOfferingPeriodsGateway, $q, $localStorage, uiAlertsService) {
        var me = this;
        me.gateway = adminEsppOfferingPeriodsGateway;

        me.isLoading = false; // spinner 
        me.selectedOfferingPeriodId = 0;
        me.selectedPurchasePeriodId = 0;
        me.purchasePeriodBeginDateStr = null;
        me.purchasePeriodEndDateStr = null;
        me.purchasePeriodPurchaseDateStr = null;
        me.purchasePeriodNumber = null;
        me.selectedEnrollmentId = 0;
        me.offeringPeriod = {};
        me.options = {};
        me.esppSubsLookUp = {};
        me.purchasePeriod = {};
        me.options.closeDayCutOffTimes = generateCloseDayCutOffTimes();
        me.isInDetail = true;
        me.isCreatingNewOffering = false;
        me.preselectedEnrollees = { rows: [] };
        me.isLoadingGrid = { active: true };
        me.responseAsByteArray = true;        

        // validation variables
        me.validationContext = {};
        me.validationContext.profileForm = true;
        me.validationContext.electionSettingsForm = true;
        me.validationContext.persistTabErrors = false;
        me.validationContext.isValid = function() {
            return me.validationContext.profileForm && me.validationContext.electionSettingsForm;
        }
        me.validationContext.isElectionSettingsFormVisited = false;
        me.validationContext.isProfileFormVisited = false;
        me.previewPurchaseInterval = 0;
        me.previewPurchaseAPICompleted = false;

        me.getOfferingPeriodDetail = function(id) {
            return me.gateway.getOfferingPeriodDetail(id);
        }

        me.getEsppOfferingPeriods = function () {
            return me.gateway.getEsppOfferingPeriods();
        }

        me.createAnOfferingPeriod = function(model) {
            return me.gateway.createAnOfferingPeriod(model);
        }

        me.saveOfferingPeriod = function (offeringPeriodId, model) {
            return me.gateway.saveOfferingPeriod(offeringPeriodId, model);
        }

        me.deleteOfferingPeriod = function(offeringPeriodId) {
            return me.gateway.deleteOfferingPeriod(offeringPeriodId);
        }

        me.getEsppPlans = function() {
            return me.gateway.getEsppPlans();
        }

        me.getPreviousOfferingPeriods = function() {
            return me.gateway.getPreviousOfferingPeriods(me.selectedOfferingPeriodId);
        }

        me.generatePreviewResults = function (inFromOpId, inActivateOpId, inRollFwdType) {
            return me.gateway.generatePreviewActivationResults(inFromOpId, inActivateOpId, inRollFwdType, 1, 0);
        }

        me.generateActivationRefundResults = function (inFromOpId, inActivateOpId, inRollFwdType) {
            return me.gateway.generateActivationRefundResults(inFromOpId, inActivateOpId, inRollFwdType, 1, 0);
        }

        me.saveActivationResults = function (inFromOpId, inActivateOpId, inRollFwdType) {
            return me.gateway.saveActivationResults(inFromOpId, inActivateOpId, inRollFwdType, 1, 0);
        }

        me.deleteActivation = function () {
            return me.gateway.deleteActivation(me.selectedOfferingPeriodId);
        }

        me.setGrantDateMV = function () {
            return me.gateway.setGrantDateMV(me.selectedOfferingPeriodId);
        }

        me.updateResidualSettingToPlan = function () {
            return me.gateway.updateResidualSettingToPlan(me.selectedOfferingPeriodId);
        }

        me.getEnrollmentPeriods = function (id) {
            return me.gateway.getEnrollmentPeriods(id);
        }

        me.createEnrollmentPeriod = function(offeringPeriodId, model) {
            return me.gateway.createEnrollmentPeriod(offeringPeriodId, model);
        }

        me.updateEnrollmentPeriod = function (offeringPeriodId, enrollmentPeriodId, model) {
            return me.gateway.updateEnrollmentPeriod(offeringPeriodId, enrollmentPeriodId, model);
        }

        me.deleteEnrollmentPeriod = function (offeringPeriodId, enrollmentPeriodId) {
            return me.gateway.deleteEnrollmentPeriod(offeringPeriodId, enrollmentPeriodId);
        }

        me.getEligibilityList = function (offeringPeriodId, pageSize, pageNum, filters, sort) {
            return me.gateway.getEligibilityList(offeringPeriodId, pageSize, pageNum, filters, sort);
        }

        me.getEligiblity = function (eligibilityId) {
            return me.gateway.getEligiblity(eligibilityId);
        }
        me.getEligibilityOptions = function () {
            return me.gateway.getEligibilityOptions();
        }
        me.massageOptionsData = function (data) {
            Object.keys(data).forEach(function (typeOfOption) {
                var optionsArr = data[typeOfOption];
                var optionValues = [];
                optionsArr.forEach(function (option) {
                    var key = Object.keys(option)[0];
                    var value = option[key];
                    optionValues.push({
                        id: key,
                        value: value
                    });
                });
                data[typeOfOption] = optionValues;
            });
            return data;
        }
        me.createEligiblity = function (model) {
            return me.gateway.createEligiblity(model);
        }

        me.updateEligiblity = function (model, eligibilityId) {
            return me.gateway.updateEligiblity(model, eligibilityId);
        }

        me.deleteEligiblity = function(eligibilityId) {
            return me.gateway.deleteEligiblity(eligibilityId);
        }

        me.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantPromise = me.gateway.getParticipant(equityHolderId, asOfDate);
            return getParticipantPromise;
        }

        me.getEnrollments = function (offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId) {
            let enrollmentsPromise =  me.gateway.getEnrollments(offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId)
                .catch((error) => {
                    if (error.status === 401) {
                        me.isLoading = true;
                        window.location.href = '/em/Administration/EsppEnrollments/Index';
                    }
                });
            return enrollmentsPromise;                
        }
        me.getEnrollmentHistory = function (offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId) {
            return me.gateway.getEnrollmentHistory(offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId);
        }
        me.getEnrollmentslist = function (offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId) {
            return me.gateway.getEnrollmentslist(offeringPeriodId, pageSize, pageNum, filters, sort, enrollmentId);
        }
        me.createEnrollment = function (offeringPeriodId, model) {
            return me.gateway.createEnrollment(offeringPeriodId, model);
        }

        me.checkForOverlappingOPs = function (offeringPeriodId, enrollmentPeriodId,  equityholderId) {
            return me.gateway.checkForOverlappingOPs(offeringPeriodId, enrollmentPeriodId, equityholderId);
        }

        me.createMidCycleElection = function (offeringPeriodId, enrollmentId, model, type, isDateChanged) {
            return me.gateway.createMidCycleElection(offeringPeriodId, enrollmentId, model, type, isDateChanged);
        }

        me.getPurchasePeriods = function (offeringPeriodId) {
            return me.gateway.getPurchasePeriods(offeringPeriodId);
        }

        me.getPurchasePeriod = function(offeringPeriodId, purchasePeriodId) {
            return me.gateway.getPurchasePeriod(offeringPeriodId, purchasePeriodId);
        }

        me.savePurchasePeriod = function (offeringPeriodId, purchasePeriodId, model) {
            return me.gateway.savePurchasePeriod(offeringPeriodId, purchasePeriodId, model);
        }
        me.saveEnrollmentResidualHandling = function (offeringPeriodId, model) {
            return me.gateway.saveEnrollmentResidualHandling(offeringPeriodId, model);
        }
        me.deleteMidCycleElection = function (offeringPeriodId, enrollmentId, electionDate, electionType) {
            return me.gateway.deleteMidCycleElection(offeringPeriodId, enrollmentId, electionDate, electionType);
        }
        me.deleteEnrollment = function (offeringPeriodId, enrollmentId) { 
            return me.gateway.deleteEnrollment(offeringPeriodId, enrollmentId);
        }

        me.deleteEnrollments = function(enrollmentIds) {
            return me.gateway.deleteEnrollments(enrollmentIds);
        }

        me.getContributions = function (offeringPeriodId, purchasePeriodId, pageSize, pageNum, filters, sort) {
            return me.gateway.getContributions(offeringPeriodId, purchasePeriodId, pageSize, pageNum, filters, sort);
        }

        me.deleteContribution = function(offeringPeriodId, purchasePeriodId, contributionId) {
            return me.gateway.deleteContribution(offeringPeriodId, purchasePeriodId, contributionId);
        }

        me.deleteAllContributions = function (purchasePeriodId) {
            return me.gateway.deleteAllContributions(purchasePeriodId);
        }

        me.createOrUpdateContribution = function(offeringPeriodId, purchasePeriodId, model) {
            return me.gateway.createOrUpdateContribution(offeringPeriodId, purchasePeriodId, model);
        }

        me.getPurchases = function (offeringPeriodId, purchasePeriodId, includetemptable, pageSize, pageNum, filters, sort) {
            return me.gateway.getPurchases(offeringPeriodId, purchasePeriodId, includetemptable, pageSize, pageNum, filters, sort);
        }

        me.getSharesAvailable = function (offeringPeriodId, purchasePeriodId, esppPlanId, purchaseDate) {
            return me.gateway.getSharesAvailable(offeringPeriodId, purchasePeriodId, esppPlanId, purchaseDate);
        }

        me.residualsUsedInNextPurchase = function(purchasePeriodId){
            return me.gateway.residualsUsedInNextPurchase(purchasePeriodId);
        }

        me.getFiscalCalendarYear = function (offeringPeriodId, purchaseDate) {
            return me.gateway.getFiscalCalendarYear(offeringPeriodId, purchaseDate);
        }

        me.getEquityHolderForPurchases = function (purchasePeriodId) {
            return me.gateway.getEquityHolderForPurchases(purchasePeriodId);
        }

        me.createOrUpdatePurchases = function (planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial, eIds,settlementDate) {
            return me.gateway.createOrUpdatePurchases(planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial, eIds,settlementDate);
        }
        me.PreviewPurchases = function (planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial,settlementDate, availableForSaleDate, pageSize, pageNum) {
            return me.gateway.PreviewPurchases(planId, offeringPeriodId, purchasePeriodId, purchaseDate, purchasePrice, isTrial, settlementDate, availableForSaleDate, pageSize, pageNum);
        }

        me.deletePurchase = function (offeringPeriodId, purchasePeriodId, transactionId) {
            return me.gateway.deletePurchase(offeringPeriodId, purchasePeriodId, transactionId);
        }

        me.deletePurchaseTransactions = function (purchaseTransactionIds) {
            return me.gateway.deletePurchaseTransactions(purchaseTransactionIds);
        }

        me.deleteEntirePurchase = function ( purchasePeriodId) {
            return me.gateway.deleteEntirePurchase(purchasePeriodId);
        }
        me.getlookupListByCategoryId = function () {
            var promise = me.gateway.getlookupListByCategoryId(29);
            return promise;
        }

        me.getMarketPrice = function (asOfDate, esppPlanId, priceType) {
            var marketPricePromise = me.gateway.getMarketPrice(asOfDate, esppPlanId, priceType);
            return marketPricePromise;
        };

        me.getMarketPriceAsForNonESPP = function (asOfDate, stockOptionPlanId, grantType, priceType) {
            var marketPriceAsForNonESPPPromise = me.gateway.getMarketPriceAsForNonESPP(asOfDate, stockOptionPlanId, grantType, priceType);
            return marketPriceAsForNonESPPPromise;
        };

        me.getCanProceedWithPurchase = function (offeringPeriodId, purchasePeriodId) {
            return me.gateway.getCanProceedWithPurchase(offeringPeriodId, purchasePeriodId);
        }
        me.getCompensationCurrency = function (equityHolderId) {
            return me.gateway.getCompensationCurrency(equityHolderId);
        }
        me.initEsppOptions = function() {
            var dataPromises = {
                planOptions: me.getEsppPlans()
            };
            $q.all(dataPromises)
                .then(function (response) {
                    me.options.plans = response.planOptions.data;
                })
                .catch(function(response) {

                });
        }

        me.initPreviousOfferingPeriods = function() {
            var dataPromises = {
                previousOfferingPeriods: me.getPreviousOfferingPeriods()
            };

            $q.all(dataPromises)
                .then(function (response) {
                    me.options.previousOfferingPeriods = response.previousOfferingPeriods.data;
                })
                .catch(function (response) {

                });
        }
        
        me.initEsppSubscriptionLookUp = function () {
            var dataPromises = {
                esppSubscriptionLookup: me.getlookupListByCategoryId()
            };

            $q.all(dataPromises)
                .then(function (response) {                    
                    me.esppSubsLookUp = response.esppSubscriptionLookup.data.lookupValues;
                  })
                .catch(function(response) {

                });
                }

        me.getActiveEnrollmentPeriod = function (offeringPeriodId) {
            var activeEnrollmentPeriod = me.gateway.getActiveEnrollmentPeriod(offeringPeriodId);
            return activeEnrollmentPeriod;
        };

        me.getparticipantListOld = function (searchTerm) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getparticipantsPromiseOld(searchTerm);
            return participantListPromise;
        }

        me.getparticipantList = function (searchTerm,offeringPeriodId, enrollmentPeriodId) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getparticipantsPromise(searchTerm, offeringPeriodId, enrollmentPeriodId);
            return participantListPromise;
        }

        me.getEligibilityParticipantList = function (searchTerm, enrollmentPeriodId) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getEligibilityParticipantsPromise(searchTerm, enrollmentPeriodId);
            return participantListPromise;
        }

        me.getContributionParticipantList = function (searchTerm, offeringPeriodId, purchasePeriodId) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getContributionsParticipantsPromise(searchTerm, offeringPeriodId, purchasePeriodId);
            return participantListPromise;
        }

        me.getCurrencyExchangeRate = (fromCurrency: string, toCurrency: string, date: Date) => {
            let currencyExchangeRatePromise = me.gateway.getCurrencyExchangeRate(fromCurrency, toCurrency, date);
            return currencyExchangeRatePromise;
        }

        me.getEnrollmentCurrency = (offeringPeriodId: number, purchasePeriodId: number, equityHolderId: number) => {
            let enrollmentCurrencyPromise = me.gateway.getEnrollmentCurrency(offeringPeriodId, purchasePeriodId, equityHolderId);
            return enrollmentCurrencyPromise;
        }

        me.getIsMulticurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
        }

        me.initNewOfferingPeriod = function () {
            me.initEsppOptions();
            me.initEsppSubscriptionLookUp();
            me.offeringPeriod = initOfferingPeriodModel();
        }

        me.initOfferingPeriodDetail = function (offeringPeriodId) {

            me.initEsppOptions();
            me.initPreviousOfferingPeriods();
            me.isLoading = true;
            me.initEsppSubscriptionLookUp();
            // getting offering period detail
            var promises = {
                offeringPeriodDetail: me.getOfferingPeriodDetail(offeringPeriodId)
            };

            $q.all(promises)
                .then(function (results) {
                    var offeringPeriodDetail = results.offeringPeriodDetail.data;

                    var lookup = null;
                    if (offeringPeriodDetail.grantPackeCodeId > 0) {
                        var lookUps = me.esppSubsLookUp;
                        for (var i = 0; i < lookUps.length; i++) {
                            if (offeringPeriodDetail.grantPackeCodeId == lookUps[i].id) {
                                lookup = lookUps[i];
                                break;
                            }
                        }
                    }

                    if (lookup != null) {
                        me.offeringPeriod.grantPackeCodeId = lookup;
                    }

                    // twist data below
                    // section for Profile tab 
                    if (angular.isDefined(offeringPeriodDetail.beginDate)) {
                        offeringPeriodDetail.beginDateStr = offeringPeriodDetail.beginDate.toString();
                        offeringPeriodDetail.beginDate = new Date(offeringPeriodDetail.beginDate);
                    }

                    if (angular.isDefined(offeringPeriodDetail.endDate)) {
                        offeringPeriodDetail.endDateStr = offeringPeriodDetail.endDate.toString();
                        offeringPeriodDetail.endDate = new Date(offeringPeriodDetail.endDate);
                    }

                    if (offeringPeriodDetail.purchasesAndContributions.offeringShareLimit === 0) { offeringPeriodDetail.purchasesAndContributions.offeringShareLimit = null; }
                    if (offeringPeriodDetail.purchasesAndContributions.purchasesShareLimit === 0) { offeringPeriodDetail.purchasesAndContributions.purchasesShareLimit = null; }
                    if (offeringPeriodDetail.purchasesAndContributions.purchaseTotalCashLimit === 0) { offeringPeriodDetail.purchasesAndContributions.purchaseTotalCashLimit = null; }
                    if (offeringPeriodDetail.purchasesAndContributions.singleContributionLimit === 0) { offeringPeriodDetail.purchasesAndContributions.singleContributionLimit = null; }
                    if (offeringPeriodDetail.purchasesAndContributions.aggregateShareLimit === 0) { offeringPeriodDetail.purchasesAndContributions.aggregateShareLimit = null; }
                    if (offeringPeriodDetail.purchasesAndContributions.annualSharesLimit === 0) { offeringPeriodDetail.purchasesAndContributions.annualSharesLimit = null; }
                    if (offeringPeriodDetail.purchasesAndContributions.annualCashContributionLimit === 0) { offeringPeriodDetail.purchasesAndContributions.annualCashContributionLimit = null;}

                    // section for election settings
                    me.changesIncreased = angular.isDefined(offeringPeriodDetail.electionSettings.totalIncreasesAllowed) && offeringPeriodDetail.electionSettings.totalIncreasesAllowed >= 0 ? "Limit increases to" : "Unlimited increases";
                    me.changesDecreased = angular.isDefined(offeringPeriodDetail.electionSettings.totalDecreasesAllowed) && offeringPeriodDetail.electionSettings.totalDecreasedAllowed >= 0 ? "Limit decreases to" : "Unlimited decreases";

                    me.offeringPeriod = offeringPeriodDetail;
                    me.isLoading = false;
                    me.planSecurityCurrency = offeringPeriodDetail.planSecurityCurrency;

                }, function (err) {
                    uiAlertsService.clearAlerts();
                    var alert = { type: "danger", message: "" };
                    alert.message = err.data.exceptionMessage;
                    uiAlertsService.addNewAlert(alert);
                    me.isLoading = false;                  
                });

        }

        me.constructPurchasePeriods = function(periods) {
            var purchasePeriods = angular.copy(periods);
            purchasePeriods.forEach(function (purchasePeriod) {
                // construct a string like: 3 (11/1/2012 - 12/13/2014)
                purchasePeriod.periodRange = purchasePeriod.purchasePeriodNum +
                    " (" +
                    formatdatetime(purchasePeriod.beginDate) +
                    " - " +
                    formatdatetime(purchasePeriod.endDate) +
                    ") ";
            });
            return purchasePeriods;
        }
        function formatdatetime(value)
        {
            if (!value) { return ''; }
            var parts = value.split('/');
            var year = parts[2];
            var month = parts[0] - 1;
            var day = parts[1];
            var mydate = new Date(year, month, day);
            var dateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
            var formattedDate = moment(mydate).format(dateFormat);
            return formattedDate;
        }

        me.constructEnrollmentPeriods = function (periods, withoutTime) {
            var enrollmentPeriods = angular.copy(periods);
            enrollmentPeriods.forEach(function (enrollmentPeriod) {
                var dateTimeAry = enrollmentPeriod.endDate.split(" "); // date string could be "11/30/2015 23:30:00" or "11/30/2015", for example.
                var endTime = "";
                if (withoutTime) {
                    endTime = formatdatetime(dateTimeAry[0]) + ")";
                } else {
                    // take the date portion
                    endTime = formatdatetime(dateTimeAry[0]) + " ";
                    // construct time portion
                    endTime += angular.isDefined(dateTimeAry[1])
                        ? moment(dateTimeAry[1], "HH:mm").format("hh:mm A") + ")"
                        : "12: 00 AM)";
                }
                enrollmentPeriod.periodRange = enrollmentPeriod.enrollmentNumber + " (" + formatdatetime(enrollmentPeriod.beginDate) + " - " + endTime;
            });
            return enrollmentPeriods;
        }

        me.generatePurchasePeriodStatus = function(beginDate, endDate) {
            var today = new Date();
            var todayTime = today.getTime();
            if (angular.isDefined(beginDate) && angular.isDefined(endDate)) {
                var begin = new Date(beginDate);
                var end = new Date(endDate);
                if (todayTime < begin.getTime()) {
                    return "Pending";
                }else if (todayTime > end.getTime()) {
                    return "Ended";
                } else {
                    return "Active";
                }
            }
            return "";
        }

        function initOfferingPeriodModel() {
            var model = {
                id: 0,
                offeringPeriodNumber: null,
                status: "Active",
                activeEnrollmentPeriod: false,
                activePurchasePeriod: false,
                beginDate: null,
                endDate: null,
                enrolledCount: 0,
                esppPlainId: 0,
                purchasePeriodDuration: 0,
                useCertentForEligibility: false,
                isActivated: false,
                
                plan: {
                    id: 0,
                    planId: null,
                    discountRate: 0,
                    effectiveDate: null,
                    enrollmentsRollForward: false,                    
                    esppPurchasePriceBasis: "",
                    expirationDate: null,
                    offeringPeriodDurationMonths: 0,
                    offeringPeriodUnits:"M",
                    reserveShares: 0,
                    purchaseDurationMonths: 0,
                    offeringShareLimit: 0,
                    purchasesShareLimit: 0,
                    singleContributionLimit: 0,
                    totalCashContributionLimit: 0,
                    annualCashContributionLimit: 0,
                    annualSharesLimit: 0
                },
                electionSettings: {
                    allowPercentBasedContributions: true,
                    allowAmountBasedContributions: false
                },
                enrollmentPeriods: [],
                purchasesAndContributions: {
                   offeringShareLimit: null,
                   purchaseShareLimit: null,
                   purchaseTotalCashLimit: null,
                   singleCashContributionLimit: null,
                    aggregateShareLimit: null,
                    annualCashContributionLimit: null,
                    annualSharesLimit: null
                }
            }
            return model;
        }


        function generateCloseDayCutOffTimes() {
            var options = [];
            for (var i = 0; i < 12; i++) {
                options.push(("0" + i).slice(-2) + ":00a");
                options.push(("0" + i).slice(-2) + ":30a");
            }

            options.push("12:00p");
            options.push("12:30p");

            for (var j = 1; j < 12; j++) {
                options.push(("0" + j).slice(-2) + ":00p");
                options.push(("0" + j).slice(-2) + ":30p");
            }

            return options;
        }

        me.hasActiveLots = function (equityHolderId, sourceId) {
            var hasActiveLotsPromise = me.gateway.hasActiveLots(equityHolderId, sourceId);
            return hasActiveLotsPromise;
        };

        me.keepAlive=function() {         
            var promise = me.gateway.keepAlive();
            promise.then(function () {
                uiAlertsService.clearAlerts();                   

                if (me.previewPurchaseAPICompleted) {
                    clearInterval(me.previewPurchaseInterval);
                }
            });
            promise.catch(function () {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert('Timeout Session');
                if (me.previewPurchaseAPICompleted) {
                    clearInterval(me.previewPurchaseInterval);
                }
            });
          
        }       
    }
})();