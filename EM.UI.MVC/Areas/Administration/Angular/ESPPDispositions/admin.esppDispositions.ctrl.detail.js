(function() {
    angular.module("admin.esppDispositions").controller("adminEsppDispositionsDetailController", ctrlFn);

    ctrlFn.$inject = ["adminEsppDispositionsService", "uiAlertsService", "$scope", "$state", "$sessionStorage", "$q", "$timeout", "validationService", "$localStorage"];

    function ctrlFn(adminEsppDispositionsService, uiAlertsService, $scope, $state, $sessionStorage, $q, $timeout, validationService, $localStorage) {
        var me = this;
        me.isParticipantEditable = true;
        me.isParticipantSelected = false;
        me.esppDispositionService = adminEsppDispositionsService;
        var pathArray = window.location.pathname.split('/');
        var dispositionId = pathArray.pop();
        uiAlertsService.clearAlerts();
        me.loadingparticipant = false;
        me.noparticipantFound = false;
        var sharesToSell = 0;
        me.isOnFocus = true;
        me.storage = $sessionStorage;
        me.disposition = {};
        me.valSvc = validationService;
        me.disabledBtnClass = "";
        me.isNewDisposition = true;
        me.isNewDisposition = isNewDisposition(dispositionId);
        if (me.isNewDisposition) {
            me.disabledBtnClass = "disabled-btn";
        }
        currentContext.set("ADMINISTRATION.DISPOSITIONS.DISPOSITIONDETAIL");
        
        if ($localStorage.userProfileLocal.hideEqhCode === 'Y' &&
            ($localStorage.userProfileLocal.roleId === 23 || $localStorage.userProfileLocal.roleId === 30741)) {
            me.showIcon = true;
            me.esppDispositionService.eqhCodeVisible = false;
        } else {
            me.showIcon = false;
            me.esppDispositionService.eqhCodeVisible = true;
        }
        me.eqhCodeVisible = me.esppDispositionService.eqhCodeVisible;

        $scope.eqhTypeAheadLabel = function (eq) {
            var label = "";
            if (!me.showIcon) {
                label = eq.firstName + ' ' + eq.lastName + ' (' + eq.equityHolderCode + ') ' + eq.ownerName;
            } else {
                label = eq.firstName + ' ' + eq.lastName;
            }
            return label;
        }

        me.revealEqhCode = function () {
            me.esppDispositionService.revealEqhCode();
        }

        me.concealEqhCode = function () {
            me.esppDispositionService.concealEqhCode();
        }


        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };


        // validation
        $scope.$watch('dispositionDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.esppDispositionService.validationContext.dispositionDetailForm = value;
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.dispositionDetailForm);
        });


        if (angular.isNumber(Number(dispositionId)) && dispositionId > 0) {
            // is getting detail
            me.esppDispositionService.initDispositionDetail(dispositionId);
        } else 
        {
            me.esppDispositionService.esppDispositionDetail.equityHolder = me.participant;
            me.esppDispositionService.esppDispositionDetail.dispositionType = "Sale";
            me.esppDispositionService.esppDispositionDetail.dispositionNumber = Math.floor(Math.random() * 1000000);

        }

        me.validateDispositionDt = function () {
            
            $timeout(function () {
                if(angular.isDate(me.esppDispositionService.esppDispositionDetail.dispositionDate))
                {
                    // clear errors
                    uiAlertsService.clearAlerts();
                    var alert = {};
                    me.getDispositionLots();
                    alert.type = "info";
                    alert.message = "loading disposition lots...";
                    uiAlertsService.addNewAlert(alert);
                }
                });
        }
  

        me.getDispositionLots = function () {
           if (dispositionId === "") {
                dispositionId = 0;
            }

            var promise = me.esppDispositionService.getDispositionLots(
                me.esppDispositionService.esppDispositionDetail.equityHolder.id,
                me.esppDispositionService.esppDispositionDetail.dispositionDate, dispositionId);
            promise.then(function (result) {
                me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots = result;
                me.calculateOICGandTotals();
               me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.forEach(function (lot) {
                   lot.isSharesSoldDisabled = lot.sharesAvailableToSell === 0 && !lot.lotShares;

                   if (lot.sharesAvailableToSell > 0 && me.isNewDisposition) {
                       me.sharesToSell = sharesToSell + lot.sharesAvailableToSell;
                   }
                });
            });
            promise.finally(function () {
                if (!me.isNewDisposition) {
                    me.esppDispositionService.calculateTotals();
                }
                uiAlertsService.clearAlerts();
            });
        };

        //round a number to fixed decimal places
        function round(value, decimals) {
            return Number(Math.round(value + 'e' + decimals) + 'e-' + decimals).toFixed(decimals);
        }

        me.updateTotalFees = function() {
            var totFees = 0;
             
                if (!isNaN(me.esppDispositionService.esppDispositionDetail.brokerFees)) {
                    totFees += me.esppDispositionService.esppDispositionDetail.brokerFees;
                }
                if (!isNaN(me.esppDispositionService.esppDispositionDetail.commission)) {
                    totFees += me.esppDispositionService.esppDispositionDetail.commission;
                }
                if (!isNaN(me.esppDispositionService.esppDispositionDetail.secFee)) {
                    totFees += me.esppDispositionService.esppDispositionDetail.secFee;
                }
                if (!isNaN(me.esppDispositionService.esppDispositionDetail.shippingAndHandling)) {
                    totFees += me.esppDispositionService.esppDispositionDetail.shippingAndHandling;
                }
                if (!isNaN(me.esppDispositionService.esppDispositionDetail.transactionFees)) {
                    totFees += me.esppDispositionService.esppDispositionDetail.transactionFees;
                }
            me.esppDispositionService.esppDispositionDetail.totalFees = round(totFees, 2);
        }

        me.calculateOICGandTotals = function () {
            for (var i = 0; i < me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                var lot = me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots[i];
                lot.taxPrice = me.getTaxPrice(lot);
                lot.ordinaryIncome = me.getOI(lot);
                lot.capitalGain = me.getCG(lot);
                lot.taxTreatment = me.get_QD_DD(lot);
            }
            me.esppDispositionService.calculateTotals();
        }

        me.get_QD_DD = function(purchaseLot) {
            var qd_dd;
            var gDate = new Date(purchaseLot.enrollmentGrantDate);
            var pDate = new Date(purchaseLot.purchaseDate);
            var dispoDate = new Date(me.esppDispositionService.esppDispositionDetail.dispositionDate);
            var flag423 = purchaseLot.qualified423Plan;
            var dispoType = me.esppDispositionService.esppDispositionDetail.dispositionType;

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


      me.recalculateOICGandTotals = function (purchaselotId) {
                    for (var i = 0; i <  me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                        var lot = me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots[i];

                        if (lot.purchaseLotId == purchaselotId) {
                           lot.taxPrice =  me.getTaxPrice(lot);
                           lot.ordinaryIncome = me.getOI(lot);
                           lot.capitalGain = me.getCG(lot);
                           lot.taxTreatment = me.get_QD_DD(lot);
                        }
                    }
                    me.esppDispositionService.calculateTotals();
      }

        me.restrictDecimal = function (event) {
            if (event.which < 48 || event.which > 57) {
                event.preventDefault();
            }
        }

        me.get_QD_DD = function (purchaseLot) {
            var qd_dd;
            var gDate = new Date(purchaseLot.enrollmentGrantDate);
            var pDate = new Date(purchaseLot.purchaseDate);
            var dispoDate = new Date(me.esppDispositionService.esppDispositionDetail.dispositionDate);
            var flag423 = purchaseLot.qualified423Plan;
            var dispoType = me.esppDispositionService.esppDispositionDetail.dispositionType;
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



        me.getTaxPrice = function(purchaseLot) {
            var priceA, priceB;
          if (purchaseLot.taxTreatment != 'QD')
                purchaseLot.taxPrice = purchaseLot.purchaseDateFMV - purchaseLot.purchasePrice;
            else {
                priceA = me.esppDispositionService.esppDispositionDetail.dispositionPrice - purchaseLot.purchasePrice;
                priceB = purchaseLot.grantDateFMV * purchaseLot.discountRate;

                purchaseLot.taxPrice = (priceA < priceB ? priceA : priceB);
          }
            if (!isNaN(purchaseLot.lotShares)) {
                purchaseLot.sharesAvailableToSell = purchaseLot.initialSharesAvailableToSell - purchaseLot.lotShares;
            } else {
                purchaseLot.sharesAvailableToSell = purchaseLot.initialSharesAvailableToSell; }
          

            return purchaseLot.taxPrice > 0 ? purchaseLot.taxPrice : 0;
        }

        
        me.getOI = function(purchaseLot) {
            if (purchaseLot.lotShares == 0)
                return 0;

            if (purchaseLot.qualified423Plan == 'N')
                purchaseLot.ordinaryIncome = purchaseLot.taxPrice * purchaseLot.lotShares;
            else {
                if (purchaseLot.taxTreatment == 'QD')
                    purchaseLot.ordinaryIncome = (me.esppDispositionService.esppDispositionDetail.dispositionPrice < purchaseLot.purchasePrice ? 0 : purchaseLot.taxPrice * purchaseLot.lotShares);
                else
                    purchaseLot.ordinaryIncome = purchaseLot.taxPrice * purchaseLot.lotShares;
            }
            return purchaseLot.ordinaryIncome;
        }

        me.getCG = function(purchaseLot) {
            if (isNaN(purchaseLot.lotShares) == true)
                return purchaseLot.capitalGain = "";

            if (purchaseLot.qualified423Plan == 'N')
                return purchaseLot.capitalGain = "";

            purchaseLot.capitalGain = (purchaseLot.lotShares * me.esppDispositionService.esppDispositionDetail.dispositionPrice) - ((purchaseLot.lotShares * purchaseLot.purchasePrice) + purchaseLot.ordinaryIncome);
            
            return purchaseLot.capitalGain;
        }

        me.dispositionDetail = { open: true };
        me.transactionDetail = { open: true };
        me.dispositionLots = { open: true };
        me.toggleAllText = "Collapse All";
        me.toggleAll = function() {
            if (me.toggleAllText === "Collapse All") {
                me.dispositionDetail.open = me.transactionDetail.open = me.dispositionLots.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.dispositionDetail.open = me.transactionDetail.open = me.dispositionLots.open = true;
                me.toggleAllText = "Collapse All";
            }
        }


        me.persistDisposition = function (shouldExit, event) {
            // clear errors
            uiAlertsService.clearAlerts();
            var alert = {};
            //raise an error if there are no shares to dispose
            if (me.isNewDisposition) {
                if (isNaN(me.sharesToSell) || me.sharesToSell == 0) {
                    alert.type = "danger";
                    alert.message =
                        "ERROR:There are no shares to dispose for the selected date. Please try a different date or select another participant.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                    return;
                }
            } else {
                me.sharesToSell = 0;
                for (var i = 0; i < me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                    var lot = me.esppDispositionService.esppDispositionDetail.dispositionPurchaseLots[i];

                    if (lot.sharesAvailableToSell > 0) {
                        me.sharesToSell = me.sharesToSell + lot.sharesAvailableToSell;
                    }
                }
            }

            if (!isNaN(me.sharesToSell) || me.sharesToSell > 0) {
                // check validation
                var isValid = me.esppDispositionService.validationContext.isValid();
                if (isValid) {

                    if (me.esppDispositionService.esppDispositionDetail.totalLotShares != me.esppDispositionService.esppDispositionDetail.shares) {
                        me.esppDispositionService.validationContext.persistTabErrors = true;
                        alert.type = "danger";
                        alert.message = "ERROR: Disposition Shares " + me.esppDispositionService.esppDispositionDetail.shares + ", must match Total Shares Disposed, " + me.esppDispositionService.esppDispositionDetail.totalLotShares +
                            ". RULE: Disposed shares and lots can be fractional, but the sum of the disposed shares must equal to the 'Number of Shares'.";
                        uiAlertsService.addNewAlert(alert);
                        $scope.$broadcast("manualValidation", true);
                    }
                    else{
                        me.esppDispositionService.validationContext.persistTabErrors = false;
                        me.shouldExitAfterOperation = shouldExit;
                        alert.type = "info";
                        alert.message = "Saving...";
                        uiAlertsService.addNewAlert(alert);

                        if (me.isNewDisposition) {
                            me.createDisposition();
                        } else {
                            me.updateDisposition();
                        }
                    }
                } else {
                    me.esppDispositionService.validationContext.persistTabErrors = true;
                    alert.type = "danger";
                    alert.message = "There are missing fields or wrong values required for save. See the fields indicated below.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                }
            }
        }


        me.createDisposition = function () {
            var promise = me.esppDispositionService.createEsppDisposition(me.esppDispositionService.esppDispositionDetail);
            promise.then(function result(resp) {
               var alert = {};

                alert.message = "Disposition created successfully";
                me.isNewPlan = false;

                alert.type = "success";
                uiAlertsService.addNewAlert(alert);
                console.log($state);
                if (me.shouldExitAfterOperation) {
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


        me.updateDisposition = function () {
            var promise = me.esppDispositionService.updateEsppDisposition(me.esppDispositionService.esppDispositionDetail, dispositionId);
            promise.then(function result(resp) {
                if (me.shouldExitAfterOperation) {
                    window.location.href = '../Index';
                }
                var alert = {};
                alert.type = "success";
                alert.message = "Update successful";
                uiAlertsService.addNewAlert(alert);
                me.getDispositionLots();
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


        me.saveDisposition = function () {
            me.persistDisposition(false);
        }

        me.saveDispositionAndExit = function () {
            me.persistDisposition(true);
        }

        me.exit = function () {
                window.location.href = '../Index';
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

        function isNewDisposition(dispositionId) {
            if (!dispositionId) {
                return true;
            } else if (dispositionId > 0) {
                return false;
            }
            return true;
        }

        me.participantTypeAheadFormat = function (model) {
            if (me.participant && me.participant.constructor === Array) {
                for (var i = 0; i < me.proxyparticipant.length; i++) {
                    var cur = me.participant[i];
                    if (model === cur.id) {
                        return cur.firstName + " " + cur.lastName + " (" + cur.equityHolderCode + ")";
                    }
                }
            }
            return model;
        };

        me.pickparticipant = function ($item) {
            me.isParticipantEditable = false;
            me.participant = $item;
            var firstName = $item.firstName ? $item.firstName : ""; // first and last name could be undefined, so convert it to ""
            var lastName = $item.lastName ? $item.lastName : "";
            if (!me.eqhCodeVisible) {
                var buffer = "**********";
                if (firstName && lastName) {
                    me.participantSearchName = lastName + ", " + firstName + " (" + buffer + ")";
                } else {
                    me.participantSearchName = "(" + buffer + ")";
                }
                me.esppDispositionService.latestEqhCodeBuffer = buffer;
                me.esppDispositionService.eqhCodeBuffer = buffer;
                me.lastSearchedName = me.participantSearchName;
            } else {
                if (firstName && lastName) {
                    me.participantSearchName = lastName + ", " + firstName + " (" + $item.equityHolderCode + ") " + $item.ownerName;
                } else {
                    me.participantSearchName = "(" + $item.equityHolderCode + ")";
                }
                me.lastSearchedName = me.participantSearchName;
                me.esppDispositionService.eqhCodeBuffer = $item.equityHolderCode;
                me.esppDispositionService.latestEqhCodeBuffer = $item.equityHolderCode;
            }
            me.isParticipantSelected = true;
            me.esppDispositionService.esppDispositionDetail.equityHolder = me.participant;
            if (!isNaN(me.esppDispositionService.esppDispositionDetail.dispositionDate)){me.validateDispositionDt();}
            me.disabledBtnClass = "";
        };


        if (me.storage["participant_id"]) {
            me.loading = true;
            me.isParticipantEditable = false;
            me.disposition.equityholder.equityHolderId = me.storage["participant_id"];
            var equityHolderPromise = me.esppDispostionService.getParticipant(me.disposition.equityholder.equityHolderId);
            
            $q.all([equityHolderPromise])
                .then(function (results) {
                    me.loading = false;
                    me.participant = results[0];
                    me.participantSearchName = results[0].firstName + " " + results[0].lastName + "(" + results[0].equityHolderCode + ")";
                    me.lastSearchedName = me.participantSearchName;
                });

            delete me.storage["participant_id"];
        }

        
        me.startEditingParticipant = function () {
            me.isParticipantEditable = true;
        }

        me.actionList = [
            {
                displayName: "Save",
                action: me.saveDisposition,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: me.saveDispositionAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit without Saving",
                action: me.exit
            }
        ];

        me.resetToSuccessfulSearch = function () {
            me.participantSearchName = me.lastSearchedName;
            me.isOnFocus = false;
            $timeout(function () {
                    me.loadingparticipant = false;
                    me.noparticipantFound = false;
                },
                500);
        }

    }
})();