class CompanySvc {
    public companyId = 0;
    public company = {} as Company;
    public security = {} as any;
    public securities = [];
    public fixLimitOrderChangesSupported = false;
    public isInitialized = { initialized: false };
    public selectedBroker = {} as any;
    public removedBrokers = [];
    public previousCarryForwardResidual: boolean;
    public previousdeuPrecision = 0;
    public enableDividendProcessingNextgen = this.$localStorage.userProfileLocal.dividendProcessingNextgenEnabled;

    public options = {
        useBankingForIncremental: [
            { id: true, value: "Banking Processing Date" },
            { id: false, value: "Vesting Processing Date" }
        ],
        reportParametersOnCsv: {
            "None": "None",
            "Top": "Include on Top",
            "Bottom": "Include on Bottom"
        },
        exchangeRateBasis: {
            Close: "Closing Rate",
            Average: "Average Rate",
            High: "High Rate",
            Low: "Low Rate",
            Special: "Special Rate",
        }
    } as unknown as CompanyOptions;

    public exerciseAgreementTypes = {
        "Plan": "Plan",
        "Grant Package Code": "Grant Package Code"
    }

    public ftp = {
        testing: false,
        success: false,
        fail: false,
        message: ""
    };

    public validationContext = {
        activeForm: "General", //default form
        persistTabErrors: false,
        generalForm: true,
        brokerForm: true,
        configpptPortalForm: true,
        isValid: () => this.validationContext.generalForm
            && this.validationContext.brokerForm
            && this.validationContext.configpptPortalForm,
    };

    private fLimitOrderChangesSupported = {} as any;

    static readonly $inject = [
        "companyGatewaySvc",
        "gatewaySvc",
        "$localStorage",
        "$q",
        "profileState",
        "roleEnum"
    ];

    constructor(
        private readonly companyGatewaySvc: CompanyGatewaySvc,
        private readonly gatewaySvc: GatewayService,
        private readonly $localStorage: LocalStorageService,
        private readonly $q: ng.IQService,
        private readonly profileState: ProfileState,
        private readonly roleEnum: RoleEnum
    ) {

    }

    public getCompanyDetails() {
        const getCompanyDetail = this.companyGatewaySvc.getCompanyDetail(this.companyId);
        return getCompanyDetail;
    }

    public getOptions(): IPromise<CompanyOptionsDTO> {
        const getOptions = this.companyGatewaySvc.getOptions(this.companyId);
        return getOptions;
    }

    public getSecurities() {
        const getSecurities = this.companyGatewaySvc.getSecurities();
        return getSecurities;
    }

    public getBroker(brokerId) {
        const getBrokerDetails = this.companyGatewaySvc.getBrokerDetails(brokerId);
        return getBrokerDetails;
    }

    public updateCompany(company: Company) {
        if (this.security != undefined) {
            company.participantPortalConfiguration.participantPortalSettings.marketPriceSecurityId = this.security.id;
        }
        if (this.isNewAdvisorRole()) {
            if (this.fixLimitOrderChangesSupported != undefined) {
                this.fLimitOrderChangesSupported = {} as any;
                this.fLimitOrderChangesSupported[this.fixLimitOrderChangesSupported as any] = "Limit Price Change";
                company.companybrokers[0].limitPriceChange = this.fLimitOrderChangesSupported;
            }
        }
        const updatePromise = this.companyGatewaySvc.updateCompany(company);
        return updatePromise;
    }

    public testFtpConnection() {
        const testFtpPromise = this.companyGatewaySvc.testFtpConnection(this.company.ftpProfile);
        return testFtpPromise;
    }

    public uploadLogo(image) {
        const uploadImagePromise = this.companyGatewaySvc.uploadLogo(image, this.companyId);
        return uploadImagePromise;
    }

    public deleteLogo() {
        const deletePromise = this.companyGatewaySvc.deleteLogo(this.companyId);
        return deletePromise;
    }

