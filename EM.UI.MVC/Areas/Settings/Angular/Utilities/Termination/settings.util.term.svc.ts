class SettingsUtilTermService {


    public static readonly $inject = [
        "$http",
    ];

    constructor(
        private readonly $http: ng.IHttpService,
    ) {

    }

    getTerminaionRuleOptions = () => {
        return this.$http.get<ITerminationRuleDetailsOptions>('/em/api/termination/rules/options').then(x => x.data);
    };

    getTerminationRulesList = () => {
        return this.$http.get<DataResponse<ITerminationRule[]>>('/em/api/termination/rules').then(x => x.data);
    };

    getTerminationRule = (ruleId: number) => {
        return this.$http.get<ITerminationRule>(`/em/api/termination/rules/${ruleId}`).then(x => x.data);
    };

    getOptions = (): Promise<ITerminationRuleOptions> => {
        return Promise.resolve({
            awardTypes: ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"/*, "PIU"*/],
            plans: [],
            terminationReasons: [],
            userCodes: [],
            grantCodes: [],
            countries: [],
            terminationActions: [
                { id: 'A', value: 'Accelerate Options and Awards' }, // A: Accelerate.
                { id: 'C', value: 'Cancel Unvested and Vested Unreleased (as of Effective Date)' }, // C: Cancel.
                { id: 'F', value: 'Cancel Unvested (as of Effective Date)' }, // F: Forfeit.
                { id: '5', value: 'Holding Period Date (as of Effective Date)' }, // won't do.
                { id: '6', value: 'ISO/CSOP Disqualification Date (as of Effective Date)' }, // won't do.
                { id: '7', value: 'Prorate Unvested and Cancel Balance' }, // 7: Prorate. (Distinguish from P: Prorate with Continue Vest)
                { id: 'L', value: 'Set Applied Status' }, // Flip termination reason, won't do per Sam.
                { id: '9', value: 'Set Grant Expiry Date (Offset from Status Event Date)' }, // TODO: remove, 2nd action always.
                { id: '0', value: 'Status Event Description' }, // won't do.
                { id: 'V', value: 'Do Nothing' }, // V: Continue Vest.
            ],
            criterias: [
                { id: 1, key: 'participantsAge', value: 'Participant Age', type: 'qttRange', qttOptions: [{ id: 'years', value: 'Years' }] },
                { id: 2, key: 'timeOfService', value: 'Time of Service', type: 'qttRange', qttOptions: [{ id: 'years', value: 'Years' }, { id: 'months', value: 'Months' }, { id: 'days', value: 'Days' }] },
                { id: 3, key: 'quantityOutstandingVested', value: 'Quantity Outstanding Vested', type: 'number' },
                { id: 4, key: 'grantDate', value: 'Grant Date', type: 'dateRange' },
                { id: 5, key: 'lastVestDate', value: 'Last Vest Date', type: 'dateRange' },
                { id: 6, key: 'terminationDate', value: 'Termination Date', type: 'dateRange' },
                { id: 7, key: 'hireDate', value: 'Hire Date', type: 'dateRange' },
                { id: 8, key: 'birthDate', value: 'Birth Date', type: 'dateRange' },
                { id: 11, key: 'customParticipantField', value: 'Participant Attribute', type: 'participant' },
                { id: 12, key: 'customGrantField', value: 'Grant Attribute', type: 'grant' },
                { id: 13, key: 'countryOfResidence', value: 'Country of Residence', type: 'country' },
                { id: 15, key: 'performanceStartDate', value: 'Performance Start Date', type: 'dateRange' },
                { id: 16, key: 'performanceEndDate', value: 'Performance End Date', type: 'dateRange' },
                { id: 14, key: 'sharesGranted', value: 'Shares Granted', type: 'number' },
                {
                    id: 99, key: 'dateDifferential', value: 'Date Differential', type: 'dateDiff', qttOptions: [
                        { id: 'years', value: 'Years' },
                        { id: 'months', value: 'Months' },
                        { id: 'days', value: 'Days' }
                    ]
                },
            ],
            dateFields: [
                { id: 'grantDate', value: 'Grant Date' },
                { id: 'lastVestDate', value: 'Last Vest Date' },
                { id: 'terminationDate', value: 'Termination Date' },
                { id: 'hireDate', value: 'Hire Date' },
                { id: 'birthDate', value: 'Birth Date' },
                { id: 'performanceStartDate', value: 'Performance Start Date' },
                { id: 'performanceEndDate', value: 'Performance End Date' }
            ]
        });
    }

    deleteTerminationRule = (ruleId: number|string, qualificationId: number|string = 0) => {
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
