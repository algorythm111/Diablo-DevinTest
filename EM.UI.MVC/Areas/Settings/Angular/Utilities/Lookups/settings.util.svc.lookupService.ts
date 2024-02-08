(function () {
    angular.module("settings.util")
        .service("lookupSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["utilitiesMainSvc", "lookupGatewaySvc", "gatewaySvc", "$q"];

    function svcFn(utilitiesMainSvc, lookupGatewaySvc, gatewaySvc, $q) {
        var me = this;

        me.utilitiesMainService = utilitiesMainSvc;

        me.lookupValueId = 0;
        me.lookupDetail = {};
        me.lookupOptions = {};
        me.isNewLookup = false;

        me.exchangeRateDetail = { state: 'new', exchangeRateDate: null, displayAsOf: '', data: [] };

        //set validation context
        me.validationContext = {};
        me.validationContext.lookupDetailForm = true;
        me.validationContext.isValid = function () {
            return me.validationContext.lookupDetailForm;
        }


        //get lookup detail list
        me.getlookupCategories = function () {
            var promise = lookupGatewaySvc.getlookupCategories();
            return promise;
        };

        me.getlookupListByCategoryId = function(lookupCategoryId) {
            var promise = lookupGatewaySvc.getlookupListByCategoryId(lookupCategoryId);
            return promise;
        }

        me.getSecurityDetail = function (lookupValueId) {
            var promise = lookupGatewaySvc.getLookupByCategoryId(lookupValueId);
            return promise;
        };

        //get user account options
        me.getOptions = function () {
            var getOptionsPromise = lookupGatewaySvc.getOptions();
            return getOptionsPromise;
        };

        me.saveLookupChanges = function (lookup) {
            var createPromise = lookupGatewaySvc.saveLookupChanges(lookup);
            return createPromise;
        };

        me.saveAllLookupChanges = function (lookup) {
            var createPromise = lookupGatewaySvc.saveAllLookupChanges(lookup);
            return createPromise;
        };

        me.lookupsValidation = function (lookupIds) {
            var lookupsValidationPromise = lookupGatewaySvc.lookupsValidation(lookupIds);
            return lookupsValidationPromise;
        }

        me.deleteLookupChanges = function (lookupValueId) {
            var deletePromise = lookupGatewaySvc.deleteLookupChanges(lookupValueId);
            return deletePromise;
        };

        me.deleteAllLookupChanges = function (lookupId) {
            var deletePromise = lookupGatewaySvc.deleteAllLookupChanges(lookupId);
            return deletePromise;
        };

        me.getExchangeRates = function () {
            var promise = lookupGatewaySvc.getExchangeRatesPromise();
            return promise;
        };


        me.getExchangeRateDetail = function (date) {
            var exchangeRateDetailPromise = lookupGatewaySvc.getExchangeRateDetailsPromise(date);
            return exchangeRateDetailPromise;
        };

        var initializeLookupDetail = function () {
            var promise = me.getSecurityDetail(me.lookupValueId);
            promise.then(function (result) {
                me.lookupDetail = result.data;
                me.lookupDetail.categorySelection = result.data.id;
            });
        };

        var initializeExchangeRateDetail = function () {
            var date = new Date(me.exchangeRateDetail.exchangeRateDate).getTime();
            var promise = me.getExchangeRateDetail(date);
            promise.then(function (result) {
                if (result.data.length > 0) {
                    me.exchangeRateDetail.data = result.data[0].exchangeRates;
                    me.exchangeRateDetail.displayAsOf = result.data[0].displayAsOf;
                }
            });
            return promise;
        };

        //get user account options
        me.getExchangeRateOptions = function () {
            var getExchangeRateOptionsPromise = lookupGatewaySvc.getExchangeRateOptions();
            return getExchangeRateOptionsPromise;
        };

        me.saveExchangeRateChanges = function (dto) {
            var createPromise = lookupGatewaySvc.saveExchangeRateChanges(dto);
            return createPromise;
        };

        var initializeLookupOptions = function () {
            var promise = me.getOptions();
            promise.then(function (result) {
                me.lookupOptions.categories = gatewaySvc.propToArray(result.categories);
                me.lookupOptions.countries = gatewaySvc.propToArray(result.countries);
                me.lookupOptions.countryCurrenyCountries = gatewaySvc.propToArray(result.countryCurrenyCountries);
                me.lookupOptions.states = gatewaySvc.propToArray(result.lookupState.states);
                me.lookupOptions.stateCountries = gatewaySvc.propToArray(result.lookupState.countries);
                me.lookupOptions.districtStateCountries = gatewaySvc.propToArray(result.districtStateCountries);
                me.lookupOptions.stockExchanges = gatewaySvc.propToArray(result.stockExchanges);
            });
            return promise;
        };

        var initializeExchangeRateOptions = function () {
            var promise = me.getExchangeRateOptions();
            promise.then(function (result) {
                var options = gatewaySvc.propToArray(result.countryCurrencies);

                if (options.length > 0) {
                    options.forEach(function (option) {

                        var dates = me.getWeekdays(me.exchangeRateDetail.exchangeRateDate);

                        var data = {
                            countryCode: option.id,
                            currencyDescription: option.value,
                            sunday: { asOf: dates[0], exchangeRate: null },
                            monday: { asOf: dates[1], exchangeRate: null },
                            tuesday: { asOf: dates[2], exchangeRate: null },
                            wednesday: { asOf: dates[3], exchangeRate: null },
                            thursday: { asOf: dates[4], exchangeRate: null },
                            friday: { asOf: dates[5], exchangeRate: null },
                            saturday: { asOf: dates[6], exchangeRate: null }
                        };

                        me.exchangeRateDetail.data.push(data);
                    });
                }

            });
            return promise;
        }

        // synchronizer that will wait for all async promises to resolve
        var initializeData = function () {
            me.utilitiesMainService.isInitialized.initialized = false;
            me.isNewLookup = false;
            var deferredValue = $q.defer();
            var promise1 = initializeLookupDetail();
            var promise2 = initializeLookupOptions();
            $q.all([promise1, promise2]).then(function (result) {
                deferredValue.resolve(result);
                
                if (me.lookupDetail.categorySelection === 1) {
                    me.lookupOptions.stateCountries.every(function (stateCountry) {
                        if (stateCountry) {
                            var stateCountryId = Number(stateCountry.id);
                            if (stateCountryId === me.lookupDetail.parentLookupValueId) {
                                me.lookupDetail.stateCountrySelection = stateCountry;
                                return false;
                            }
                        }
                        return true;
                    });
                }

                if (me.lookupDetail.categorySelection === 22) {
                    me.lookupOptions.districtStateCountries.every(function (stateCountry) {
                        if (stateCountry) {
                            var stateCountryId = Number(stateCountry.id);
                            if (stateCountryId === me.lookupDetail.parentLookupValueId) {
                                me.lookupDetail.districtSelection = stateCountry;
                                return false;
                            }
                        }
                        return true;
                    });
                }

                if (me.lookupDetail.categorySelection === 21) {
                    if (me.lookupDetail.lookupValueId > 0 && me.lookupDetail.description) {
                        me.lookupDetail.countryCurrency = {};
                        let desc = me.lookupDetail.description.split('|');
                        me.lookupDetail.countryCurrency.symbol = desc[0]
                        me.lookupDetail.countryCurrency.abbreviation = desc[1];
                        me.lookupDetail.countryCurrency.name = desc[2];
                        me.lookupDetail.countryCurrency.countryDescription = me.lookupDetail.countryDescription;
                    }
                    me.lookupOptions.countryCurrenyCountries.every(function (country) {
                        if (country) {
                            if (country.id === me.lookupDetail.value.toLowerCase()) {
                                me.lookupDetail.countryCurrenySelection = country;

                                var countryCurrency = me.lookupDetail.description.split("|");

                                if (countryCurrency.length === 3) {
                                    me.lookupDetail.countryCurrency = {};
                                    me.lookupDetail.countryCurrency.symbol = countryCurrency[0];
                                    me.lookupDetail.countryCurrency.abbreviation = countryCurrency[1];
                                    me.lookupDetail.countryCurrency.name = countryCurrency[2];
                                }
                                return false;
                            }
                        }
                        return true;
                    });
                }

                me.utilitiesMainService.isInitialized.initialized = true;
            });

            $q.all([promise1, promise2]).finally(function() {
                me.utilitiesMainService.isInitialized.initialized = true;
            });

            return deferredValue.promise;
        };

        var initializeExchangeRateData = function () {
            var promise = initializeExchangeRateDetail();
            return promise;
        };


        var loadExchangeRateDefaults = function () {
            me.utilitiesMainService.isInitialized.initialized = false;
            var dt = me.exchangeRateDetail.exchangeRateDate;
            me.exchangeRateDetail = { state: 'new', exchangeRateDate: dt, displayAsOf: '', data: [] };
            var optionsPromise = initializeExchangeRateOptions();
            optionsPromise.then(function () {
                me.utilitiesMainService.isInitialized.initialized = true;
            });
            return optionsPromise;
        };


        me.initializeData = function (lookupValueId) {
            me.lookupValueId = lookupValueId;
            if (lookupValueId === 0) {
                me.loadDefaults();
            } else {
                initializeData();
            }
        };

        me.initializeExchangeRatesData = function (state, date) {
            me.exchangeRateDetail.state = state;
            me.exchangeRateDetail.exchangeRateDate = date;
            if (me.exchangeRateDetail.state === 'new') {
                if (me.exchangeRateDetail.exchangeRateDate !== null) {
                    return loadExchangeRateDefaults();
                }
            } else {
                return initializeExchangeRateData();
            }
        }

        //load options
        me.loadDefaults = function () {
            me.utilitiesMainService.isInitialized.initialized = false;
            me.isNewLookup = true;
            me.lookupDetail = { categorySelection: '' };
            var optionsPromise = initializeLookupOptions();
            optionsPromise.then(function () {
                me.utilitiesMainService.isInitialized.initialized = true;
            });
        };


        me.isNewLookup = isNewLookup(me.lookupValueId);

        function isNewLookup(lookupValueId) {
            if (isNaN(lookupValueId)) {
                return true;
            } else if (lookupValueId > 0) {
                return false;
            }
            return true;
        };


        me.getWeekdays = function (d) {
            var dates = [];
            var dt = new Date(d);
            var i = 0;
            while (i <= 6) {
                var diff = dt.getDate() - dt.getDay() + i;
                dates.push(new Date(dt.setDate(diff)));
                ++i;
            };
            return dates;
        };

    };
})();