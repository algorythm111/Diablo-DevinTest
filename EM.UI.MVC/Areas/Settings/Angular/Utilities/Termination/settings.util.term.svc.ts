class SettingsUtilTermService {


    public static readonly $inject = [
        "$http",
    ];

    constructor(
        private readonly $http: ng.IHttpService,
    ) {

    }

    getTerminaionRuleOptions = () => {
        return this.$http.get<ITerminationRuleOptions>('/em/api/termination/rules/options').then(x => x.data);
    };

    getTerminationRulesList = () => {
        return this.$http.get<DataResponse<ITerminationRule>>('/em/api/termination/rules').then(x => x.data);
    };

    getTerminationRule = (ruleId: number) => {
        return this.$http.get<ITerminationRule>(`/em/api/termination/rules/${ruleId}`).then(x => x.data);
    };

    deleteTerminationRule = (ruleId: number) => {
        return this.$http.delete<ISaveResult>(`/em/api/termination/rules/${ruleId}`).then(x => x.data);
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

    getProrationSettings = (termRuleId: number) => {
        return this.$http.get<ProrationSettings>(`/em/api/termination/proration/${termRuleId}`)
            .then(x => x.data);
    };

    persistProrationSettings = (prorationSettings: ProrationSettings) => {
        return prorationSettings.id
            ? this.updateProrationSettings(prorationSettings)
            : this.createProrationSettings(prorationSettings);
    };

    private createProrationSettings = (prorationSettings: ProrationSettings) => {
        return this.$http.post<ISaveResult>('/em/api/termination/proration', prorationSettings)
            .then(x => x.data);
    };

    private updateProrationSettings = (prorationSettings: ProrationSettings) => {
        return this.$http.put<ISaveResult>(`/em/api/termination/proration/${prorationSettings.id}`, prorationSettings)
            .then(x => x.data);
    };
}

angular.module("settings.util").service("settingsUtilTermService", SettingsUtilTermService);
