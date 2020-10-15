namespace admin.analytics {

    export class AdminAnalyticsService {

        isInitialized: { initialized: boolean } = {
            initialized: false
        }
        isLoadingGrid = { active: true };

        availablePayoutBases = [
            { value: 'Enterprise Value', type: 'EnterpriseValue' },
            { value: 'Distributable Equity', type: 'DistributableEquity' },
        ];

        availableCarveOutBases = [
            { value: 'Fixed Amount ($)', type: 'FixedAmount' },
            { value: 'Fixed Rate (%)', type: 'FixedRate' },
            { value: 'Variable Amount ($)', type: 'VariableAmount' },
            { value: 'Variable Rates (%)', type: 'VariableRates' },
        ];

        carveOutAllocation: CarveOutAllocation;
        newCarveOutAllocations: Array<{
            isSelectedToCreate: boolean;
            equityHolder: EquityHolder;
            allocationDate: Date;
            carveOut: IManagementCarveOut;
            percentAllocated: number;
            validationMessage?: string;
        }>;

        preselectedParticipants: {
            rows: EquityHolder[]
        } = {
            rows: []
        }

        carveOutOptions: {carveOuts?: IManagementCarveOut[]} = {}

        currentDisplayedRows: number;
        totalAvailableRows: number;

        get isValidNewCarveOutAllocation() {
            return true;
        }

        get isLoading() {
            return this.isInitialized.initialized
        }

        public static readonly $inject = [
            'analyticsGatewaySvc',
            'gatewaySvc',
            '$q',
            '$localStorage',
            'roleEnum',
            '$state'
        ];

        constructor(
            private analyticsGatewaySvc: AnalyticsGatewayService,
            private gatewaySvc,
            private $q: ng.IQService,
            private $localStorage: LocalStorageService,
            private roleEnum: RoleEnum,
            private $state: ng.ui.IState,
        ) { }

        // #region Outcome Scenarios
        getOutcomeScenarios(): IPromise<OutcomeScenario[]> {
            var promise = this.analyticsGatewaySvc.getOutcomeScenarios();
            return promise;
        }
        getOutcomeScenario(outcomeScenarioId: number): IPromise<{data: OutcomeScenario}> {
            var promise = this.analyticsGatewaySvc.getOutcomeScenario(outcomeScenarioId);
            return promise.then(x => {
                const exitDateVal = Date.parse(x.data && x.data.exitDate as any);
                if (!isNaN(exitDateVal)) {
                    x.data.exitDate = new Date(exitDateVal);
                }
                return x;
            });
        }
        createOutcomeScenario(model: OutcomeScenario): IPromise<util.interfaces.ISaveResult> {
            var promise = this.analyticsGatewaySvc.createOutcomeScenario(model);
            return promise;
        }
        updateOutcomeScenario(model: OutcomeScenario, scenarioId: number): IPromise<util.interfaces.ISaveResult> {
            var promise = this.analyticsGatewaySvc.updateOutcomeScenario(model, scenarioId);
            return promise;
        }
        deleteOutcomeScenario(outcomeScenarioId): IPromise<util.interfaces.ISaveResult> {
            var promise = this.analyticsGatewaySvc.deleteOutcomeScenario(outcomeScenarioId);
            return promise;
        }
        // #endregion

        // #region Management Carve-Out

        getCarveOuts() {
            var promise = this.analyticsGatewaySvc.getCarveOuts();
            return promise;
        }

        getCarveOut(id) {
            var promise = this.analyticsGatewaySvc.getCarveOut(id);
            return promise;
        }

        createCarveOut(model) {
            var promise = this.analyticsGatewaySvc.createCarveOut(model);
            return promise;
        }

        deleteCarveOut(carveOutId) {
            var promise = this.analyticsGatewaySvc.deleteCarveOut(carveOutId);
            return promise;
        }
        // #endregion

        // #region  Carve-Out Allocation
        validateAndCreateCarveOutAllocation() {}

        getCarveOutAllocations() {
            var promise = this.analyticsGatewaySvc.getCarveOutAllocations();
            return promise;
        }

        getParticipants(pageSize: number, pageNum: number, asOfDate: Date, filters: any) {
            var promise = this.analyticsGatewaySvc.getParticipants(pageSize, pageNum, asOfDate, filters);
            return promise;
        }

        initNewCarveOutAllocation() {
            this.carveOutAllocation = {};
        }

        initCarveOutOptions(): ng.IPromise<void> {
            if (this.carveOutOptions.carveOuts) {
                return Promise.resolve();
            }
            return this.analyticsGatewaySvc.getCarveOuts()
                .then((res: any) => {
                    this.carveOutOptions.carveOuts = res.data;
                });
        }

        // #endregion
    }

    (function () {
        angular.module('admin.analytics')
            .service('analyticsSvc', AdminAnalyticsService);

    })();
}
