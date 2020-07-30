"use strict";
(function () {
    var NewLongShareTransactionController = /** @class */ (function () {
        function NewLongShareTransactionController($localStorage, $q, $scope, $state, uiAlertsService, validationService, roleEnum, transactionSvc) {
            this.$localStorage = $localStorage;
            this.$q = $q;
            this.$scope = $scope;
            this.$state = $state;
            this.uiAlertsService = uiAlertsService;
            this.validationService = validationService;
            this.lotTableName = "Long Share Lots";
            if ($localStorage.userProfileLocal.roleId !== roleEnum.NewAdvisor || !$localStorage.userProfileLocal.enableLongShares) {
                $state.go("Transactions.LongShares");
            }
            this.transactionService = transactionSvc;
            this.isLoadingLots = false;
            this.isProcessingTransaction = false;
            this.isSearchingParticipants = false;
            this.noMatchingParticipantFound = false;
            this.participant = null;
            this.participantLongShareLots = [];
            this.participantSearchEnabled = true;
            this.participantSearchHasFocus = true;
            this.transaction = {};
            $scope.$watch("newLongShareTransactionForm.$valid", this.onTransactionFormValidityChange.bind(this));
            $scope.$on("manualValidation", this.onManualValidation.bind(this));
            this.transactionService.isInitialized.initialized = true;
        }
        Object.defineProperty(NewLongShareTransactionController.prototype, "createTransactionButtonDisabled", {
            //#region properties
            get: function () {
                return this.isSearchingParticipants || this.isLoadingLots ||
                    !this.isEquityHolderSelected || !this.isLotSelected;
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(NewLongShareTransactionController.prototype, "isEquityHolderSelected", {
            get: function () {
                return typeof this.transaction.equityHolderId !== "undefined" &&
                    this.transaction.equityHolderId !== null;
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(NewLongShareTransactionController.prototype, "isLotSelected", {
            get: function () {
                return typeof this.selectedLot !== "undefined" && this.selectedLot !== null;
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(NewLongShareTransactionController.prototype, "isTransactionFormValid", {
            get: function () {
                return this.$scope.newLongShareTransactionForm.$valid &&
                    this.isEquityHolderSelected &&
                    this.isLotSelected;
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(NewLongShareTransactionController.prototype, "maxExercisableShares", {
            get: function () {
                return typeof this.selectedLot === "undefined" || this.selectedLot === null
                    ? Number.MAX_VALUE
                    : this.selectedLot.availableshares;
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(NewLongShareTransactionController.prototype, "processingTransaction", {
            get: function () {
                return this.isProcessingTransaction;
            },
            enumerable: true,
            configurable: true
        });
        Object.defineProperty(NewLongShareTransactionController.prototype, "selectedEquityHolderId", {
            get: function () {
                return this.transaction.equityHolderId;
            },
            enumerable: true,
            configurable: true
        });
        //#endregion
        //#region public methods
        NewLongShareTransactionController.prototype.createNewTransaction = function () {
            var _this = this;
            this.uiAlertsService.clearAlerts();
            if (!this.isTransactionFormValid) {
                this.uiAlertsService.addNewAlert({
                    message: "One or more required fields are missing or invalid",
                    type: "danger"
                });
                this.$scope.$broadcast("manualValidation");
                return;
            }
            this.isProcessingTransaction = true;
            this.uiAlertsService.createSavingAlert();
            var equityHolderId = this.participant.id;
            var lotSaleRequest = this.createLotSaleRequest(this.transaction);
            this.transactionService.createManualLsTransaction(lotSaleRequest)
                .then(function (result) {
                _this.isProcessingTransaction = false;
                _this.uiAlertsService.clearAlerts();
                if (result.successful) {
                    _this.clearAndSetFormPristine();
                    _this.getLotsForParticipant(equityHolderId);
                    _this.uiAlertsService.createSavedAlert();
                }
                else {
                    _this.uiAlertsService.createErrorAlert({ data: { errors: result.errors } });
                    _this.$scope.$broadcast("manualValidation");
                }
            })
                .catch(function (reason) {
                _this.uiAlertsService.clearAlerts();
                _this.uiAlertsService.createErrorAlert(reason);
            })
                .finally(function () {
                _this.isProcessingTransaction = false;
            });
        };
        NewLongShareTransactionController.prototype.enableParticipantSearch = function () {
            this.participantSearchEnabled = true;
        };
        NewLongShareTransactionController.prototype.exitWithoutSaving = function () {
            this.uiAlertsService.clearAlerts();
            this.$state.go("Transactions.LongShares");
        };
        NewLongShareTransactionController.prototype.getParticpantName = function (participant) {
            if (typeof participant === "undefined" || participant === null) {
                return "";
            }
            return participant.firstName + " " + participant.lastName + " (" + participant.equityHolderCode + ")";
        };
        NewLongShareTransactionController.prototype.onParticipantSearchBlur = function () {
            this.participantSearchName = this.lastSearchedName;
            this.participantSearchHasFocus = false;
            this.isLoadingParticipantInfo = false;
            this.noMatchingParticipantFound = false;
        };
        NewLongShareTransactionController.prototype.onParticipantSearchFocus = function (event) {
            this.participantSearchHasFocus = true;
        };
        NewLongShareTransactionController.prototype.onSelectLot = function (lot) {
            this.transaction.lotId = lot.lotid;
            this.selectedLot = lot;
        };
        NewLongShareTransactionController.prototype.onSelectParticipant = function (participant, equityHolderId, participantName, event) {
            this.uiAlertsService.clearAlerts();
            this.clearAndSetFormPristine();
            this.participant = participant;
            this.participantSearchEnabled = false;
            if (angular.isDefined(this.participant.equityHolderCompanyInfo.terminationDate)) {
                this.participant.equityHolderCompanyInfo.terminationDate =
                    new Date(this.participant.equityHolderCompanyInfo.terminationDate);
            }
            this.participantSearchName = this.getParticpantName(participant);
            this.lastSearchedName = this.participantSearchName;
            this.transaction.equityHolderId = participant.id;
            this.getLotsForParticipant(this.participant.id);
        };
        NewLongShareTransactionController.prototype.participantSearchInputFormatter = function (value) {
            if (typeof this.participant !== "undefined" && this.participant !== null && angular.isArray(this.participant)) {
                return this.getParticpantName(this.participant);
            }
            return value;
        };
        NewLongShareTransactionController.prototype.searchParticipants = function (value) {
            var _this = this;
            var defered = this.$q.defer();
            this.transactionService.getparticipantList(value)
                .then(function (result) {
                if (result.length === 0) {
                    _this.clearAndSetFormPristine();
                }
                defered.resolve(result);
            })
                .catch(function (reason) {
                defered.reject(reason);
            });
            return defered.promise;
        };
        //#endregion
        //#region private methods
        NewLongShareTransactionController.prototype.clearAndSetFormPristine = function () {
            this.clearTransactionData();
            this.$scope.newLongShareTransactionForm.$setUntouched();
            this.$scope.newLongShareTransactionForm.$setPristine();
        };
        NewLongShareTransactionController.prototype.clearParticipantData = function () {
            this.participant = null;
            this.participantLongShareLots = [];
        };
        NewLongShareTransactionController.prototype.clearTransactionData = function () {
            this.transaction.equityHolderId = null;
            this.transaction.lotId = null;
            this.transaction.saleDate = null;
            this.transaction.salePrice = null;
            this.transaction.sharesSold = null;
            this.selectedLot = null;
            this.selectedLotId = "";
        };
        NewLongShareTransactionController.prototype.createLotSaleRequest = function (transaction) {
            return {
                equityHolderId: transaction.equityHolderId,
                lotShareSales: [{
                        lotId: transaction.lotId,
                        numOfShares: transaction.sharesSold,
                    }],
                orderType: "NA",
                saleDateOverride: transaction.saleDate,
                salePriceOverride: transaction.salePrice
            };
        };
        NewLongShareTransactionController.prototype.getLotsForParticipant = function (equityHolderId, useLoadingSpinner) {
            var _this = this;
            if (useLoadingSpinner === void 0) { useLoadingSpinner = true; }
            if (typeof equityHolderId !== "number") {
                this.isLoadingLots = false;
                this.clearParticipantData();
                return;
            }
            this.isLoadingLots = useLoadingSpinner;
            this.transactionService.getLongSharesForEquityHolder(equityHolderId, ["Active"])
                .then(function (result) {
                _this.participantLongShareLots = result.data;
            })
                .catch(function (reason) {
                _this.uiAlertsService.clearAlerts();
                _this.uiAlertsService.addNewAlert({
                    message: "Unable to retrieve participant lot information",
                    type: "danger"
                });
                _this.participantLongShareLots = [];
            })
                .finally(function () {
                _this.isLoadingLots = false;
            });
        };
        NewLongShareTransactionController.prototype.onManualValidation = function () {
            this.validationService.setFormDirty(this.$scope.newLongShareTransactionForm);
        };
        NewLongShareTransactionController.prototype.onTransactionFormValidityChange = function (newValue, oldValue, scope) {
            if (typeof newValue !== "boolean" || newValue === oldValue || !this.isEquityHolderSelected || !this.isLotSelected) {
                return;
            }
            this.validationService.setFormDirty(scope.newLongShareTransactionForm);
        };
        NewLongShareTransactionController.$inject = [
            "$localStorage", "$q", "$scope", "$state", "uiAlertsService",
            "validationService", "roleEnum", "transactionSvc"
        ];
        return NewLongShareTransactionController;
    }());
    angular.module("admin.transactions").controller("newLongShareTransactionController", NewLongShareTransactionController);
})();
//# sourceMappingURL=admin.transactions.ctrl.newLongShareTransaction.js.map