    private initializeCompany() {
        const getCompanyPromise = this.getCompanyDetails();
        getCompanyPromise.then((result) => {
            this.company = result;
            if (this.company.ftpProfile.expirationDate != null) {
                this.company.ftpProfile.expirationDate = this.company.ftpProfile.expirationDate.split(' ')[0];
            } else {
                this.company.ftpProfile.expirationDate = null;
            }
            this.company.participantPortalConfiguration.dashboardSettings.activityStartDate = new Date(this.company.participantPortalConfiguration.dashboardSettings.activityStartDate);
            this.company.participantPortalConfiguration.tabsSettings.transactionsStartDate = new Date(this.company.participantPortalConfiguration.tabsSettings.transactionsStartDate);
            this.security.id = this.company.participantPortalConfiguration.participantPortalSettings.marketPriceSecurityId;

            if (this.company.participantPortalConfiguration.companyLogo !== '') {
                this.company.participantPortalConfiguration.companyLogoName = this.companyId + ".png";
                this.company.participantPortalConfiguration
                    .companyLogoImg = "data:image/png;base64," + this.company.participantPortalConfiguration.companyLogo;
            }
            //ppc labels hack as it comes as a string from the DB
            if (this.company.participantPortalConfiguration.participantPortalLabels != null) {
                this.company.participantPortalConfiguration.participantPortalLabels = JSON.parse(this.company.participantPortalConfiguration.participantPortalLabels);
            }            
            this.previousCarryForwardResidual = this.company.enableResidualCarryForward;
            this.previousdeuPrecision = this.company.deuPrecision;
        });

        return getCompanyPromise;
    }

    private initializeOptions() {
        const optionsPromise = this.getOptions();
        optionsPromise.then((result) => {
            this.options.dateformats = this.gatewaySvc.propToArray(result.dateFormats);
            this.options.transferagents = this.gatewaySvc.propToArray(result.transferAgents);
            this.options.states = this.gatewaySvc.propToArray(result.states);
            this.options.statesofincorporation = this.gatewaySvc.propToArray(result.statesOfIncorporation);
            this.options.countriesofincorporation = this.gatewaySvc.propToArray(result.countriesOfIncorporation);
            this.options.currencies = this.gatewaySvc.propToArray(result.currencies);
            this.options.currencySymbols = result.currencySymbols;
            this.options.currencySymbolsInUse = result.currencySymbolsInUse;
            this.options.multiCurrencyMessage = result.multiCurrencyMessage;
            this.options.fmvbasis = this.gatewaySvc.propToArray(result.fmvBasis);
            this.options.pricedays = this.gatewaySvc.propToArray(result.priceDays);
            this.options.exchangeclosedrules = this.gatewaySvc.propToArray(result.exchangeClosedRules);
            this.options.fixtickers = this.gatewaySvc.propToArray(result.fixTickers);
            this.options.participanttaxlocations = this.gatewaySvc.propToArray(result.participantTaxLocations);
            this.options.exerciserule = this.gatewaySvc.propToArray(result.exerciseRule);
            this.options.possiblebrokers = this.gatewaySvc.propToArray(result.possibleBrokers);
            this.options.companybrokers = result.companyBrokers;
            this.options.hasSeedCapital = result.hasSeedCapital;
            this.options.possibleMinPriceIncrement = this.gatewaySvc.propToArray(result.possibleMinPriceIncrement);
            this.options.stcBufferAmountValues = result.stcBufferAmountValues;
            this.options.exchangeCurrencies = result.exchangeCurrencies;

            this.options.exchangeCurrencies.forEach(x => x.displayName = this.getCurrencyDisplayName(x));
        });

        return optionsPromise;
    }

    private getCurrencyDisplayName(x: CurrencyInfo) {
        let displayName = x.isoSymbol;
        if (x.symbol) displayName += ` (${x.symbol})`;
        if (x.englishName) displayName += ` - ${x.englishName}`;
        return displayName;
    }

    private initializeSecurities() {
        const securitiesPromise = this.getSecurities();
        securitiesPromise.then((result) => {
            this.securities = result.data;
        });

        return securitiesPromise;
    }

