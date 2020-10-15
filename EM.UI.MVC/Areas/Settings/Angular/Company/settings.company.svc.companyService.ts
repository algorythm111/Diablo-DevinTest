(function() {
    "use strict";

    angular.module("settings.company").service("companySvc", companySvcFunction);

    companySvcFunction.$inject = ["companyGatewaySvc", "gatewaySvc", "$q", "profileState"];
    function companySvcFunction(companyGatewaySvc, gatewaySvc, $q, profileState) {
        var me = this;

	    me.companyGatewaySvc = companyGatewaySvc;
        
	    me.companyId = 0;
	    me.isInitialized = { initialized: false };
	    me.options = {};
	    me.security = {};
        me.securities = [];
        me.fixLimitOrderChangesSupported = false;
        me.exerciseAgreementTypes = {
            "Plan": "Plan",
            "Grant Package Code": "Grant Package Code"
        }

        me.options.reportParametersOnCsv = {
             "None" : "None" ,
             "Top": "Include on Top" ,
             "Bottom": "Include on Bottom"
        };
        me.selectedBroker = {};
        me.removedBrokers = [];
        me.ftp = {
            testing: false,
            success: false,
            fail: false,
            message : ""
        };

        me.validationContext = {};
        me.validationContext.activeForm = "General"; //default form
        me.validationContext.persistTabErrors = false;
        me.validationContext.generalForm = true;
        me.validationContext.brokerForm = true;
        me.validationContext.configpptPortalForm = true;

        me.validationContext.isValid = function () {
            return me.validationContext.generalForm && me.validationContext.brokerForm && me.validationContext.configpptPortalForm;
        };

        me.getCompanyDetails = function() {
            var getCompanyDetail = me.companyGatewaySvc.getCompanyDetail(me.companyId);
            return getCompanyDetail;
        };

        me.getOptions = function() {
            var getOptions = me.companyGatewaySvc.getOptions(me.companyId);
            return getOptions;
        };

        me.getSecurities = function () {
            var getSecurities = me.companyGatewaySvc.getSecurities();
            return getSecurities;
        };

        me.getBroker = function(brokerId) {
            var getBrokerDetails = me.companyGatewaySvc.getBrokerDetails(brokerId);
            return getBrokerDetails;
        };

        me.updateCompany = function (company) {
            if (me.security != undefined) {
                company.participantPortalConfiguration.participantPortalSettings.marketPriceSecurityId = me.security.id;
            }
            if (me.fixLimitOrderChangesSupported != undefined) {
                me.fLimitOrderChangesSupported = {};
                me.fLimitOrderChangesSupported[me.fixLimitOrderChangesSupported] = "Limit Price Change";
                company.companybrokers[0].limitPriceChange = me.fLimitOrderChangesSupported;
            }
            var updatePromise = me.companyGatewaySvc.updateCompany(company);
            return updatePromise;
        };

        me.testFtpConnection = function () {
            var testFtpPromise = me.companyGatewaySvc.testFtpConnection(me.company.ftpProfile);
            return testFtpPromise;
        };

        me.uploadLogo = function(image) {
            var uploadImagePromise = me.companyGatewaySvc.uploadLogo(image, me.companyId);
            return uploadImagePromise;
        };

        me.deleteLogo = function () {
            var deletePromise = me.companyGatewaySvc.deleteLogo(me.companyId);
            return deletePromise;
        };

        var initializeCompany = function () {
            var getCompanyPromise = me.getCompanyDetails();
            getCompanyPromise.then(function (result) {
                me.company = result;
                if (me.company.ftpProfile.expirationDate != null) {
                    me.company.ftpProfile.expirationDate = me.company.ftpProfile.expirationDate.split(' ')[0];
                } else {
                    me.company.ftpProfile.expirationDate = null;
                }
                me.company.participantPortalConfiguration.dashboardSettings.activityStartDate = new Date(me.company.participantPortalConfiguration.dashboardSettings.activityStartDate);
                me.company.participantPortalConfiguration.tabsSettings.transactionsStartDate = new Date(me.company.participantPortalConfiguration.tabsSettings.transactionsStartDate);
                me.security.id = me.company.participantPortalConfiguration.participantPortalSettings.marketPriceSecurityId;

                if (me.company.participantPortalConfiguration.companyLogo !== '') {
                    me.company.participantPortalConfiguration.companyLogoName = me.companyId + ".png";
                    me.company.participantPortalConfiguration
                        .companyLogoImg = "data:image/png;base64," + me.company.participantPortalConfiguration.companyLogo;
                }
                //ppc labels hack as it comes as a string from the DB
                if (me.company.participantPortalConfiguration.participantPortalLabels != null) {
                    me.company.participantPortalConfiguration.participantPortalLabels = JSON.parse(me.company.participantPortalConfiguration.participantPortalLabels);
                }
            });

            return getCompanyPromise;
        };

        var initializeOptions = function () {
            var optionsPromise = me.getOptions();
            optionsPromise.then(function (result) {
                me.options.dateformats = gatewaySvc.propToArray(result.dateFormats);
                me.options.transferagents = gatewaySvc.propToArray(result.transferAgents);
                me.options.states = gatewaySvc.propToArray(result.states);
                me.options.statesofincorporation = gatewaySvc.propToArray(result.statesOfIncorporation);
                me.options.countriesofincorporation = gatewaySvc.propToArray(result.countriesOfIncorporation);
                me.options.currencies = gatewaySvc.propToArray(result.currencies);
                me.options.fmvbasis = gatewaySvc.propToArray(result.fmvBasis);
                me.options.pricedays = gatewaySvc.propToArray(result.priceDays);
                me.options.exchangeclosedrules = gatewaySvc.propToArray(result.exchangeClosedRules);
                me.options.fixtickers = gatewaySvc.propToArray(result.fixTickers);
                me.options.participanttaxlocations = gatewaySvc.propToArray(result.participantTaxLocations);
                me.options.exerciserule = gatewaySvc.propToArray(result.exerciseRule);
                me.options.possiblebrokers = gatewaySvc.propToArray(result.possibleBrokers);
                me.options.companybrokers = result.companyBrokers;
                me.options.hasSeedCapital = result.hasSeedCapital;
                me.options.possibleMinPriceIncrement = gatewaySvc.propToArray(result.possibleMinPriceIncrement);
                me.options.stcBufferAmountValues = result.stcBufferAmountValues;
                me.options.useBankingForIncremental = [{
                    id: true,
                    value: "Banking  Processing Date"
                }, {
                    id: false,
                    value: "Vesting Processing Date"
                }];
            });

            return optionsPromise;
        };

        var initializeSecurities = function () {
            var securitiesPromise = me.getSecurities();
            securitiesPromise.then(function (result) {
                me.securities = result.data;
            });

            return securitiesPromise;
        };

        me.getBrokerDetails = function (brokerId, brokerSettings) {
            // check if broker information is available in me.companySvc.options.possiblebrokers, if not, getBrokerDetails
            var brokerFromRemoved: {
                toDelete: boolean,
                brokerId: number
            } = _.find(me.removedBrokers,
                function(obj) {
                    return obj.brokerId == brokerId;
                });
            if (brokerFromRemoved != undefined) {
                // reinsert in companybrokers
                brokerFromRemoved.toDelete = false;
                me.options.companybrokers.push(brokerFromRemoved);
                //remove from possiblebrokers
                me.options.possiblebrokers = _.without(me.options.possiblebrokers,
                    _.find(me.options.possiblebrokers,
                        function(obj) {
                            return obj["id"] == brokerId;
                        }));
            } else {
                me.isInitialized.initialized = false;

                var brokerDetailPromise = me.getBroker(brokerId);

                $q.all([brokerDetailPromise])
                    .then(function (result) {
                        var broker = result[0];
                        me.options.companybrokers.push(broker);

                        var index = _.findIndex(me.options.possiblebrokers, function (obj: { id: number }) { return obj.id === brokerId });
                        me.options.possiblebrokers.splice(index, 1);
                        me.isInitialized.initialized = true;
                    });
            }
        };

        me.removeSelectedBrokers = function () {
            // get brokers to remove
            var toRemove = _.filter(me.options.companybrokers,
                function (obj: any
                ) {
                    return obj.toDelete == true;
                });
            // add to list of removal
            if (_.findWhere(me.removedBrokers, toRemove) == null) {
                _.each(toRemove,
                    function(value) {
                        me.removedBrokers.push(value);
                    });
            }
            // update companybrokers
            me.options.companybrokers = _.difference(me.options.companybrokers, toRemove);
            // add to possiblebrokers
            _.each(toRemove,
                function (value) {
                    var newPossible = {
                        id: null,
                        value: null
                    };
                    newPossible.id = value.brokerId;
                    newPossible.value = value.brokerName;
                    me.options.possiblebrokers.push(newPossible);
                });
        };

        var getData = function() {
            var deferredValue = $q.defer();
            var securitiesPromise = initializeSecurities();
            var companyPromise = initializeCompany();
            var optionsPromise = initializeOptions();

            $q.all([securitiesPromise, companyPromise, optionsPromise])
                .then(function () {
                    me.selectedBroker = getSelectedBroker();
                    me.isInitialized.initialized = true;
                    deferredValue.resolve();
                });
            return deferredValue.promise;
        };

        me.initializeData = function() {
            if (me.isInitialized.initialized === true)
                return true;

            me.companyId = profileState.storage.companyId;
            return me.companyId === 0 ? true : getData();
        };

        me.testFtp = function () {
            me.ftp.testing = true;

            var testPromise = me.testFtpConnection();
            $q.all([testPromise])
                .then(function (response) {
                    response = response[0];
                    me.ftp.message = response.messages[0];
                    me.ftp.testing = false;
                    if (response.successful) {
                        me.ftp.success = true;
                        me.ftp.fail = false;
                    } else {
                        me.ftp.success = false;
                        me.ftp.fail = true;
                    }
                });
        };

        me.changeSelectedBroker = function () {
            me.selectedBroker = getSelectedBroker();
            //change the object to return a bool value.
            if (me.selectedBroker.limitPriceChange != null) {
                if (Object.values(me.selectedBroker.limitPriceChange)[0] === "Limit Price Change") {
                    me.fixLimitOrderChangesSupported = JSON.parse(Object.keys(me.selectedBroker.limitPriceChange)[0]);
                }
            }
        };


        function getSelectedBroker() {
            return $.grep(me.options.companybrokers, function (e: { brokerId: number }) { return e.brokerId == me.company.brokerId; })[0];
        }

        me.updateDefaultBrokerSelection = function(brokerId, value, attributeToChange) {
            if (!value) return;
            _.each(me.options.companybrokers,
                function (broker) {
                    if (broker[brokerId] != brokerId) {
                        broker[attributeToChange] = false;
                    }
                });
        };

        function clearOptions() {
            me.options = {
                dateformats : [],
                transferagents: [],
                states : [],
                statesofincorporation : [],
                countriesofincorporation : [],
                currencies : [],
                fmvbasis : [],
                priceDays : [],
                exchangeclosedrules : [],
                fixtickers : [],
                participanttaxlocations : [],
                companybrokers: [],
                possiblebrokers: [],
                reportParametersOnCsv: [],
                possibleMinPriceIncrement: []
            }
        }

        interface options {
            dateformats: [],
            transferagents: [],
            states: [],
            statesofincorporation: [],
            countriesofincorporation: [],
            currencies: [],
            fmvbasis: [],
            priceDays: [],
            exchangeclosedrules: [],
            fixtickers: [],
            participanttaxlocations: [],
            companybrokers: [],
            possiblebrokers: [],
            reportParametersOnCsv: [],
            possibleMinPriceIncrement: []
        }
    }
})();
