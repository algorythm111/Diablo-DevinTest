class LookupSvc {
    lookupValueId = 0;
    lookupDetail = {} as any;
    lookupOptions = {} as any;

    exchangeRateDetail = { state: 'new', exchangeRateDate: null, displayAsOf: '', data: [] };

    //set validation context
    validationContext = {
        lookupDetailForm: true,
        isValid: () => this.validationContext.lookupDetailForm,
    };

    // Injection notation needed for proper minification
    static readonly $inject = [
        "utilitiesMainSvc",
        "lookupGatewaySvc",
        "gatewaySvc",
        "$q",
    ];

    constructor(
        public readonly utilitiesMainService,
        private readonly lookupGatewaySvc: LookupGatewaySvc,
        private readonly gatewaySvc: GatewayService,
        private readonly $q: ng.IQService,
    ) {

    }

    get isNewLookup() {
        if (isNaN(this.lookupValueId)) {
            return true;
        } else if (this.lookupValueId > 0) {
            return false;
        }
        return true;
    }

    //get lookup detail list
    getlookupCategories = () => {
        const promise = this.lookupGatewaySvc.getlookupCategories();
        return promise;
    };

    getlookupListByCategoryId = (lookupCategoryId) => {
        const promise = this.lookupGatewaySvc.getlookupListByCategoryId(lookupCategoryId);
        return promise;
    };

    getSecurityDetail = (lookupValueId) => {
        const promise = this.lookupGatewaySvc.getLookupByCategoryId(lookupValueId);
        return promise;
    };

    //get user account options
    getOptions = () => {
        const getOptionsPromise = this.lookupGatewaySvc.getOptions();
        return getOptionsPromise;
    };

    saveLookupChanges = (lookup) => {
        const createPromise = this.lookupGatewaySvc.saveLookupChanges(lookup);
        return createPromise;
    };

    saveAllLookupChanges = (lookup) => {
        const createPromise = this.lookupGatewaySvc.saveAllLookupChanges(lookup);
        return createPromise;
    };

    deleteLookupValues = (lookupCatId: number, lookupValueIds: number[]) => {
        return this.lookupGatewaySvc.deleteLookupValues(lookupCatId, lookupValueIds);
    };

    deleteAllLookupChanges = (lookupId) => {
        const deletePromise = this.lookupGatewaySvc.deleteAllLookupChanges(lookupId);
        return deletePromise;
    };

    getExchangeRates = () => {
        const promise = this.lookupGatewaySvc.getExchangeRatesPromise();
        return promise;
    };

    getExchangeRateDetail = (date) => {
        const exchangeRateDetailPromise = this.lookupGatewaySvc.getExchangeRateDetailsPromise(date);
        return exchangeRateDetailPromise;
    };

    private initializeLookupDetail = () => {
        this.getSecurityDetail(this.lookupValueId).then((result) => {
            this.lookupDetail = result.data;
            this.lookupDetail.categorySelection = result.data.id;
        });
    };

    private initializeExchangeRateDetail = () => {
        const date = new Date(this.exchangeRateDetail.exchangeRateDate).getTime();
        const promise = this.getExchangeRateDetail(date);
        promise.then(function (result) {
            if (result.data.length > 0) {
                this.exchangeRateDetail.data = result.data[0].exchangeRates;
                this.exchangeRateDetail.displayAsOf = result.data[0].displayAsOf;
            }
        });
        return promise;
    };

    //get user account options
    getExchangeRateOptions = () => {
        const getExchangeRateOptionsPromise = this.lookupGatewaySvc.getExchangeRateOptions();
        return getExchangeRateOptionsPromise;
    };

    saveExchangeRateChanges = (dto) => {
        const createPromise = this.lookupGatewaySvc.saveExchangeRateChanges(dto);
        return createPromise;
    };

    private initializeLookupOptions = () => {
        return this.getOptions().then((result) => {
            this.lookupOptions.categories = this.gatewaySvc.propToArray(result.categories);
            this.lookupOptions.countries = this.gatewaySvc.propToArray(result.countries);
            this.lookupOptions.countryCurrenyCountries = this.gatewaySvc.propToArray(result.countryCurrenyCountries);
            this.lookupOptions.states = this.gatewaySvc.propToArray(result.lookupState.states);
            this.lookupOptions.stateCountries = this.gatewaySvc.propToArray(result.lookupState.countries);
            this.lookupOptions.districtStateCountries = this.gatewaySvc.propToArray(result.districtStateCountries);
            this.lookupOptions.stockExchanges = this.gatewaySvc.propToArray(result.stockExchanges);
        });
    };

    private initializeExchangeRateOptions = () => {
        const promise = this.getExchangeRateOptions();
        promise.then((result) => {
            const options = this.gatewaySvc.propToArray(result.countryCurrencies);

            if (options.length > 0) {
                options.forEach((option) => {

                    const dates = this.getWeekdays(this.exchangeRateDetail.exchangeRateDate);

                    const data = {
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

                    this.exchangeRateDetail.data.push(data);
                });
            }

        });
        return promise;
    }

    // synchronizer that will wait for all async promises to resolve
    private initializeDataInternal = () => {
        this.utilitiesMainService.isInitialized.initialized = false;
        return this.$q.all([this.initializeLookupDetail(), this.initializeLookupOptions()]).then((result) => {
            if (this.lookupDetail.categorySelection === 1) {
                this.lookupOptions.stateCountries.every(function (stateCountry) {
                    if (stateCountry) {
                        const stateCountryId = Number(stateCountry.id);
                        if (stateCountryId === this.lookupDetail.parentLookupValueId) {
                            this.lookupDetail.stateCountrySelection = stateCountry;
                            return false;
                        }
                    }
                    return true;
                });
            }

            if (this.lookupDetail.categorySelection === 22) {
                this.lookupOptions.districtStateCountries.every(function (stateCountry) {
                    if (stateCountry) {
                        const stateCountryId = Number(stateCountry.id);
                        if (stateCountryId === this.lookupDetail.parentLookupValueId) {
                            this.lookupDetail.districtSelection = stateCountry;
                            return false;
                        }
                    }
                    return true;
                });
            }

            if (this.lookupDetail.categorySelection === 21) {
                if (this.lookupDetail.lookupValueId > 0 && this.lookupDetail.description) {
                    this.lookupDetail.countryCurrency = {};
                    let desc = this.lookupDetail.description.split('|');
                    this.lookupDetail.countryCurrency.symbol = desc[0]
                    this.lookupDetail.countryCurrency.abbreviation = desc[1];
                    this.lookupDetail.countryCurrency.name = desc[2];
                    this.lookupDetail.countryCurrency.countryDescription = this.lookupDetail.countryDescription;
                }
                this.lookupOptions.countryCurrenyCountries.every(function (country) {
                    if (country) {
                        if (country.id === this.lookupDetail.value.toLowerCase()) {
                            this.lookupDetail.countryCurrenySelection = country;

                            const countryCurrency = this.lookupDetail.description.split("|");

                            if (countryCurrency.length === 3) {
                                this.lookupDetail.countryCurrency = {};
                                this.lookupDetail.countryCurrency.symbol = countryCurrency[0];
                                this.lookupDetail.countryCurrency.abbreviation = countryCurrency[1];
                                this.lookupDetail.countryCurrency.name = countryCurrency[2];
                            }
                            return false;
                        }
                    }
                    return true;
                });
            }
            return result;
        }).finally(() => {
            this.utilitiesMainService.isInitialized.initialized = true;
        });
    };

    private initializeExchangeRateData = () => {
        const promise = this.initializeExchangeRateDetail();
        return promise;
    };


    private loadExchangeRateDefaults = () => {
        this.utilitiesMainService.isInitialized.initialized = false;
        const dt = this.exchangeRateDetail.exchangeRateDate;
        this.exchangeRateDetail = { state: 'new', exchangeRateDate: dt, displayAsOf: '', data: [] };
        const optionsPromise = this.initializeExchangeRateOptions();
        optionsPromise.then(function () {
            this.utilitiesMainService.isInitialized.initialized = true;
        });
        return optionsPromise;
    };


    initializeData = (lookupValueId: number, lookupCategoryId?: number) => {
        this.lookupValueId = lookupValueId;
        this.lookupDetail = { categorySelection: lookupCategoryId ?? '' };
        if (lookupValueId === 0) {
            return this.loadDefaults();
        } else {
            return this.initializeDataInternal();
        }
    };

    initializeExchangeRatesData = (state, date) => {
        this.exchangeRateDetail.state = state;
        this.exchangeRateDetail.exchangeRateDate = date;
        if (this.exchangeRateDetail.state === 'new') {
            if (this.exchangeRateDetail.exchangeRateDate !== null) {
                return this.loadExchangeRateDefaults();
            }
        } else {
            return this.initializeExchangeRateData();
        }
    }

    //load options
    loadDefaults = () => {
        this.utilitiesMainService.isInitialized.initialized = false;
        return this.initializeLookupOptions().then(() => {
            this.utilitiesMainService.isInitialized.initialized = true;
        });
    };

    getWeekdays = (d) => {
        const dates = [];
        const dt = new Date(d);
        let i = 0;
        while (i <= 6) {
            const diff = dt.getDate() - dt.getDay() + i;
            dates.push(new Date(dt.setDate(diff)));
            ++i;
        };
        return dates;
    };

};

angular.module("settings.util").service("lookupSvc", LookupSvc);
