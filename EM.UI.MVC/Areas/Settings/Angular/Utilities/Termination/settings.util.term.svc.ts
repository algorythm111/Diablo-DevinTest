class SettingsUtilTermService {

    private readonly options = {
        awardTypes: ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"/*, "PIU"*/],
        plans: [],
        terminationReasons: [],
        userCodes: [],
        grantCodes: [],
        countries: [],
        terminationActions: [
            { id: 'A', value: 'Accelerate Options and Awards' }, // A: Accelerate.
            { id: 'C', value: 'Cancel Unvested and Vested Unreleased (as of Effective Date)' }, // C: Cancel.
            { id: 'F', value: 'Cancel Unvested' }, // F: Forfeit.
            { id: '7', value: 'Prorate Unvested and Cancel Balance' }, // 7: Prorate. (Distinguish from P: Prorate with Continue Vest)
            { id: 'V', value: 'Do Nothing' }, // V: Continue Vest.
        ],
        criterias: [
            { key: 'quantityOutstandingVested', value: 'Quantity Outstanding Vested', type: 'number' },
            { key: 'grantDate', value: 'Grant Date', type: 'dateRange' },
            { key: 'lastVestDate', value: 'Last Vest Date', type: 'dateRange' },
            { key: 'terminationDate', value: 'Termination Date', type: 'dateRange' },
            { key: 'hireDate', value: 'Hire Date', type: 'dateRange' },
            { key: 'birthDate', value: 'Birth Date', type: 'dateRange' },
            { key: 'customParticipantField', value: 'Participant Attribute', type: 'participant' },
            { key: 'customGrantField', value: 'Grant Attribute', type: 'grant' },
            { key: 'countryOfResidence', value: 'Country of Residence', type: 'country' },
            { key: 'performanceStartDate', value: 'Performance Start Date', type: 'dateRange' },
            { key: 'performanceEndDate', value: 'Performance End Date', type: 'dateRange' },
            { key: 'sharesGranted', value: 'Shares Granted', type: 'number' },
            { key: 'dateDifferential', value: 'Date Differential', type: 'dateDiff', qttOptions: [{ id: 'days', value: 'Days' }, { id: 'months', value: 'Months' }, { id: 'years', value: 'Years' }] },
        ],
        dateFields: [
            { id: 'grantDate', value: 'Grant Date' },
            { id: 'lastVestDate', value: 'Last Vest Date' },
            { id: 'terminationDate', value: 'Termination Date' },
            { id: 'hireDate', value: 'Hire Date' },
            { id: 'birthDate', value: 'Birth Date' },
            { id: 'performanceStartDate', value: 'Performance Start Date' },
            { id: 'performanceEndDate', value: 'Performance End Date' }
        ],
    };

    public static readonly $inject = [
        "$http",
        "$localStorage",
    ];

    constructor(
        private readonly $http: ng.IHttpService,
        private readonly $localStorage: LocalStorageService,
    ) {

    }

    getOptions = (): Promise<ITerminationRuleOptions> => {
        if (this.$localStorage.userProfileLocal.showPIU && this.options.awardTypes.indexOf('PIU') === -1) {
            this.options.awardTypes.push("PIU");
        }
        return Promise.resolve(this.options);
    };

    getTerminaionRuleOptions = () => {
        return this.$http.get<ITerminationRuleDetailsOptions>('/em/api/termination/rules/options').then(x => x.data);
    };

    getTerminationRulesList = () => {
        return this.$http.get<DataResponse<ITerminationRule[]>>('/em/api/termination/rules').then(x => x.data);
    };

    getTerminationRule = (ruleId: number) => {
        return this.$http.get<ITerminationRule>(`/em/api/termination/rules/${ruleId}`).then(x => x.data);
    };

    deleteTerminationRule = (ruleId: number | string, qualificationId: number | string = 0) => {
        const params = [ruleId, qualificationId].filter(Boolean).join('/');
        return this.$http.delete<ISaveResult>(`/em/api/termination/rules/${params}`).then(x => x.data);
    };

    persistTerminationRule = (rule: ITerminationRule) => {
        return rule.id
            ? this.updateTerminationRule(rule)
            : this.createTerminationRule(rule);
    };

    private createTerminationRule = (rule: ITerminationRule) => {
        return this.$http.post<ISaveResult>('/em/api/termination/rules', rule).then(x => x.data);
    };

    private updateTerminationRule = (rule: ITerminationRule) => {
        return this.$http.put<ISaveResult>(`/em/api/termination/rules/${rule.id}`, rule).then(x => x.data);
    };
}

angular.module("settings.util").service("settingsUtilTermService", SettingsUtilTermService);
