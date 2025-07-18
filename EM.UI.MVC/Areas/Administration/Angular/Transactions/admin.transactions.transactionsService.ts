(function () {
    angular.module("admin.transactions").service("transactionSvc", serviceFn);

    serviceFn.$inject = ["$resource", "transactionsGatewaySvc", "gatewaySvc", "$state", "$q", "$localStorage"];

    function serviceFn($resource, transactionsGatewaySvc, gatewaySvc, $state, $q: ng.IQService, $localStorage: LocalStorageService) {

        var vm = this;
        vm.isInitialized = { initialized: false };
        vm.transaction = {};
        vm.isLoading = false;
        vm.validationContext = {};
        vm.transactionsGateway = transactionsGatewaySvc;
        vm.exercise = {};
        vm.exerciseId = 0;
        vm.transactionType = "";
        vm.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        vm.isDocumentManagementEnabled = $localStorage.userProfileLocal.accessibleMenus.indexOf('ADMINISTRATION.DOCUMENTMANAGEMENT') > -1;
        vm.enableRetirementEligibilityRule = $localStorage.userProfileLocal.enableRetirementEligibilityRule;
        vm.shareMin = Number.isInteger(vm.sharePrecision) ? Math.pow(10, vm.sharePrecision * -1) : 1;
        vm.formatShareNumber = function () {
            return 'formatNumberLocale:' + vm.sharePrecision;
        }
        vm.responseAsByteArray = true;
        vm.rsEvent = {};
        vm.rsEventId = 0;
        vm.isPerformancePiu = false;
        vm.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;

        // ng-options arrays for select elements
        vm.upResidualOptions = [{ "value": "", "text": "" }, { "value": "Pay Out", "text": "Round Up and Pay Out" }, { "value": "Place in Taxes", "text": "Round Up and Place in Taxes" }, { "value": "Ignore", "text": "Round Up and Ignore" }];
        vm.downResidualOptions = [{ "value": "", "text": "" }, { "value": "Ignore", "text": "Round Down and Ignore" }, { "value": "Collect", "text": "Round Down and Collect" }];

        vm.getparticipantList = function (searchTerm) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = vm.transactionsGateway.getparticipantsPromise(searchTerm);
            return participantListPromise;
        };

        vm.isComponentMasked = (componentName) => {
            return vm.maskingRestrictions.includes(componentName);
        };

        vm.useMulticurrencyLayout = (): boolean => {
            return ["ISO", "NQSO", "PNQ"].indexOf(vm.exercise.grant.awardType) >= 0
                && vm.grant.stockExchangeCurrency // security currency
                && vm.isMultiCurrencyEnabled;
        };

        vm.isMultiCurrencyEnabled = (): boolean => {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
        };

        vm.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantPromise = vm.transactionsGateway.getParticipant(equityHolderId, asOfDate);
            return getParticipantPromise;
        };

        vm.getSecurityOwners = function (pageNum, pageSize, asOfDate, filters, sort) {
            var promise = vm.transactionsGateway.getSecurityOwners(pageNum, pageSize, asOfDate, filters, sort);
            return promise;
        };

        vm.getExerciseableGrants = function (participantId) {
            var getExercisableGrants = vm.transactionsGateway.getExercisableGrantsPromise(participantId);
            return getExercisableGrants;
        };

        vm.getPaymentOptions = function (planId) {
            var getPaymentOptions = vm.transactionsGateway.getPaymentOptions(planId);
            return getPaymentOptions;
        };

        vm.getExercisesAndEvents = function (pageSize, pageNum, filters, sort) {
            var exercisesAndEventsPromise = vm.transactionsGateway.getExercisesAndEvents(pageSize, pageNum, filters, sort);
            return exercisesAndEventsPromise;
        };

        vm.getTransactionsList = function (pageSize, pageNum, filters, sort) {
            var transactionListPromise = vm.transactionsGateway.getTransactionsList(pageSize, pageNum, filters, sort);
            return transactionListPromise;
        };

        vm.getTransactionsDetail = function (transactionId) {
            var transactionDetailPromise = vm.transactionsGateway.getTransactionDetail(transactionId);
            return transactionDetailPromise;
        };

        vm.getTransferDetail = function (transactionId) {
            var transferDetailPromise = vm.transactionsGateway.getTransferDetail(transactionId)
                .catch((error) => {
                    if (error.status === 401) {
                        vm.isLoading = true;
                        if (hasNoId()) {
                            window.location.href = './Index';
                        } else {
                            window.location.href = '../Index';
                        }
                    }
                });
            return transferDetailPromise;
        };

        vm.getTransfersList = function (pageSize, pageNum, filters, sort) {
            var transfersListPromise = vm.transactionsGateway.getTransfersList(pageSize, pageNum, filters, sort);
            return transfersListPromise;
        }

        vm.deleteTransferGrant = function (transactionId) {
            const deletePromise = vm.transactionsGateway.deleteTransferGrant(transactionId);
            return deletePromise;
        };

        vm.updateExerciseStatus = function (status) {
            var updateExerciseStatus = vm.transactionsGateway.updateExerciseStatus(vm.exerciseId, status);
            return updateExerciseStatus;
        };

        vm.saveExercise = function (exercise) {
            var saveExercisePromise = vm.transactionsGateway.saveExercise(exercise);
            return saveExercisePromise;
        };

        vm.updateExercise = function () {
            var updatePromise = vm.transactionsGateway.updateExercise(vm.exercise.transaction.id, vm.exercise.transaction);
            return updatePromise;
        };

        vm.recalculateAndSavePromise = function (exerciseId, exercise) {
            var recalculatePromise = vm.transactionsGateway.recalculateAndSavePromise(exerciseId, exercise);
            return recalculatePromise;
        };

        vm.deleteExercise = function (exerciseId) {
            var deleteExercisePromise = vm.transactionsGateway.deleteExercise(exerciseId);
            return deleteExercisePromise;
        };

        vm.getEquityholderDetails = function (equityholderId) {
            var equityholderPromise = vm.transactionsGateway.getEquityholderDetails(equityholderId);
            return equityholderPromise;
        };

        vm.getGrantDetails = function (grantId) {
            var grantPromise = vm.transactionsGateway.getGrantDetails(grantId);
            return grantPromise;
        };

        vm.getBrokerDetails = function (brokerId) {
            var brokerPromise = vm.transactionsGateway.getBrokerDetails(brokerId);
            return brokerPromise;
        };

        vm.getBrokerSettingDetails = function (brokerId) {
            var brokerPromise = vm.transactionsGateway.getBrokerSettingDetails(brokerId);
            return brokerPromise;
        };

        vm.createTaxItemPromise = function (exerciseId, taxItem) {
            var createTaxItemPromise = vm.transactionsGateway.createTaxItemPromise(exerciseId, taxItem);
            return createTaxItemPromise;
        };

        vm.relaodTaxItemsPromise = function (exerciseId) {
            var taxItemsPromise = vm.transactionsGateway.relaodTaxItemsPromise(exerciseId);
            return taxItemsPromise;
        };

        vm.deleteTaxItemPromise = function (exerciseId, taxItemSeqNo) {
            var deleteTaxItemPromise = vm.transactionsGateway.deleteTaxItemPromise(exerciseId, taxItemSeqNo);
            return deleteTaxItemPromise;
        };

        vm.getSecurityTransactionsList = function (pageSize, pageNum, filters, sort) {
            var securityTransactionListPromise = vm.transactionsGateway.getSecurityTransactionsList(pageSize, pageNum, filters, sort);
            return securityTransactionListPromise;
        };

        vm.getsecurityTransactionDetails = function (transactionId) {
            var detailsPromise = vm.transactionsGateway.getsecurityTransactionDetails(transactionId);
            return detailsPromise;
        };

        vm.createSecurityTransaction = function (transaction) {
            var createPromise = vm.transactionsGateway.createSecurityTransaction(transaction);
            return createPromise;
        };

        vm.saveSecurityTransaction = function (transaction, transactionId) {
            var savePromise = vm.transactionsGateway.saveSecurityTransaction(transaction, transactionId);
            return savePromise;
        };

        vm.deleteSecurityTransaction = function (transactionIds) {
            var deletePromise = vm.transactionsGateway.deleteSecurityTransaction(transactionIds);
            return deletePromise;
        };

        vm.uncancelSecurityTransaction = function (transactionIds) {
            var uncancelPromise = vm.transactionsGateway.uncancelSecurityTransaction(transactionIds);
            return uncancelPromise;
        };

        vm.cancelSecurityTransaction = function (transactionIds, cancellationDate) {
            var cancelPromise = vm.transactionsGateway.cancelSecurityTransaction(transactionIds, cancellationDate);
            return cancelPromise;
        };

        vm.repurchaseShares = function (transactionId, repurchaseDetails) {
            var repurchasePromise = vm.transactionsGateway.repurchaseShares(transactionId, repurchaseDetails);
            return repurchasePromise;
        };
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

        vm.transferShares = function (transactionId, transferDetails) {
            var transferPromise = vm.transactionsGateway.transferShares(transactionId, transferDetails);
            return transferPromise;
        };

        vm.getFilteredSecurityTransaction = function (pageSize, filters) {
            var filteredTransactionsPromise = vm.transactionsGateway.getFilteredSecurityTransaction(pageSize, filters);
            return filteredTransactionsPromise;
        };

        vm.getSecurities = function () {
            var securitiesPromise = vm.transactionsGateway.getSecurities();
            return securitiesPromise;
        };

        vm.getWarrants = function () {
            var promise = vm.transactionsGateway.getWarrants();
            return promise;
        };

        vm.getWarrant = function (id) {
            var promise = vm.transactionsGateway.getWarrant(id);
            return promise;
        };

        vm.deleteWarrant = function (id) {
            var promise = vm.transactionsGateway.deleteWarrant(id);
            return promise;
        };

        vm.createWarrant = function (warrant) {
            var promise = vm.transactionsGateway.createWarrant(warrant);
            return promise;
        };

        vm.saveWarrant = function (warrant, id) {
            var promise = vm.transactionsGateway.saveWarrant(warrant, id);
            return promise;
        };

        vm.exerciseWarrant = function (warrant, id) {
            var promise = vm.transactionsGateway.exerciseWarrant(warrant, id);
            return promise;
        };

        vm.getMarketPrice = function (asOfDate, stockOptionPlanId, grantType, priceType) {
            var marketPricePromise = vm.transactionsGateway.getMarketPrice(asOfDate, stockOptionPlanId, grantType, priceType);
            return marketPricePromise;
        };

        vm.getTaxItemOptions = function () {
            var taxItemsPromise = vm.transactionsGateway.getTaxItems();
            return taxItemsPromise;
        };

        vm.getExercisableShares = function (awardId, asOfDate) {
            var promise = vm.transactionsGateway.getExercisableShares(awardId, asOfDate);
            return promise;
        };

        vm.initializeExercise = function () {
            vm.isInitialized.initialized = false;
            var exerciseDetailPromise = vm.getTransactionsDetail(vm.exerciseId);
            exerciseDetailPromise.then(function (result) {
                vm.exercise.transaction = result.data;

                vm.exercise.transaction.lockField = false;
                vm.exercise.transaction.lockSalePrice = true;
                vm.exercise.transaction.lockTaxItems = false;


                switch (vm.exercise.transaction.exerciseStatus) {
                    case "Elected":
                        vm.exercise.transaction.lockField = true;
                        vm.exercise.transaction.lockSalePrice = false;
                        vm.exercise.transaction.lockTaxItems = false;
                        break;
                    case "Cancelled":
                    case "Final":
                    case "Settled":
                        vm.exercise.transaction.lockField = true;
                        vm.exercise.transaction.lockSalePrice = true;
                        vm.exercise.transaction.lockTaxItems = true;
                        break;
                    case "Pending":
                        if (vm.exercise.transaction.exerciseDate === '9/9/9999' || vm.exercise.transaction.exerciseDate === '09/09/9999') {
                            vm.exercise.transaction.lockField = true;
                            vm.exercise.transaction.lockSalePrice = true;
                            vm.exercise.transaction.lockTaxItems = true;
                        } else {
                            vm.exercise.transaction.lockField = true;
                            vm.exercise.transaction.lockSalePrice = true;
                            vm.exercise.transaction.lockTaxItems = false;
                        }
                        break;
                    case "Transacted":
                    case "Modeled":
                    default:
                        vm.exercise.transaction.lockField = false;
                        vm.exercise.transaction.lockSalePrice = false;
                        vm.exercise.transaction.lockTaxItems = false;
                        break;
                }



                vm.exercise.transaction.grantPaymentMethod = vm.exercise.transaction.paymentMethod;

                vm.exercise.transaction.lockSwapField = false;
                //PaymentMethod == AwardPaymentMethod.StockSwap || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.StockSwap
                if (vm.exercise.transaction.grantPaymentMethod === 'Stock Swap' ||
                    vm.exercise.transaction.grantPaymentMethod !== 'Stock Swap' &&
                    vm.exercise.transaction.grantPaymentMethod !== 'Withhold to Cover' &&
                    vm.exercise.transaction.taxPayment === 'Stock Swap') {
                    vm.exercise.transaction.lockSwapField = vm.exercise.transaction.lockField;
                } else {
                    vm.exercise.transaction.lockSwapField = true;
                }

                vm.exercise.transaction.lockWhtcField = false;
                //PaymentMethod == AwardPaymentMethod.StockSwap || PaymentMethod != AwardPaymentMethod.WithholdToCover && PaymentMethod != AwardPaymentMethod.StockSwap && TaxPayment == TaxPaymentMethod.StockSwap
                if (vm.exercise.transaction.grantPaymentMethod === 'Withhold to Cover' ||
                    vm.exercise.transaction.grantPaymentMethod !== 'Withhold to Cover' &&
                    vm.exercise.transaction.grantPaymentMethod !== 'Stock Swap' &&
                    vm.exercise.transaction.taxPayment === 'Withhold to Cover') {
                    vm.exercise.transaction.lockWhtcField = vm.exercise.transaction.lockField;
                } else {
                    vm.exercise.transaction.lockWhtcField = true;
                }

                vm.exercise.transaction.totalDueCompany = vm.exercise.transaction.transactionCost = vm.exercise.transaction.netParticipant = null;
                vm.exercise.transaction.transactionCost = vm.exercise.transaction.totalExerciseCost + vm.exercise.transaction.feesAndCommissions;

                for (let ta of vm.exercise.transaction.transactionAttributes) {
                    if (ta.dataTypeId == 1 && ta.value) { //Date
                        ta.value = new Date(ta.value);
                    }
                }

                var promises = [];
                var equityholderPromise = vm.getEquityholderDetails(result.data.equityHolderId);
                var grantDetailsPromise = vm.getGrantDetails(result.data.awardId);
                promises.push(equityholderPromise, grantDetailsPromise);
                var brokerDetailsPromise;
                var brokerSettingsPromise;
                var taxItemsPromise = vm.getTaxItemOptions();
                promises.push(taxItemsPromise);
                if (result.data.order && result.data.order.brokerId) {
                    brokerSettingsPromise = vm.getBrokerSettingDetails(result.data.order.brokerId);
                    brokerDetailsPromise = vm.getBrokerDetails(result.data.order.brokerId);
                    promises.push(brokerDetailsPromise);
                    promises.push(brokerSettingsPromise);
                }


                $q.all(promises).then(function (results) {
                    //vm.isInitialized.initialized = true;
                    vm.exercise.equityholder = results[0];
                    vm.exercise.grant = results[1];
                    vm.taxItemsOptionList = results[2].data;

                    vm.exercise.transaction.lockSarField = false;
                    if (['CSAR', 'SSAR'].indexOf(vm.exercise.grant.awardType) >= 0) {
                        vm.exercise.transaction.lockSarField = vm.exercise.transaction.lockField;
                    } else {
                        vm.exercise.transaction.lockSarField = true;
                    }

                    if (results.length > 3) {
                        vm.exercise.grant.broker = results[3];
                        vm.exercise.grant.brokerSettings = results[4];
                    } else {
                        vm.exercise.grant.broker = {};
                        vm.exercise.grant.brokerSettings = {};
                    }
                    vm.setupDates();
                    vm.calculateFeeAndCommissionTotal();

                    // Calculating the total with precision
                    vm.getOptionsEventTaxItemCostWithPrecision(vm.exercise.transaction.taxItems, vm.taxItemsOptionList);

                }).finally(function () {
                    vm.isInitialized.initialized = true;
                });
            })
                .catch((error) => {
                    if (error.status == "401") { vm.exit(); }
                });
        };

        vm.setupDates = function () {
            if (vm.exercise.equityholder.equityHolderCompanyInfo.status === "Terminated" &&
                vm.exercise.equityholder.equityHolderCompanyInfo.statusAsOf) {
                vm.exercise.equityholder.equityHolderCompanyInfo
                    .statusAsOf = new Date(vm.exercise.equityholder.equityHolderCompanyInfo.statusAsOf);
            } else {
                vm.exercise.equityholder.equityHolderCompanyInfo
                    .statusAsOf = null;
            }
            vm.exercise.transaction.originalExerciseDate = vm.exercise.transaction.exerciseDate;
            vm.exercise.grant.grantDate = new Date(vm.exercise.grant.grantDate);
            vm.exercise.transaction.dateTraded = new Date(vm.exercise.transaction.dateTraded);
            vm.exercise.transaction.exerciseDate = new Date(vm.exercise.transaction.exerciseDate);
            vm.exercise.transaction.approvalDate = new Date(vm.exercise.transaction.approvalDate);
            vm.exercise.transaction.electedDate = new Date(vm.exercise.transaction.electedDate);

            if (vm.exercise.transaction.settlementDate) {
                vm.exercise.transaction.settlementDate = new Date(vm.exercise.transaction.settlementDate);
            }
            if (vm.exercise.transaction.electionDate83b) {
                vm.exercise.transaction.electionDate83b = new Date(vm.exercise.transaction.electionDate83b);
            }
            if (vm.exercise.transaction.taxPaymentDate) {
                vm.exercise.transaction.taxPaymentDate = new Date(vm.exercise.transaction.taxPaymentDate);
            }
        };

        function setupDataEvent() {
            if (vm.rsEvent.equityHolder.equityHolderCompanyInfo.status === "Terminated" &&
                vm.rsEvent.equityHolder.equityHolderCompanyInfo.statusAsOf) {
                vm.rsEvent.equityHolder.equityHolderCompanyInfo
                    .statusAsOf = new Date(vm.rsEvent.equityHolder.equityHolderCompanyInfo.statusAsOf);
            } else {
                vm.rsEvent.equityHolder.equityHolderCompanyInfo.statusAsOf = null;
            }
            vm.rsEvent.restrictedAward.grantDate = new Date(vm.rsEvent.restrictedAward.grantDate);

            vm.rsEvent.eventDate = new Date(vm.rsEvent.eventDate);
            vm.rsEvent.processedEventDate = new Date(vm.rsEvent.processedEventDate);
            vm.rsEvent.restrictedAward.systemEntryDate = new Date(vm.rsEvent.restrictedAward.systemEntryDate);
            vm.rsEvent.scheduledDate = new Date(vm.rsEvent.scheduledDate);

            for (var i = 0, j = vm.rsEvent.restrictedAward.awardProcessingDefaults.length; i < j; i++) {
                var awardProcessingDefault = vm.rsEvent.restrictedAward.awardProcessingDefaults[i];
                if (awardProcessingDefault.taxEvent === vm.rsEvent.transactionType) {
                    if (!(vm.rsEvent.taxPaymentMethod) || vm.rsEvent.taxPaymentMethod === "") {
                        vm.rsEvent.taxPaymentMethod = awardProcessingDefault.taxPaymentMethod;
                    }
                    if (!(vm.rsEvent.shareElectionMethod) || vm.rsEvent.shareElectionMethod === "") {
                        vm.rsEvent.shareElectionMethod = awardProcessingDefault.shareElection;
                    }
                    break;
                }
            }
        };

        vm.calculateFeeAndCommissionTotal = function () {
            vm.exercise.transaction.totalCommisionsAndFees =
                vm.exercise.transaction.commissionAmount +
                vm.exercise.transaction.shippingHandlingFees +
                vm.exercise.transaction.secFee +
                vm.exercise.transaction.brokerFees +
                vm.exercise.transaction.brokerTransactionFees +
                vm.exercise.transaction.otherBrokerExpenses;
        };

        vm.getGrant = function (grantId) {
            var getPromise = transactionsGatewaySvc.getGrant(grantId);
            return getPromise;

        };

        vm.getPerformanceGrant = function (grantId) {
            var getPromise = transactionsGatewaySvc.getPerformanceGrant(grantId);
            return getPromise;
        };

        vm.getPerformanceAward = function (grantId) {
            var getPromise = transactionsGatewaySvc.getPerformanceAward(grantId);
            return getPromise;
        };

        // RS event list and detail
        vm.getRSAward = function (grantId) {
            var getPromise = transactionsGatewaySvc.getRSAward(grantId);
            return getPromise;
        };

        vm.getRestrictedAwardEvents = function (pageSize, page, filters, sort) {
            var getPromise = transactionsGatewaySvc.getRestrictedAwardEvents(pageSize, page, filters, sort);
            return getPromise;
        };

        vm.getRestrictedAwardEvent = function (id) {
            var getPromise = transactionsGatewaySvc.getRestrictedAwardEvent(id);
            return getPromise;
        };

        vm.addTaxItemToRSEvent = function (id, newTaxDto) {
            var createPromise = transactionsGatewaySvc.addTaxItemToRSEvent(id, newTaxDto);
            return createPromise;
        };

        vm.reloadTaxesForRSEvent = function (id) {
            var getPromise = transactionsGatewaySvc.reloadTaxesForRSEvent(id);
            return getPromise;
        };

        vm.deleteTaxesForRSEvent = function (id, seqno) {
            var deletePromise = transactionsGatewaySvc.deleteTaxesForRSEvent(id, seqno);
            return deletePromise;
        };

        vm.updateRestrictedAwardEvent = function () {
            var updatePromise = transactionsGatewaySvc.updateRestrictedAwardEvent(vm.rsEvent.id, vm.rsEvent);
            return updatePromise;
        };

        vm.getPerfAward = function (grantId) {
            var getPromise = transactionsGatewaySvc.getPerfAward(grantId);
            return getPromise;
        };

        function round(number, places) {
            var pow = Math.pow(10, places);
            return (Math.round(number * pow) / pow).toFixed(places);
        };

        vm.getOptionsEventTaxItemCostWithPrecision = function (eventTaxItems, taxItemsOptionList) {
            let highestPrecision = 0;
            vm.exercise.transaction.totalTaxCost = 0;
            vm.exercise.transaction.totalTaxesPaid = 0;
            eventTaxItems.forEach(function (taxItem) {
                // get taxItemOptions for the taxItem, so we can extract the precision
                var eventTaxItemOptions = _.chain(taxItemsOptionList)
                    .find({ name: taxItem.taxItemName })
                    .value();
                var eventTaxItemOptionsPrecision = eventTaxItemOptions ? eventTaxItemOptions.precision : 2;
                taxItem.cost = round(taxItem.cost, eventTaxItemOptionsPrecision);
                vm.exercise.transaction.totalTaxCost += + taxItem.cost;

                taxItem.taxItemPaidAmount = round(taxItem.taxItemPaidAmount, eventTaxItemOptionsPrecision);
                vm.exercise.transaction.totalTaxesPaid += + taxItem.taxItemPaidAmount;

                // get highest precision of all tax items and set final total cost to highest precision
                highestPrecision = Math.max(eventTaxItemOptionsPrecision, highestPrecision);
            });
            vm.exercise.transaction.totalTaxCost = round(vm.exercise.transaction.totalTaxCost, highestPrecision);
            vm.exercise.transaction.totalTaxesPaid = round(vm.exercise.transaction.totalTaxesPaid, highestPrecision);
        }

        vm.getTaxItemCostWithPrecision = function (rsEventTaxItems, taxItemsOptionList) {
            var highestPrecision = 0;
            rsEventTaxItems.forEach(function (taxItem) {
 
                // get taxItemOptions for the taxItem, so we can extract the precision
                var rsEventTaxItemOptions = _.chain(taxItemsOptionList)
                    .where({ name: taxItem.taxItemName })
                    .first()
                    .value();
                var rsEventTaxItemOptionsPrecision = rsEventTaxItemOptions ? rsEventTaxItemOptions.precision : 2;
                taxItem.cost = round(taxItem.cost, rsEventTaxItemOptionsPrecision);
                taxItem.taxItemPaidAmount = round(taxItem.taxItemPaidAmount, rsEventTaxItemOptionsPrecision);
                taxItem.taxItemResidualAmount = round(taxItem.taxItemResidualAmount, rsEventTaxItemOptionsPrecision);

                vm.rsEvent.totalTaxesDue += + taxItem.cost;
                vm.rsEvent.totalTaxesPaid += + taxItem.taxItemPaidAmount;
                vm.rsEvent.totalTaxesResidual += + taxItem.taxItemResidualAmount;

               // alert(vm.rsEvent.totalTaxesDue);
                // get highest precision of all tax items and set final total cost to highest precision
                if (rsEventTaxItemOptionsPrecision > highestPrecision) {
                    highestPrecision = rsEventTaxItemOptionsPrecision;
                }

            });
            vm.rsEvent.totalTaxesDue = round(vm.rsEvent.totalTaxesDue, highestPrecision);
            vm.rsEvent.totalTaxesPaid = round(vm.rsEvent.totalTaxesPaid, highestPrecision);
            vm.rsEvent.totalTaxesResidual = round(vm.rsEvent.totalTaxesResidual, highestPrecision);
        };

        this.getPiuRepurchaseEvent = id => {
            const getPromise = transactionsGatewaySvc.getPiuRepurchaseEvent(id);
            return getPromise;
        }

        this.initializePiuRepurchaseEvent = () => {
            this.isInitialized.initialized = false;
            const piuRepurchasePromise = this.getPiuRepurchaseEvent(vm.rsEventId);
            piuRepurchasePromise.then(result => {
                this.piuRepurchaseEvent = result;
                this.piuRepurchaseEvent.repurchaseDate = new Date(this.piuRepurchaseEvent.repurchaseDate);
                this.piuRepurchaseEvent.processedEventDate = new Date(this.piuRepurchaseEvent.processedEventDate);
                this.piuRepurchaseEvent.scheduledDate = new Date(this.piuRepurchaseEvent.scheduledDate);


                const grantDetailsPromise = this.isPerformancePiu
                    ? this.getRSAward(result.awardId)
                    : this.getPerfAward(result.awardId);

                const eqHolderPromise = this.getEquityholderDetails(result.equityholderId);

                const promises = [grantDetailsPromise, eqHolderPromise];

                $q.all(promises).then(results => {
                    this.piuRepurchaseEvent.restrictedAward = results[0];
                    this.piuRepurchaseEvent.equityHolder = results[1];

                    this.piuRepurchaseEvent.restrictedAward.grantDate = new Date(this.piuRepurchaseEvent.restrictedAward.grantDate);

                    if (this.piuRepurchaseEvent.equityHolder.equityHolderCompanyInfo.status === "Terminated" &&
                        this.piuRepurchaseEvent.equityHolder.equityHolderCompanyInfo.statusAsOf) {
                        this.piuRepurchaseEvent.equityHolder.equityHolderCompanyInfo.statusAsOf =
                            new Date(this.piuRepurchaseEvent.equityHolder.equityHolderCompanyInfo.statusAsOf);
                    } else {
                        this.piuRepurchaseEvent.equityHolder.equityHolderCompanyInfo.statusAsOf = null;
                    }
                }).finally(() => this.isInitialized.initialized = true);

            });
        };

        vm.exit = function () {
            window.location.href = '/em/Administration/Transactions/Index#/Transactions';
        }

        vm.initializeRSEventDetail = function () {
            vm.isInitialized.initialized = false;
            var rsEventPromise = vm.getRestrictedAwardEvent(vm.rsEventId);
            rsEventPromise.then(function (result) {

                vm.rsEvent = result;
                vm.rsEvent.totalTaxesDue = 0;
                vm.rsEvent.totalTaxesPaid = 0;
                vm.rsEvent.totalTaxesResidual = 0;
                vm.grantHasTerminationWithProration = result.restrictedAward.grantHasTerminationWithProration;
                var grantDetailsPromise = "";
                if (vm.transactionType === 'RS Event') {
                    grantDetailsPromise = vm.getRSAward(result.awardId);
                }
                else if (vm.transactionType === 'Performance Event') {
                    grantDetailsPromise = vm.getPerfAward(result.awardId);
                }
                else if (vm.transactionType === 'PIU Event' && !vm.isPerformancePiu) {
                    grantDetailsPromise = vm.getRSAward(result.awardId);
                }
                else if (vm.transactionType === 'PIU Event' && vm.isPerformancePiu) {
                    grantDetailsPromise = vm.getPerfAward(result.awardId);
                }

                for (let ta of vm.rsEvent.transactionAttributes) {
                    if (ta.dataTypeId == 1 && ta.value) { //Date
                        ta.value = new Date(ta.value);
                    }
                }

                var promises = [];
                var equityholderPromise = vm.getEquityholderDetails(result.equityholderId);
                promises.push(grantDetailsPromise);
                var taxItemsPromise = vm.getTaxItemOptions();
                promises.push(taxItemsPromise, equityholderPromise);
                $q.all(promises)
                    .then(function (results) {
                        vm.rsEvent.grossShares = vm.rsEvent.dividendEquivalentShares + vm.rsEvent.eventShares;
                        vm.rsEvent.restrictedAward = results[0];
                        vm.rsEvent.equityHolder = results[2];

                        vm.rsEvent.netSharesIssued = vm.rsEvent.grossShares -
                            (!vm.rsEvent.sharesWithheldForTaxes ? 0 : vm.rsEvent.sharesWithheldForTaxes);

                        if (vm.transactionType === 'Performance Event' || (vm.transactionType === 'PIU Event' && vm.isPerformancePiu)) {
                            if (results[0].performanceAwardType === 'Banking') {
                                var cycleIncremental = 0;
                                var cycleCancelled = 0;
                                var totalEvent = 0;
                                if (!angular.isUndefined(results[0].performanceCycleSegments)) {
                                    results[0].performanceCycleSegments.forEach(function (item) {
                                        cycleIncremental += item.cycleIncrementalShares;
                                        cycleCancelled += item.cycleSharesCancelled;
                                    });
                                }
                                if (!angular.isUndefined(results[0].sharesGranted)) {
                                    totalEvent = results[0].sharesGranted + (cycleIncremental - cycleCancelled);
                                }
                                if (results[0].sharesGranted !== 0) {
                                    vm.rsEvent.actualPerformanceFactor = Math.round(totalEvent / results[0].sharesGranted * 100);
                                }
                                vm.rsEvent.restrictedAward.eventIncrementalShares = cycleIncremental;
                                vm.rsEvent.restrictedAward.eventSharesCancelledDueToPerformance = cycleCancelled;
                            } else if (vm.rsEvent.taxEventType === 'DEU Vested Not Released') {
                                vm.rsEvent.actualPerformanceFactor = 100;
                                vm.rsEvent.restrictedAward.eventIncrementalShares = 0;
                                vm.rsEvent.restrictedAward.eventSharesCancelledDueToPerformance = 0;
                            } else {
                                const findPerfCycleSegment = _.find(results[0].performanceCycleSegments,
                                    (segment: any) => {
                                        const beginDate = new Date(segment.cycleBeginDate);
                                        const endDate = new Date(segment.cycleEndDate);
                                        const eventDate = new Date(vm.rsEvent.scheduledDate);
                                        return beginDate <= eventDate && eventDate <= endDate;
                                    });
                                if (findPerfCycleSegment) {
                                    vm.rsEvent.actualPerformanceFactor =
                                        findPerfCycleSegment.performanceMetricSegments[0].actualPerformanceFactor;
                                    vm.rsEvent.restrictedAward.eventIncrementalShares =
                                        findPerfCycleSegment.cycleIncrementalShares;
                                    vm.rsEvent.restrictedAward.eventSharesCancelledDueToPerformance =
                                        findPerfCycleSegment.cycleSharesCancelled;
                                } else if (results[0].performanceCycleSegments &&
                                    results[0].performanceCycleSegments.length > 0 &&
                                    results[0].performanceCycleSegments[0].performanceMetricSegments &&
                                    results[0].performanceCycleSegments[0].performanceMetricSegments.length > 0 &&
                                    vm.rsEvent.eventShares && vm.rsEvent.eventShares > 0) {
                                    // If just single event then grab first one
                                    vm.rsEvent.actualPerformanceFactor =
                                        results[0].performanceCycleSegments[0].performanceMetricSegments[0]
                                            .actualPerformanceFactor;
                                    vm.rsEvent.restrictedAward.eventIncrementalShares =
                                        results[0].performanceCycleSegments[0].cycleIncrementalShares;
                                    vm.rsEvent.restrictedAward.eventSharesCancelledDueToPerformance =
                                        results[0].performanceCycleSegments[0].cycleSharesCancelled;
                                }
                                if (angular.isUndefined(vm.rsEvent.restrictedAward.eventSharesCancelledDueToPerformance)
                                ) {
                                    vm.rsEvent.restrictedAward.eventSharesCancelledDueToPerformance = 0;
                                }
                                if (angular.isUndefined(vm.rsEvent.restrictedAward.eventIncrementalShares)) {
                                    vm.rsEvent.restrictedAward.eventIncrementalShares = 0;
                                }

                            }
                        }
                        vm.taxItemsOptionList = results[1].data;
                        vm.getTaxItemCostWithPrecision(vm.rsEvent.taxItems, vm.taxItemsOptionList);
                    })
                    .finally(() => {
                        vm.isInitialized.initialized = true;
                        setupDataEvent();
                    });
            })
                .catch((error) => {
                    if (error.status == "401") { vm.exit(); }
                });;
        };

        vm.deleteTaxableEvents = function (eventId) {
            var deletePromise = transactionsGatewaySvc.deleteTaxableEvents(eventId);
            return deletePromise;
        };

        vm.deletePiuRepurchase = function (eventId) {
            var deletePromise = transactionsGatewaySvc.deletePiuRepurchase(eventId);
            return deletePromise;
        };

        vm.getSecurityList = function () {
            var securityListPromise = vm.transactionsGateway.getSecurityListPromise();
            return securityListPromise;
        };

        vm.getSeedCapOptions = function () {
            var seedCapOptionsPromise = vm.transactionsGateway.getSeedCapOptions();
            return seedCapOptionsPromise;
        };

        vm.getLongSharesList = function () {
            var longSharesListPromise = vm.transactionsGateway.getLongSharesListPromise();
            return longSharesListPromise;
        };

        vm.getLongSharesLotDetails = function (id) {
            var longsharesResource = vm.transactionsGateway.getLongSharesLotDetails(id);
            return longsharesResource;
        };

        vm.getLongSharesTransactions = function (id) {
            var longsharesResource = vm.transactionsGateway.getLongSharesTransactions(id);
            return longsharesResource;
        };

        vm.getMaretCloseWithOffset = () => {
            const promise = vm.transactionsGateway.getMaretCloseWithOffset();
            return promise;
        }


        vm.deleteLots = function (lotId) {
            var deletePromise = transactionsGatewaySvc.deleteLots(lotId);
            return deletePromise;
        };

        vm.createSharesDepositRequest = function (lotIds) {
            var sharesDepositPromise = transactionsGatewaySvc.createSharesDepositRequest(lotIds);
            return sharesDepositPromise;
        };

        vm.createlot = function (equityHolderId, sourceId, sourceEvent) {
            var createLotPromise = vm.transactionsGateway.createLot(equityHolderId, sourceId, sourceEvent);
            return createLotPromise;
        };

        vm.getDisplayAwardType = function () {
            let type;
            if (vm.rsEvent.restrictedAward) {
                type = vm.rsEvent.restrictedAward.awardType;
                if (vm.rsEvent.restrictedAward.isHybridModel) type = type.replace('B', 'H');
            }
            return type;
        };

        vm.makeDirty = (transactionAttribute) => {
            transactionAttribute.isDirty = true;
        }

        this.updatePiuRepurchaseEvent = () => {
            const updatePromise = transactionsGatewaySvc.updatePiuRepurchaseEvent(this.piuRepurchaseEvent.id, this.piuRepurchaseEvent);
            return updatePromise;
        }
        this.getLongSharesForEquityHolder = function (equityHolderId, statusFilter) {
            return vm.transactionsGateway.getLongSharesForEquityHolderPromise(equityHolderId, statusFilter);
        };

        this.createManualLsTransaction = function (request) {
            return vm.transactionsGateway.createManualLsTransactionPromise(request);
        };
    }
})();
