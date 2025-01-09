(function() {
    angular.module("admin.esppDispositions").controller("adminEsppDispositionsDetailController", ctrlFn);

    ctrlFn.$inject = ["adminEsppDispositionsService", "uiAlertsService", "$scope", "$state", "$sessionStorage", "$q", "$timeout", "validationService", "$localStorage", "roleEnum"];

    function ctrlFn(adminEsppDispositionsService, uiAlertsService, $scope, $state, $sessionStorage, $q, $timeout, validationService, $localStorage, roleEnum) {
        var vm = this;
        vm.isParticipantEditable = true;
        vm.isParticipantSelected = false;
        vm.esppDispositionService = adminEsppDispositionsService;
        var pathArray = window.location.pathname.split('/');
        var dispositionId = pathArray.pop();
        uiAlertsService.clearAlerts();
        vm.loadingparticipant = false;
        vm.noparticipantFound = false;
        var sharesToSell = 0;
        vm.isOnFocus = true;
        vm.storage = $sessionStorage;
        vm.disposition = {};
        vm.valSvc = validationService;
        vm.disabledBtnClass = "";
        vm.isNewDisposition = true;
        vm.isEquityHolderNameMasked = false;
        vm.isNewDisposition = isNewDisposition(dispositionId);
        if (vm.isNewDisposition) {
            vm.disabledBtnClass = "disabled-btn";
        }
        currentContext.set("ADMINISTRATION.DISPOSITIONS.DISPOSITIONDETAIL");

        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            vm.showIcon = true;
            vm.esppDispositionService.eqhCodeVisible = false;
        } else {
            vm.showIcon = false;
            vm.esppDispositionService.eqhCodeVisible = true;
        }
        vm.eqhCodeVisible = vm.esppDispositionService.eqhCodeVisible;

        vm.maskingRestrictions = $localStorage.userProfileLocal?.maskingRestrictions;
        vm.isComponentMasked = function (key: string) {
            return this.maskingRestrictions.includes(key);
        }
        if (this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME')) {
            this.isEquityHolderNameMasked = true;
        }
        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
            if (!vm.showIcon) {
                label = eq.firstName + ' ' + eq.lastName + ' (' + eq.equityHolderCode + ') ' + eq.ownerName;
            } else {
                label = eq.firstName + ' ' + eq.lastName;
            }
            return label;
        }

        vm.revealEqhCode = function () {
            vm.esppDispositionService.revealEqhCode();
        }

        vm.concealEqhCode = function () {
            vm.esppDispositionService.concealEqhCode();
        }


        vm.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };


        // validation
        $scope.$watch('dispositionDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.esppDispositionService.validationContext.dispositionDetailForm = value;
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.dispositionDetailForm);
        });

        const dispositionIdNumber = Number(dispositionId);
        if (angular.isNumber(dispositionIdNumber) && dispositionIdNumber > 0) {
            // is getting detail
            vm.esppDispositionService.initDispositionDetail(dispositionId);
        } else
        {
            vm.esppDispositionService.esppDispositionDetail.equityHolder = vm.participant;
            vm.esppDispositionService.esppDispositionDetail.dispositionType = "Sale";
            vm.esppDispositionService.esppDispositionDetail.dispositionNumber = Math.floor(Math.random() * 1000000);

        }

        vm.validateDispositionDt = function () {

            $timeout(function () {
                if(angular.isDate(vm.esppDispositionService.esppDispositionDetail.dispositionDate))
                {
                    // clear errors
                    uiAlertsService.clearAlerts();
                    var alert = {} as IAlert;
                    vm.getDispositionLots();
                    alert.type = "info";
                    alert.message = "loading disposition lots...";
                    uiAlertsService.addNewAlert(alert);
                }
            });
        }


        vm.getDispositionLots = function () {
            if (dispositionId === "") {
                dispositionId = "0";
            }

            var promise = vm.esppDispositionService.getDispositionLots(
                vm.esppDispositionService.esppDispositionDetail.equityHolder.id,
                vm.esppDispositionService.esppDispositionDetail.dispositionDate, dispositionId);
            promise.then(function (result) {
                vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots = result;
                vm.calculateOICGandTotals();
                vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.forEach(function (lot) {
                    lot.isSharesSoldDisabled = lot.sharesAvailableToSell === 0 && !lot.lotShares;
                    if (vm.esppDispositionService.isMultiCurrencyEnabled()) {
                        lot.isSharesSoldDisabled = lot.isSharesSoldDisabled ||
                            (vm.esppDispositionService.esppDispositionDetail.dispositionCurrency === undefined ||
                            lot.planSecurityCurrency !== vm.esppDispositionService.esppDispositionDetail.dispositionCurrency);
                    }

                    if (lot.sharesAvailableToSell > 0 && vm.isNewDisposition) {
                        vm.sharesToSell = sharesToSell + lot.sharesAvailableToSell;
                    }
                });
            });
            promise.finally(function () {
                if (!vm.isNewDisposition) {
                    vm.esppDispositionService.calculateTotals();
                }
                uiAlertsService.clearAlerts();
            });
        };

        //round a number to fixed decimal places
        function round(value, decimals) {
            const numberValue = Number(value + 'e' + decimals);
            return Number(Math.round(numberValue) + 'e-' + decimals).toFixed(decimals);
        }

        vm.updateTotalFees = function() {
            var totFees = 0;

            if (!isNaN(vm.esppDispositionService.esppDispositionDetail.brokerFees)) {
                totFees += vm.esppDispositionService.esppDispositionDetail.brokerFees;
            }
            if (!isNaN(vm.esppDispositionService.esppDispositionDetail.commission)) {
                totFees += vm.esppDispositionService.esppDispositionDetail.commission;
            }
            if (!isNaN(vm.esppDispositionService.esppDispositionDetail.secFee)) {
                totFees += vm.esppDispositionService.esppDispositionDetail.secFee;
            }
            if (!isNaN(vm.esppDispositionService.esppDispositionDetail.shippingAndHandling)) {
                totFees += vm.esppDispositionService.esppDispositionDetail.shippingAndHandling;
            }
            if (!isNaN(vm.esppDispositionService.esppDispositionDetail.transactionFees)) {
                totFees += vm.esppDispositionService.esppDispositionDetail.transactionFees;
            }
            vm.esppDispositionService.esppDispositionDetail.totalFees = round(totFees, 2);
        }

        vm.calculateOICGandTotals = function () {
            for (var i = 0; i < vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                var lot = vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots[i];
                lot.taxPrice = vm.getTaxPrice(lot);
                lot.ordinaryIncome = vm.getOI(lot);
                lot.capitalGain = vm.getCG(lot);
                lot.taxTreatment = vm.get_QD_DD(lot);
            }
            vm.esppDispositionService.calculateTotals();
        }

        vm.get_QD_DD = function(purchaseLot) {
            var qd_dd;
            var gDate = new Date(purchaseLot.enrollmentGrantDate);
            var pDate = new Date(purchaseLot.purchaseDate);
            var dispoDate = new Date(vm.esppDispositionService.esppDispositionDetail.dispositionDate);
            var flag423 = purchaseLot.qualified423Plan;
            var dispoType = vm.esppDispositionService.esppDispositionDetail.dispositionType;

            if (dispoType === "Certification" || dispoType === "Transfer to Other Broker" || dispoType === "Transfer to Non-ESPP Account" || dispoType === "Other Transfer")
                qd_dd = "TR";
            else
                if (dispoType === "Other Qualifying Disposition" || dispoType === "Transfer to Spouse" || dispoType === "QDRO Transfer" || dispoType === "Transfer to Estate") {
                    if (flag423 === 'N')
                        qd_dd = 'NQ';
                    else
                        qd_dd = 'QD';
                }
                else
                    if (dispoType === "Sale" || dispoType === "Gift - Not to Spouse" || dispoType === "Other Disposition") {
                        if (flag423 === 'N')
                            qd_dd = 'NQ';
                        else {
                            var grantYr = gDate.getFullYear();
                            gDate.setFullYear(grantYr + 2);

                            var purchYr = pDate.getFullYear();
                            pDate.setFullYear(purchYr + 1);

                            var dateC = (gDate > pDate ? gDate : pDate);

                            qd_dd = (dispoDate <= dateC ? 'DD' : 'QD');
                        }
                    }
            return qd_dd;
        }


        vm.recalculateOICGandTotals = function (purchaselotId) {
            for (var i = 0; i <  vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                var lot = vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots[i];

                if (lot.purchaseLotId == purchaselotId) {
                    lot.taxPrice =  vm.getTaxPrice(lot);
                    lot.ordinaryIncome = vm.getOI(lot);
                    lot.capitalGain = vm.getCG(lot);
                    lot.taxTreatment = vm.get_QD_DD(lot);
                }
            }
            vm.esppDispositionService.calculateTotals();
        }

        vm.restrictDecimal = function (event) {
            if (event.which < 48 || event.which > 57) {
                event.preventDefault();
            }
        }

        vm.get_QD_DD = function (purchaseLot) {
            var qd_dd;
            var gDate = new Date(purchaseLot.enrollmentGrantDate);
            var pDate = new Date(purchaseLot.purchaseDate);
            var dispoDate = new Date(vm.esppDispositionService.esppDispositionDetail.dispositionDate);
            var flag423 = purchaseLot.qualified423Plan;
            var dispoType = vm.esppDispositionService.esppDispositionDetail.dispositionType;
            if (dispoType === "Certification" || dispoType === "Transfer to Other Broker" || dispoType === "Transfer to Non-ESPP Account" || dispoType === "Other Transfer")
                qd_dd = "TR";
            else
                if (dispoType === "Other Qualifying Disposition" || dispoType === "Transfer to Spouse" || dispoType === "QDRO Transfer" || dispoType === "Transfer to Estate") {
                    if (flag423 === 'N')
                        qd_dd = 'NQ';
                    else
                        qd_dd = 'QD';
                }
                else
                    if (dispoType === "Sale" || dispoType === "Gift - Not to Spouse" || dispoType === "Other Disposition") {
                        if (flag423 === 'N')
                            qd_dd = 'NQ';
                        else {
                            var grantYr = gDate.getFullYear();
                            gDate.setFullYear(grantYr + 2);
                            var purchYr = pDate.getFullYear();
                            pDate.setFullYear(purchYr + 1);
                            var dateC = (gDate > pDate ? gDate : pDate);
                            qd_dd = (dispoDate <= dateC ? 'DD' : 'QD');
                        }
                    }
            return qd_dd;
        }



        vm.getTaxPrice = function(purchaseLot) {
            var priceA, priceB;
            if (purchaseLot.taxTreatment != 'QD')
                purchaseLot.taxPrice = purchaseLot.purchaseDateFMV - purchaseLot.purchasePrice;
            else {
                priceA = vm.esppDispositionService.esppDispositionDetail.dispositionPrice - purchaseLot.purchasePrice;
                priceB = purchaseLot.grantDateFMV * purchaseLot.discountRate;

                purchaseLot.taxPrice = (priceA < priceB ? priceA : priceB);
            }
            if (!isNaN(purchaseLot.lotShares)) {
                purchaseLot.sharesAvailableToSell = purchaseLot.initialSharesAvailableToSell - purchaseLot.lotShares;
                purchaseLot.sharesAvailableToSell = Number(Number(purchaseLot.sharesAvailableToSell).toFixed(purchaseLot.sharePrecision));

            } else {
                purchaseLot.sharesAvailableToSell = purchaseLot.initialSharesAvailableToSell; }


            return purchaseLot.taxPrice > 0 ? purchaseLot.taxPrice : 0;
        }

        vm.getdecimalplaces = function (a) {
            return (a != Math.floor(a)) ? (a.toString()).split('.')[1].length : 0;
        }

        vm.getOI = function (purchaseLot) {
            if (purchaseLot.lotShares == 0)
                return 0;

            if (purchaseLot.qualified423Plan == 'N')
                purchaseLot.ordinaryIncome = purchaseLot.taxPrice * purchaseLot.lotShares;
            else {
                if (purchaseLot.taxTreatment == 'QD')
                    purchaseLot.ordinaryIncome = (vm.esppDispositionService.esppDispositionDetail.dispositionPrice < purchaseLot.purchasePrice ? 0 : purchaseLot.taxPrice * purchaseLot.lotShares);
                else
                    purchaseLot.ordinaryIncome = purchaseLot.taxPrice * purchaseLot.lotShares;
            }
            return purchaseLot.ordinaryIncome;
        }

        vm.getCG = function(purchaseLot) {
            if (isNaN(purchaseLot.lotShares) == true)
                return purchaseLot.capitalGain = "";

            if (purchaseLot.qualified423Plan == 'N')
                return purchaseLot.capitalGain = "";

            purchaseLot.capitalGain = (purchaseLot.lotShares * vm.esppDispositionService.esppDispositionDetail.dispositionPrice) - ((purchaseLot.lotShares * purchaseLot.purchasePrice) + purchaseLot.ordinaryIncome);

            return purchaseLot.capitalGain;
        }

        vm.dispositionDetail = { open: true };
        vm.transactionDetail = { open: true };
        vm.dispositionLots = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function() {
            if (vm.toggleAllText === "Collapse All") {
                vm.dispositionDetail.open = vm.transactionDetail.open = vm.dispositionLots.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.dispositionDetail.open = vm.transactionDetail.open = vm.dispositionLots.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }


        vm.persistDisposition = function (shouldExit, event) {
            // clear errors
            uiAlertsService.clearAlerts();
            var alert = {} as IAlert;
            //raise an error if there are no shares to dispose
            if (vm.isNewDisposition) {
                if (isNaN(vm.sharesToSell) || vm.sharesToSell == 0) {
                    alert.type = "danger";
                    alert.message =
                        "ERROR:There are no shares to dispose for the selected date. Please try a different date or select another participant.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                    return;
                }
            } else {
                vm.sharesToSell = 0;
                for (var i = 0; i < vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                    var lot = vm.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots[i];

                    if (lot.sharesAvailableToSell > 0) {
                        vm.sharesToSell = vm.sharesToSell + lot.sharesAvailableToSell;
                    }
                }
            }

            if (!isNaN(vm.sharesToSell) || vm.sharesToSell > 0) {
                // check validation
                var isValid = vm.esppDispositionService.validationContext.isValid();
                if (isValid) {

                    if (vm.esppDispositionService.esppDispositionDetail.totalLotShares != vm.esppDispositionService.esppDispositionDetail.shares) {
                        vm.esppDispositionService.validationContext.persistTabErrors = true;
                        alert.type = "danger";
                        alert.message = "ERROR: Disposition Shares " + vm.esppDispositionService.esppDispositionDetail.shares + ", must match Total Shares Disposed, " + vm.esppDispositionService.esppDispositionDetail.totalLotShares +
                            ". RULE: Disposed shares and lots can be fractional, but the sum of the disposed shares must equal to the 'Number of Shares'.";
                        uiAlertsService.addNewAlert(alert);
                        $scope.$broadcast("manualValidation", true);
                    }
                    else{
                        vm.esppDispositionService.validationContext.persistTabErrors = false;
                        vm.shouldExitAfterOperation = shouldExit;
                        alert.type = "info";
                        alert.message = "Saving...";
                        uiAlertsService.addNewAlert(alert);

                        if (vm.isNewDisposition) {
                            vm.createDisposition();
                        } else {
                            vm.updateDisposition();
                        }
                    }
                } else {
                    vm.esppDispositionService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    alert.message = "There are missing fields or wrong values required for save. See the fields indicated below.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                }
            }
        }


        vm.createDisposition = function () {
            var promise = vm.esppDispositionService.createEsppDisposition(vm.esppDispositionService.esppDispositionDetail);
            promise.then(function result(resp) {
                var alert = {} as IAlert;

                alert.message = "Disposition created successfully";
                vm.isNewPlan = false;

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);
                if (vm.shouldExitAfterOperation) {
                    window.location.href = "../Index";
                } else {
                    window.location.href = '/em/Administration/EsppDispositions/Detail/' + resp.createdIds[0];
                }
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
            });
        }


        vm.updateDisposition = function () {
            var promise = vm.esppDispositionService.updateEsppDisposition(vm.esppDispositionService.esppDispositionDetail, dispositionId);
            promise.then(function result(resp) {
                if (vm.shouldExitAfterOperation) {
                    window.location.href = '../Index';
                }
                var alert = {} as IAlert;
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);
                vm.getDispositionLots();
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
            });
        }


        vm.saveDisposition = function () {
            vm.persistDisposition(false);
        }

        vm.saveDispositionAndExit = function () {
            vm.persistDisposition(true);
        }

        vm.exit = function () {
            window.location.href = '../Index';
        }

        function hasNoId() {
            var currentPathArray = window.location.pathname.split('/');
            var pathId = Number(currentPathArray.pop());
            if (isNaN(pathId)) {
                return true;
            } else if (pathId > 0) {
                return false;
            }
            return true;
        }

        function isNewDisposition(dispositionId) {
            if (!dispositionId) {
                return true;
            } else if (dispositionId > 0) {
                return false;
            }
            return true;
        }

        vm.participantTypeAheadFormat = function (model) {
            if (vm.participant && vm.participant.constructor === Array) {
                for (var i = 0; i < vm.proxyparticipant.length; i++) {
                    var cur = vm.participant[i];
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        vm.pickparticipant = function ($item) {
            vm.isParticipantEditable = false;
            vm.participant = $item;
            var firstName = $item.firstName ? $item.firstName : ""; // first and last name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            if (!vm.eqhCodeVisible) {
                var buffer = "**********";
                if (firstName && lastName) {
                    vm.participantSearchName = lastName + ", " + firstName + " (" + buffer + ")";
                } else {
                    vm.participantSearchName = "(" + buffer + ")";
                }
                vm.esppDispositionService.latestEqhCodeBuffer = buffer;
                vm.esppDispositionService.eqhCodeBuffer = buffer;
                vm.lastSearchedName = vm.participantSearchName;
            } else {
                if (firstName && lastName) {
                    const code = $item.equityHolderCode == undefined || $item.equityHolderCode == '' ? '' : $item.equityHolderCode;
                    vm.participantSearchName = lastName + ", " + firstName + " (" + code + ") " + $item.ownerName;
                } else {
                    vm.participantSearchName = "(" + $item.equityHolderCode + ")";
                }
                vm.lastSearchedName = vm.participantSearchName;
                vm.esppDispositionService.eqhCodeBuffer = $item.equityHolderCode;
                vm.esppDispositionService.latestEqhCodeBuffer = $item.equityHolderCode;
            }
            vm.isParticipantSelected = true;
            vm.esppDispositionService.esppDispositionDetail.equityHolder = vm.participant;
            if (!isNaN(vm.esppDispositionService.esppDispositionDetail.dispositionDate)){vm.validateDispositionDt(); }
            vm.disabledBtnClass = "";
        };


        if (vm.storage["participant_id"]) {
            vm.loading = true;
            vm.isParticipantEditable = false;
            vm.disposition.equityholder.equityHolderId = vm.storage["participant_id"];
            var equityHolderPromise = vm.esppDispostionService.getParticipant(vm.disposition.equityholder.equityHolderId);

            $q.all([equityHolderPromise])
                .then(function (results) {
                    vm.loading = false;
                    vm.participant = results[0];
                    vm.participantSearchName = results[0].firstName + " " + results[0].lastName + "(" + results[0].equityHolderCode + ")";
                    vm.lastSearchedName = vm.participantSearchName;
                });

            delete vm.storage["participant_id"];
        }


        vm.startEditingParticipant = function () {
            vm.isParticipantEditable = true;
        }

        vm.actionList = [
            {
                displayName: "Save",
                action: vm.saveDisposition,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: vm.saveDispositionAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];

        vm.resetToSuccessfulSearch = function () {
            vm.participantSearchName = vm.lastSearchedName;
            vm.isOnFocus = false;
            $timeout(function () {
                vm.loadingparticipant = false;
                vm.noparticipantFound = false;
            },
                500);
        }


    }
})();