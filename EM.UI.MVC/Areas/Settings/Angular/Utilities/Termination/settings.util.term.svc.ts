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
}

angular.module("settings.util").service("settingsUtilTermService", SettingsUtilTermService);
