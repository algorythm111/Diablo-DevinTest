class SettingsUtilTermService {

    private readonly options: Readonly<IStaticTerminationRuleOptions> = {
        awardTypes: ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"/*, "PIU"*/],
        terminationActions: [
            { id: 'A', value: 'Accelerate Options and Awards' }, // A: Accelerate.
            { id: 'C', value: 'Cancel Unvested and Vested Unreleased (as of Effective Date)' }, // C: Cancel.
            { id: 'F', value: 'Cancel Unvested' }, // F: Forfeit.
            { id: '7', value: 'Prorate Unvested and Cancel Balance' }, // 7: Prorate. (Distinguish from P: Prorate with Continue Vest)
            { id: 'V', value: 'Do Nothing' }, // V: Continue Vest.
        ],
        periodicUnits: [
            { id: 'days', value: 'Days' },
            { id: 'months', value: 'Months' },
            { id: 'years', value: 'Years' },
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
        if (this.$localStorage.userProfileLocal.showPIU && this.options.awardTypes.indexOf('PIU') === -1) {
            this.options.awardTypes.push("PIU");
        }
    }

    getOptions = () => {
        return this.options;
    };

    getTerminaionRuleOptions = () => {
        return this.$http.get<ITerminationRuleOptions>('/em/api/termination/rules/options').then(x => x.data);
    };

    getTerminationRulesList = () => {
        return this.$http.get<DataResponse<TerminationRule[]>>('/em/api/termination/rules').then(x => x.data);
    };

    getTerminationRule = (ruleId: number) => {
        return this.$http.get<TerminationRule>(`/em/api/termination/rules/${ruleId}`).then(x => x.data);
    };

    deleteTerminationRule = (ruleId: number | string, qualificationId?: number | string) => {
        const params = [ruleId, qualificationId].filter(Boolean).join('/');
        return this.$http.delete<ISaveResult>(`/em/api/termination/rules/${params}`).then(x => x.data);
    };

    persistTerminationRule = (rule: TerminationRule) => {
        return rule.id
            ? this.updateTerminationRule(rule)
            : this.createTerminationRule(rule);
    };

    private createTerminationRule = (rule: TerminationRule) => {
        return this.$http.post<ISaveResult>('/em/api/termination/rules', rule).then(x => x.data);
    };

    private updateTerminationRule = (rule: TerminationRule) => {
        return this.$http.put<ISaveResult>(`/em/api/termination/rules/${rule.id}`, rule).then(x => x.data);
    };
}

angular.module("settings.util").service("settingsUtilTermService", SettingsUtilTermService)
    .filter("comparisonOperator", () => {
        return (input) => {
            switch (input) {
                case '<': return 'less than';
                case '<=': return 'at most';
                case '>=': return 'at least';
                case '>': return 'greater than';
                default: return input;
            };
        };
    });