    public getBrokerDetails(brokerId, brokerSettings) {
        // check if broker information is available in me.companySvc.options.possiblebrokers, if not, getBrokerDetails
        const brokerFromRemoved = _.find(this.removedBrokers,
            (obj: any) => {
                return obj.brokerId == brokerId;
            });
        if (brokerFromRemoved != undefined) {
            // reinsert in companybrokers
            brokerFromRemoved.toDelete = false;
            this.options.companybrokers.push(brokerFromRemoved);
            //remove from possiblebrokers
            this.options.possiblebrokers = _.without(this.options.possiblebrokers,
                _.find(this.options.possiblebrokers,
                    (obj: any) => {
                        return obj.id == brokerId;
                    }));     
        } else {
            this.isInitialized.initialized = false;

            const brokerDetailPromise = this.getBroker(brokerId);

            this.$q.all([brokerDetailPromise])
                .then((result) => {
                    const broker = result[0];
                    this.options.companybrokers.push(broker);

                    const index = _.findIndex(this.options.possiblebrokers, (obj: any) => { return obj.id === brokerId });
                    this.options.possiblebrokers.splice(index, 1);
                    this.isInitialized.initialized = true;
                });
        }
    }

    public removeSelectedBrokers() {
        // get brokers to remove
        const toRemove = _.filter(this.options.companybrokers,
            (obj: any) => {
                return obj.toDelete == true;
            });
        // add to list of removal
        if (_.findWhere(this.removedBrokers, toRemove) == null) {
            _.each(toRemove,
                (value) => {
                    this.removedBrokers.push(value);
                });
        }
        // update companybrokers
        this.options.companybrokers = _.difference(this.options.companybrokers, toRemove);
        // add to possiblebrokers
        _.each(toRemove,
            (value: any) => {
                const newPossible = {} as any;
                newPossible.id = value.brokerId;
                newPossible.value = value.brokerName;
                this.options.possiblebrokers.push(newPossible);
            });
    }

    public getData() {
        const deferredValue = this.$q.defer();
        const securitiesPromise = this.initializeSecurities();
        const companyPromise = this.initializeCompany();
        const optionsPromise = this.initializeOptions();

        this.$q.all([securitiesPromise, companyPromise, optionsPromise])
            .then(() => {
                this.company.brokerId = this.company.brokerId || this.options.companybrokers?.find(b => b?.brokerId)?.brokerId;
                this.selectedBroker = this.getSelectedBroker();
                this.isInitialized.initialized = true;
                deferredValue.resolve();
            });
        return deferredValue.promise;
    }

    public initializeData() {
        if (this.isInitialized.initialized === true)
            return true;

        this.companyId = this.profileState.storage.companyId;
        return this.companyId === 0 ? true : this.getData();
    }

    public testFtp() {
        this.ftp.testing = true;

        const testPromise = this.testFtpConnection();
        this.$q.all([testPromise])
            .then((response: any) => {
                response = response[0];
                this.ftp.message = response.messages[0];
                this.ftp.testing = false;
                if (response.successful) {
                    this.ftp.success = true;
                    this.ftp.fail = false;
                } else {
                    this.ftp.success = false;
                    this.ftp.fail = true;
                }
            });
    }

    public changeSelectedBroker() {
        this.selectedBroker = this.getSelectedBroker();
        //change the object to return a bool value.
        if (this.selectedBroker.limitPriceChange != null) {
            if (Object.values(this.selectedBroker.limitPriceChange)[0] === "Limit Price Change") {
                this.fixLimitOrderChangesSupported = JSON.parse(Object.keys(this.selectedBroker.limitPriceChange)[0]);
            }
        }
    }

    private getSelectedBroker() {
        return $.grep(this.options.companybrokers, (e: any) => { return e.brokerId == this.company.brokerId; })[0];
    }

    public updateDefaultBrokerSelection(brokerId, value, attributeToChange) {
        if (!value) return;
        _.each(this.options.companybrokers,
            (broker: any) => {
                if (broker.brokerId != brokerId) {
                    broker[attributeToChange] = false;
                }
            });
    }

    public isNewAdvisorRole() {
        return this.$localStorage.userProfileLocal.roleId === this.roleEnum.NewAdvisor;
    }
}

(() => {
    angular.module("settings.company").service("companySvc", CompanySvc);
})();
