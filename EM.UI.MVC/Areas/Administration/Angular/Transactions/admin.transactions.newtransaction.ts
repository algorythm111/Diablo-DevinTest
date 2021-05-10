(function () {
    "use strict";
    angular.module("admin.transactions").controller("adminTransactionsNewTransactionsController", vmFn);
    vmFn.$inject = ["$interval", "transactionSvc", "$state", "uiAlertsService", "validationService", "$scope", "$timeout", "$sessionStorage", "$q", "$confirm", "customModalTemplateProvider"];

    function vmFn($interval, transactionSvc, $state, uiAlertsService, validationService, $scope, $timeout, $sessionStorage, $q, $confirm, customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider) {
        const vm = this;
        vm.grantDetails = {};
        vm.uiAlertsService = uiAlertsService;
        vm.valSvc = validationService;
        uiAlertsService.clearAlerts();
        vm.transactionSvc = transactionSvc;
        vm.marketCloseDate = new Date("11/15/2016 16:44:00");
        vm.isParticipantEditable = true;
        vm.isGrantEditable = true;
        vm.exercise = {};
        vm.shadowExercise = {}; // This is what is actually sent to server so we can manipulate it without updating the view
        vm.loadingparticipant = false;
        vm.noparticipantFound = false;
        vm.timeTillMarketShutOff = {};
        vm.loadingGrants = false;
        vm.loadingOptions = false;
        vm.isSAR = false;
        vm.grantPaymentOptions = [];
        vm.visibility = { };
        vm.loading = false;
        vm.loadingFmvForExerciseDate = false;
        vm.exercisingFromStorage = false;
        vm.grantOptions = [];
        vm.validationContext = {
            newTransactionForm: true
        }
        vm.isOnFocus = true;
        vm.lastSearchedName = "";
        vm.storage = $sessionStorage;
        window.currentContext.set('ADMINISTRATION.TRANSACTIONS.EQUITYTRANSACTIONS.NEWTRANSACTION');
        if (vm.storage["participant_id"] && vm.storage["grant_id"] && vm.storage["award_type"]) {
            vm.loading = true;
            vm.exercisingFromStorage = true;
            vm.isParticipantEditable = false;
            vm.exercise.equityHolderId = vm.storage["participant_id"];
            const equityHolderPromise = vm.transactionSvc.getParticipant(vm.exercise.equityHolderId);
            const grantType = vm.storage["award_type"];
            const grantId = vm.storage["grant_id"];
            let grantPromise = null;
            if (["ISO", "NQSO", "CSAR", "SSAR"].indexOf(grantType) > -1) {
                grantPromise = vm.transactionSvc.getGrant(grantId);
            }

            if (["RSA", "RSU", "RSP", "CRSU"].indexOf(grantType) > -1) {
                grantPromise = vm.transactionSvc.getRSAward(grantId);
            }

            if (["PSS", "PSSM", "PSSB", "PSU", "PSUM", "PSUB", "CPSU", "CPSUM", "CPSUB"].indexOf(grantType) > -1) {
                grantPromise = vm.transactionSvc.getPerformanceAward(grantId);
            }

            if (grantType === "PNQ") {

                grantPromise = vm.transactionSvc.getPerformanceGrant(grantId);
            }
            $q.all([equityHolderPromise, grantPromise])
                .then(function (results) {
                    vm.loading = false;
                    vm.participant = results[0];
                    if (vm.participant.equityHolderCompanyInfo.terminationDate) {
                        vm.participant.equityHolderCompanyInfo
                            .terminationDate = new Date(vm.participant.equityHolderCompanyInfo.terminationDate);
                    }
                    vm.participantSearchName = results[0].firstName + " " + results[0].lastName + "(" + results[0].equityHolderCode + ")";
                    vm.lastSearchedName = vm.participantSearchName;
                    vm.grant = results[1];
                    vm.grant.isSelectedToCreate = true;
                    vm.getPaymentTypeOptions(vm.grant.planId);
                });

            delete vm.storage["participant_id"] ;
            delete vm.storage["grant_id"];
            delete vm.storage["award_type"];
        }
        const getTimeTilMarketCloseDate = function() {
            const currentTime = new Date();
            const remainingTime = vm.marketCloseDate.getTime() - currentTime.getTime();
            const seconds = ("0" + Math.max(Math.floor((remainingTime / 1000) % 60), 0)).slice(-2);
            const minutes = ("0" + Math.max(Math.floor((remainingTime / 1000 / 60) % 60), 0)).slice(-2);
            const hours = ("0" + Math.max(Math.floor((remainingTime / 1000 / 60 / 60) % 60), 0)).slice(-2);
            vm.timeTillMarketShutOff = {
                'hours': hours,
                'minutes': minutes,
                'seconds': seconds
            }
        };

        vm.pickparticipant = function ($item) {
            vm.exercisingFromStorage = false;
            //vm.participantSearchName = undefined;
            //vm.participant = undefined;
            vm.grant = undefined;
            vm.loadingGrants = true;
            vm.isParticipantEditable = false;
            vm.participant = $item;
            if (vm.participant.equityHolderCompanyInfo.terminationDate) {
                vm.participant.equityHolderCompanyInfo
                    .terminationDate = new Date(vm.participant.equityHolderCompanyInfo.terminationDate);
            }
            vm.participantSearchName = $item.firstName + " " + $item.lastName + "(" + $item.equityHolderCode + ")";
            vm.lastSearchedName = vm.participantSearchName;
            vm.exercise.equityHolderId = $item.id;
            vm.getExerciseableGrants($item.id);
        };

        $interval(function() {
                getTimeTilMarketCloseDate();
        }, 1000);

        vm.startEditingParticipant = function () {
            vm.isParticipantEditable = true;
 
        }

        vm.getExerciseableGrants = function (equityHolderId) {
            const grantsPromise = vm.transactionSvc.getExerciseableGrants(equityHolderId);
            grantsPromise.then(function (result) {
                const activeGrants = [];
                const grants = result.data;
                vm.is10b51Eligible = false;
                vm.canCreateLot = false;
                grants.forEach(function (grant) {
                    activeGrants.push(grant);
                    if (grant.is10b51Eligible === true) {
                        vm.is10b51Eligible = true;
                    }
                    if (grant.canCreateLot === true) {
                        vm.canCreateLot = true;
                    }
                });

                vm.grantOptions = activeGrants;
                if (vm.grantOptions.length === 1) {
                    vm.grant = vm.grantOptions[0];
                    vm.grantOptions[0].isSelectedToCreate = true;
                    vm.getPaymentTypeOptions(vm.grantOptions[0].planId);
                }
                vm.loadingGrants = false;
            });
            grantsPromise.catch(function() {
                vm.loadingGrants = false;
            });
        }

        vm.getPaymentTypeOptions = function(planId) {
            vm.loadingOptions = true;
            vm.exercise.awardId = vm.grant.id;
            const optionsPromise = vm.transactionSvc.getPaymentOptions(planId);
            optionsPromise.then(function (result) {
                vm.loadingOptions = false;
                result.data.forEach(function(paymentOption) {
                    if (paymentOption.awardType === vm.grant.awardType) {
                        vm.grantPaymentOptions = paymentOption.allowedGrantPaymentMethods;
                            if (_.find(paymentOption.allowedShareElectionMethods,
                                function(method) { return method === "Sell All" })) {
                                vm.visibility.sellAllAllowed = true;
                                vm.grantPaymentOptions.push("Cashless");

                                if (paymentOption.awardType === 'SSAR') vm.grantPaymentOptions.push("Other");
                            }
                            if (_.find(paymentOption.allowedShareElectionMethods,
                                function (method) { return method === "Sell Remaining" })) {
                                vm.visibility.sellRemainingAllowed = true;
                            }

                            if (vm.grant.awardType === "ISO" && !vm.grant.taxAsNQSO) {
                                paymentOption.allowedTaxPaymentMethods.unshift("None");
                                vm.taxPaymentOptions = paymentOption.allowedTaxPaymentMethods;
                            }
                            else {
                                vm.taxPaymentOptions = paymentOption.allowedTaxPaymentMethods;
                            }

                        
                        if (paymentOption.awardType === 'CSAR' || paymentOption.awardType === 'SSAR') {
                            vm.isSAR = true;
                        }
                    }
                });
                vm.getQuote();
            });
        }

        vm.participantTypeAheadFormat = function (model) {
            if (vm.participant && vm.participant.constructor === Array) {
                for (let i = 0; i < vm.proxyparticipant.length; i++) {
                    const cur = vm.participant[i];
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        vm.saveClick = function () {
            const isValid = vm.validationContext.newTransactionForm;
            if (isValid) {
                const maxElectDate = new Date(vm.exercise.exerciseDate);
                if (!angular.isUndefined(maxElectDate)) {
                    maxElectDate.setDate(maxElectDate.getDate() + 30);
                }
                const confirmMessages: string[] = [];

                const exerStatus = vm.exercise && vm.exercise.exerciseStatus;
                const isWhtc = vm.exercise && vm.exercise.awardPaymentMethod === "Withhold to Cover" && vm.exercise.taxPaymentMethod === "Withhold to Cover";
                const isCash = vm.exercise && vm.exercise.awardPaymentMethod === "Cash/Check" && vm.exercise.taxPaymentMethod === "Cash/Check";
                const willCreateLot = exerStatus === "settled" || (exerStatus === "transacted" && !isWhtc && !isCash);
                if (vm.canCreateLot && willCreateLot) {
                    confirmMessages.push(`Share lots will be created and will be sent to the broker for allocation to participants' accounts. <br /><br /> \
                           <em><strong>Warning:</strong> The allocation request cannot be reversed, Continue?</em>`);
                }

                if (vm.exercise &&
                    vm.exercise.take83bElection &&
                    vm.exercise.electionDateFor83b &&
                    vm.exercise.electionDateFor83b > maxElectDate) {
                    confirmMessages.push("A Section 83(b) election must be made within 30 days of the grant date.");
                }

                if (confirmMessages.length > 0) {
                    $confirm({ text: confirmMessages.join(" ") }, { size: "sm", template: customModalTemplateProvider.template })
                        .then(function () {
                            vm.saveExercise();
                        });
                } else {
                    vm.saveExercise();
                }
            } else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                const alert = {
                    type: "danger",
                    message: "There are missing fields required for save. See the tabs and fields indicated below."
                };
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        vm.saveExercise = function () {
            // make sure the exer date isn't before grant date
            const grantDate = new Date(vm.grant.grantDate);
            if (vm.exercise.exerciseDate < grantDate) {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                const alert = {
                    type: "danger",
                    message: "Exercise date must be after grant date"
                };
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                return;
            }
            
            vm.shadowExercise = angular.copy(vm.exercise);
            vm.uiAlertsService.clearAlerts();
            vm.deriveShareElectionMethod();
            if (vm.shadowExercise.awardPaymentMethod === "Cashless") {
                if (vm.grant.awardType === "SSAR" || vm.grant.awardType === "CSAR") {
                    vm.shadowExercise.awardPaymentMethod = "";
                    vm.shadowExercise.taxPaymentMethod = "From Sale Proceeds";
                } else if (vm.grant.awardType === "ISO") {
                    vm.shadowExercise.awardPaymentMethod = "From Sale Proceeds";
                    if (vm.shadowExercise.withholdTaxes) {
                        vm.shadowExercise.taxPaymentMethod = "From Sale Proceeds";
                    } else {
                        vm.shadowExercise.taxPaymentMethod = "";
                    }
                } else {
                    vm.shadowExercise.awardPaymentMethod = "From Sale Proceeds";
                    vm.shadowExercise.taxPaymentMethod = "From Sale Proceeds";
                }
            }
            if (vm.isSAR && (!vm.shadowExercise.awardPaymentMethod|| vm.shadowExercise.awardPaymentMethod === 'Other')) {
                vm.shadowExercise.awardPaymentMethod = "";
            }
            if (vm.shadowExercise.taxPaymentMethod === "None") {
                vm.shadowExercise.taxPaymentMethod = "";
            }
            vm.shadowExercise.isSar = vm.isSAR;
            vm.loading = true;
            vm.shadowExercise.orderActionType = "None";
            if (!vm.shadowExercise.orderActionType && !vm.shadowExercise.stockSwapMethod) {
                vm.shadowExercise.stockSwapMethod = "None";
            }
            if (!vm.shadowExercise.stockSwapMethod) {
                vm.shadowExercise.stockSwapMethod = "None";
            } 

            const saveExercisePromise = vm.transactionSvc.saveExercise(vm.shadowExercise);
            saveExercisePromise.then(function (result) {
                const alert = {
                    type: "success",
                    message: "Transaction was created successfully."
                };
                vm.uiAlertsService.addNewAlert(alert);
                // totango tracking
                if (useTotango) {
                    totango.track("Exercises - Processed by Admin", totangoModules.grant);
                }
                $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: result.createdIds[0] });
                if (result.successful && result.warnings.length > 0) {
                    vm.uiAlertsService.createWarningAlerts(result.warnings);
                }
            });
            saveExercisePromise.catch(function (resp) {
                vm.uiAlertsService.createErrorAlert(resp);
            });
            saveExercisePromise.finally(function () {
                vm.loading = false;
            });    
        }

        vm.exitWithoutSaving = function() {
            $state.go("Transactions.EquityTransactions");
        }

        vm.deriveShareElectionMethod = function() {
            vm.exercise.shareElectionMethod = "";
            if (vm.exercise.awardPaymentMethod === "Cashless") {
                vm.shadowExercise.shareElectionMethod = "Sell All";
            } else if(vm.exercise.awardPaymentMethod !== "Sell to Cover" &&
                      vm.exercise.awardPaymentMethod !== "Withhold to Cover" &&
                      vm.exercise.taxPaymentMethod !== "Sell to Cover" &&
                      vm.exercise.taxPaymentMethod !== "Withhold to Cover") {
                vm.shadowExercise.shareElectionMethod = "Hold All";
            } else if (vm.exercise.awardPaymentMethod === "Sell to Cover" ||
                       vm.exercise.awardPaymentMethod === "Withhold to Cover" ||
                       vm.exercise.taxPaymentMethod !== "Sell to Cover" ||
                       vm.exercise.taxPaymentMethod !== "Withhold to Cover") {
                vm.shadowExercise.shareElectionMethod = "Hold Remaining";
            }
            // only apply sellRemaining if it is selected, it is visible, and it is allowed for the plan
            if (vm.visibility.sellRemainingAllowed && vm.exercise.sellRemaining && vm.visibility.sellRemaining) {
                vm.shadowExercise.shareElectionMethod = "Sell Remaining";
            }
        }
        vm.getSharesExercisable = function() {
            $timeout(function () {
                const sharesExercisablePromise = vm.transactionSvc
                    .getExercisableShares(vm.exercise.awardId, vm.exercise.exerciseDate);
                sharesExercisablePromise.then(function(result) {
                    vm.grant.exercisableShares = result.value;
                });
            });
        }
        vm.updateVisibility = function () {
            vm.visibility.fmvForSharePayment = false;
            vm.visibility.salePrice = false;
            vm.visibility.withholdTaxes = false;
            vm.visibility.sellRemaining = false;
            vm.visibility.attestionOrSurrender = false;
            if (vm.exercise.awardPaymentMethod === "Withhold to Cover" || vm.exercise.awardPaymentMethod === "Stock Swap" ||
                (vm.exercise.awardPaymentMethod === "Sell to Cover" && ["Withhold to Cover", "Stock Swap"].indexOf(vm.exercise.taxPaymentMethod) > -1) ||
                (vm.exercise.awardPaymentMethod === "Cash/Check" && ["Withhold to Cover", "Stock Swap"].indexOf(vm.exercise.taxPaymentMethod) > -1) ||
                (vm.exercise.awardPaymentMethod === "From Account" && ["Withhold to Cover", "Stock Swap"].indexOf(vm.exercise.taxPaymentMethod) > -1) ||
                (vm.exercise.awardPaymentMethod === "Loan" && ["Withhold to Cover", "Stock Swap"].indexOf(vm.exercise.taxPaymentMethod) > -1) ||
                (vm.exercise.awardPaymentMethod === "Payroll Withholding" && ["Withhold to Cover", "Stock Swap"].indexOf(vm.exercise.taxPaymentMethod)> -1)
                ) {
                vm.visibility.fmvForSharePayment = true;
            }

            if ((vm.exercise.awardPaymentMethod === "Cashless") || vm.exercise.awardPaymentMethod === "Sell to Cover" || vm.exercise.taxPaymentMethod === "Sell to Cover" ||
                vm.exercise.sellRemaining ||
                (vm.isSAR && vm.exercise.taxPaymentMethod === "Withhold to Cover")) {
                vm.visibility.salePrice = true;
            }

            if (vm.exercise.awardPaymentMethod === "Cashless") {
                vm.visibility.withholdTaxes = true;
            }

            // the three payment methods that override the sell remaing are 
            // - stock swap
            // - sell to cover
            // - withhold to cover
            if (vm.visibility.sellRemainingAllowed && (
                (["Stock Swap", "Sell to Cover", "Withhold to Cover"].indexOf(vm.exercise.awardPaymentMethod) > -1)
                ||
                (["Stock Swap", "Sell to Cover", "Withhold to Cover"]).indexOf(vm.exercise.taxPaymentMethod) > -1)
                )
            {
                vm.visibility.sellRemaining = true;
            }
            if (vm.exercise.awardPaymentMethod === "Stock Swap" || vm.exercise.taxPaymentMethod === "Stock Swap") {
                vm.visibility.attestationOrSurrender = true;
            } else {
                vm.visibility.attestationOrSurrender = false;
            }
        }

        vm.getQuote = function () {
            $timeout(function() {
                if (vm.grant && vm.exercise.exerciseDate) {
                    vm.loadingFmvForExerciseDate = true;
                    const priceType = vm.getPriceType();
                    const marketPricePromise = vm.transactionSvc
                        .getMarketPrice(vm.exercise.exerciseDate, vm.grant.planId, vm.grant.awardType, priceType);
                    marketPricePromise.then(function(result) {
                        vm.exercise.fmvForExerciseDate = result.value;
                        if (["CSAR", "SSAR", "ISO", "NQSO", "PNQ"].indexOf(vm.grant.awardType) > -1 && vm.exercise.fmvForExerciseDate === 0) {
                            if (vm.exercise.exerciseStatus === 'modeled') {
                                const lastKnownMarketPrice = vm.transactionSvc
                                    .getMarketPrice(vm.exercise.exerciseDate,
                                        vm.grant.planId,
                                        vm.grant.awardType,
                                        "LASTKNOWNGOOD");
                                lastKnownMarketPrice.then(function(result) {
                                    vm.exercise.fmvForExerciseDate = result.value;
                                });
                            } else {
                                vm.exercise.fmvForExerciseDate = 0;
                            }
                        }
                    });
                    marketPricePromise.finally(function() {
                        vm.loadingFmvForExerciseDate = false;
                    });
                }
            });
        }
        vm.getPriceType = function() {
            if (["CSAR", "SSAR"].indexOf(vm.grant.awardType) > -1) {
                return "SAR";
            } else {
                if (["ISO", "NQSO", "PNQ"].indexOf(vm.grant.awardType) > -1) {
                    return "OTAXCOMP";
                } else {
                    return "RTAXCOMP";
                }
            }
        }
        vm.setSelectGrant = function (index) {
            
            for (let i = 0, m = vm.grantOptions.length; i < m; i++) {
                if (i === index) {

                    vm.grantOptions[i].isSelectedToCreate = true;

                    vm.grant = vm.grantOptions[i];
                    // check if grant is expired to exercise
                    if (angular.isDefined(vm.grant.exerciseExpirationDate)) {
                        vm.grant.exerciseExpirationDate = new Date(vm.grant.exerciseExpirationDate);
                        const today = new Date();
                        today.setHours(0, 0, 0, 0);
                        vm.grant.exerciseExpirationDate.setHours(0, 0, 0, 0);
                        if (today.getTime() > vm.grant.exerciseExpirationDate.getTime()) {

                            const expiredDate = (vm.grant.exerciseExpirationDate.getMonth() + 1) + '/' + vm.grant.exerciseExpirationDate.getDate() + '/' + vm.grant.exerciseExpirationDate.getFullYear();

                            uiAlertsService.clearAlerts();

                            const alert = {
                                type: "danger",
                                message: `Cannot create a new option exercise later than the exercise expiration date ${expiredDate}.`
                            };

                            uiAlertsService.addNewAlert(alert);

                            // set vm.grant to null so that it clears out the form.
                            // we need to continue looping for a single selection
                            vm.grant = null;
                            continue;
                        }
                    }
                    vm.getPaymentTypeOptions(vm.grantOptions[i].planId);

                } else {
                    vm.grantOptions[i].isSelectedToCreate = false;
                }
            }
        }

        vm.resetToSuccessfulSearch = function() {
            vm.participantSearchName = vm.lastSearchedName;
            vm.isOnFocus = false;
            $timeout(function() {
                    vm.loadingparticipant = false;
                    vm.noparticipantFound = false;
                },
                500);
        }

        // validation
        $scope.$watch("newTransactionForm.$valid", function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.newTransactionForm = value;
                vm.valSvc.setFormDirty($scope.newTransactionForm);
            }
        });

        
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.newTransactionForm);
        });
    }
})();