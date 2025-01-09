(function () {
    angular.module("admin.esppDispositions").service("adminEsppDispositionsService", svcFn);

    svcFn.$inject = ["adminEsppDispositionsGateway", "$q", "$localStorage"];

    function svcFn(adminEsppDispositionsGateway, $q, $localStorage) {
        var me = this;
        me.gateway = adminEsppDispositionsGateway;
        me.esppDispositionDetail = {};
        me.esppDispositionDetail.dispositionPurchaseLots = [];
        me.validationContext = {};
        me.isLoading = true; // spinner
        me.eqhCodeVisible = true;
        me.responseAsByteArray = true;
        me.securityCurrencyList = []; 
        me.esppDispositionDetail.dispositionCurrency = '';
        
        me.validationContext.isValid = function () {
            return me.validationContext.dispositionDetailForm;
        }

        me.getDispositionDetail = function (id) {
            return me.gateway.getDispositionDetailPromise(id);
            
        }

        me.getDispositionLots = function (eqhId, dispositionDt, dispositionId) {
            return me.gateway.getDispositionLotsPromise(eqhId, dispositionDt, dispositionId);
        }
        
        me.getEsppDispositions = function (pageSize, pageNum, filters, sort) {
            return me.gateway.getEsppDispositionsPromise(pageSize, pageNum, filters, sort);
        }

        me.getparticipantList = function (searchTerm) {
            if (searchTerm === undefined) {
                searchTerm = "";
            }
            var participantListPromise = me.gateway.getparticipantsPromise(searchTerm);
            me.securityCurrencyList = me.getSecurityCurencyFromCache();
            return participantListPromise;
        }

        me.getParticipant = function (equityHolderId, asOfDate) {
            var getParticipantPromise = me.gateway.getParticipant(equityHolderId, asOfDate);
            return getParticipantPromise;
        }

        me.createEsppDisposition = function (disposition) {
            var createPromise = me.gateway.createDisposition(disposition);
            return createPromise;
        }

        me.updateEsppDisposition = function (disposition, dispositionId) {
            var updatePromise = me.gateway.updateDisposition(disposition, dispositionId);
            return updatePromise;
        }

        me.deleteDisposition = function (dispositionId) {
            var deletePromise = me.gateway.deleteDisposition(dispositionId);
            return deletePromise;
        }

        me.initDispositionDetail = function (dispositionId) { 
            const promises = {
                dispositionDetail: me.getDispositionDetail(dispositionId)
            };

            $q.all(promises)
                .then(function (results) {
                    me.esppDispositionDetail = results.dispositionDetail.data;
                    me.securityCurrencyList = me.getSecurityCurencyFromCache();
                    me.esppDispositionDetail.dispositionPurchaseLots.forEach(function (lot) {
                        lot.isSharesSoldDisabled = lot.sharesAvailableToSell === 0 && !lot.lotShares;
                        if (me.isMultiCurrencyEnabled()) {
                            lot.isSharesSoldDisabled = lot.isSharesSoldDisabled ||
                                (me.esppDispositionDetail.dispositionCurrency === undefined ||
                                    lot.planSecurityCurrency !== me.esppDispositionDetail.dispositionCurrency);
                        }
                    });
                    me.esppDispositionDetail.dispositionDate = new Date(me.esppDispositionDetail.dispositionDate);
                    me.esppDispositionDetail.totalFees = me.esppDispositionDetail.brokerFees +
                        me.esppDispositionDetail.commission +
                        me.esppDispositionDetail.secFee +
                        me.esppDispositionDetail.shippingAndHandling +
                        me.esppDispositionDetail.transactionFees;

                    me.calculateTotals();
                    me.latestEqhCodeBuffer = angular.isDefined(me.esppDispositionDetail.equityHolder.equityHolderCode) ? me.esppDispositionDetail.equityHolder.equityHolderCode : "";
                    me.concealEqhCode();
                })
                .catch((error) => {
                    if (error.status == "401") {
                        window.location.href = '/em/Administration/EsppDispositions/Index';
                    }
                });
        };

        me.concealEqhCode = function () {
            me.eqhCodeBuffer = "**********";
            if (angular.isDefined(me.latestEqhCodeBuffer)) {
                me.esppDispositionDetail.equityHolder.equityHolderCode = me.latestEqhCodeBuffer;
            }
            if (!me.eqhCodeVisible) {
                me.latestEqhCodeBuffer = me.eqhCodeBuffer;
            }
        }

        me.revealEqhCode = function () {
            me.latestEqhCodeBuffer = !me.eqhCodeVisible ? me.esppDispositionDetail.equityHolder.equityHolderCode : me.eqhCodeBuffer;
            me.eqhCodeVisible = !me.eqhCodeVisible;
        }

        me.calculateTotals = function () {
            var sumLotShares = 0;
            var sumOI = 0;
            var sumCG = 0;
            var dec1 = 0;
            var dec2 = 0;
            for (var i = 0; i < me.esppDispositionDetail.dispositionPurchaseLots.length; i++) {
                var lot = me.esppDispositionDetail.dispositionPurchaseLots[i];
                if (!isNaN(lot.lotShares) && lot.lotShares != "") {
                    lot.lotShares = Number(Number(lot.lotShares).toFixed(me.esppDispositionDetail.dispositionPurchaseLots[i].sharePrecision));
                    me.esppDispositionDetail.dispositionPurchaseLots[i].lotShares = lot.lotShares;
                    dec2 = lot.sharePrecision;
                    if (dec2 > dec1) dec1 = dec2;
                    if (!me.isMultiCurrencyEnabled() || lot.planSecurityCurrency === me.esppDispositionDetail.dispositionCurrency) {
                        sumLotShares += lot.lotShares;
                    }
                    sumLotShares = Number(Number(sumLotShares).toFixed(dec1));
                }
                if (!isNaN(lot.ordinaryIncome) && (!me.isMultiCurrencyEnabled() || lot.planSecurityCurrency === me.esppDispositionDetail.dispositionCurrency)) {
                    sumOI += lot.ordinaryIncome;
                }
                if (!isNaN(lot.capitalGain) && (!me.isMultiCurrencyEnabled() || lot.planSecurityCurrency === me.esppDispositionDetail.dispositionCurrency)) {
                    sumCG += lot.capitalGain;
                }
            }
            me.esppDispositionDetail.totalLotShares = Number(sumLotShares);
            me.esppDispositionDetail.totalOrdinaryIncome = sumOI;
            me.esppDispositionDetail.totalCapitalGain = sumCG;
        }

        me.isMultiCurrencyEnabled = function () {
            return $localStorage.userProfileLocal.foreignExchangeRateEnabled
                && $localStorage.userProfileLocal.companyCurrencySettings?.allowMultiCurrency
                && $localStorage.userProfileLocal.companyCurrencySettings.currencies?.length > 0;
        }

        me.getSecurityCurencyFromCache = function () {
            let securityCurencies = [];
            if ($localStorage.userProfileLocal.companyCurrencySettings?.currencies?.length > 0) {
                securityCurencies = $localStorage.userProfileLocal.companyCurrencySettings.currencies
                    .map(curr => ({
                        id: curr.isoSymbol,
                        value: `${curr.isoSymbol} (${curr.symbol}) - ${curr.englishName}`
                    }));
            }
            return securityCurencies;
        }
    }
})();