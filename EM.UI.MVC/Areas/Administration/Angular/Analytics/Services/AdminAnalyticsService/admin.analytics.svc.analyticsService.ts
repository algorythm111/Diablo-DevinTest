namespace admin.analytics {

    export class AdminAnalyticsService {

        readonly MaxAllocationPct = 100;
        readonly AllocationPctErrorMessage = 'Total Carve-Out Allocation Greater than 100%'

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
            comment: string;
            validationMessage?: string;
        }>;

        preselectedParticipants: {
            rows: EquityHolder[]
        } = {
                rows: []
            }

        carveOutOptions: { carveOuts?: IManagementCarveOut[] } = {}

        currentDisplayedRows: number;
        totalAvailableRows: number;

        isValidNewCarveOutAllocation = false;

        isLoading = false;
        submitted = false;

        get totalPercentAllocation() {
            return this.newCarveOutAllocations && this.newCarveOutAllocations
                .reduce(
                    (acc, allocation) => acc += allocation.percentAllocated, 0
                );
        }

        get allocationsDto() {
            const allocationsDto = this.newCarveOutAllocations && this.newCarveOutAllocations
                .filter(x => x.isSelectedToCreate)
                .map(x => ({
                    allocationDate: x.allocationDate,
                    carveOutId: x.carveOut.id,
                    comment: x.comment,
                    equityHolderId: x.equityHolder.id,
                    percentAllocated: x.percentAllocated
                } as CarveOutAllocation));
            return allocationsDto;
        }

        public static readonly $inject = [
            'analyticsGatewaySvc',
            'uiAlertsService',
            '$q',
            '$localStorage',
            'roleEnum',
            '$state'
        ];

        constructor(
            private analyticsGatewaySvc: AnalyticsGatewayService,
            private uiAlertsService: uic.UiAlertsService,
            private $q: ng.IQService,
            private $localStorage: LocalStorageService,
            private roleEnum: RoleEnum,
            private $state: ng.ui.IState,
        ) { }

        // #region Outcome Scenarios
        getOutcomeScenarios(): IPromise<{ data: OutcomeScenario[] }> {
            var promise = this.analyticsGatewaySvc.getOutcomeScenarios();
            return promise;
        }

        getOutcomeScenario(outcomeScenarioId: number): IPromise<{ data: OutcomeScenario }> {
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

        deleteOutcomeScenario(outcomeScenarioIds: number[]): IPromise<util.interfaces.ISaveResult> {
            var promise = this.analyticsGatewaySvc.deleteOutcomeScenario(outcomeScenarioIds);
            return promise;
        }

        getOutcomeScenarioOptions() {
            var promise = this.analyticsGatewaySvc.getOutcomeScenarioOptions();
            return promise;
        }

        navigateToOutcomeScenarioList() {
            window.location.href = '/em/Administration/Analytics/Index#/OutcomeScenarios';
        }

        navigateToOutcomeScenarioEditPage(scenario: OutcomeScenario) {
            const { scenarioType, scenarioId } = scenario;
            switch (scenarioType) {
                case OutcomeScenarioType.PIU:
                    window.location.href = `/em/Administration/Analytics/OutcomeScenario#/PIUScenario/${scenarioId}`;
                    break;
                case OutcomeScenarioType.Standard:
                default:
                    window.location.href = `/em/Administration/Analytics/OutcomeScenario#/Scenario/${scenarioId}`;
                    break;
            }
        }

        navigateToOutcomeScenarioCreatePage(scenarioType?: OutcomeScenarioType) {
            switch (scenarioType) {
                case OutcomeScenarioType.PIU:
                    window.location.href = '/em/Administration/Analytics/OutcomeScenario#/NewPIUScenario';
                    break;
                case OutcomeScenarioType.Standard:
                default:
                    window.location.href = '/em/Administration/Analytics/OutcomeScenario#/NewScenario';
                    break;
            }
        }
        navigateToReportsPage() {
            window.location.href = '/em/Administration/Analytics/OutcomeScenario#/Reports';
        }
        // #endregion

        // #region Management Carve-Out

        getCarveOuts() {
            var promise = this.analyticsGatewaySvc.getCarveOuts();
            return promise;
        }

        getCarveOut(id: number) {
            var promise = this.analyticsGatewaySvc.getCarveOut(id)
                .then(res => {
                    if (res.data && res.data.issueDate) {
                        res.data.issueDate = this.parseDate(res.data.issueDate as any);
                    }
                    return res;
                });
            return promise;
        }

        createCarveOut(model: IManagementCarveOut) {
            var promise = this.analyticsGatewaySvc.createCarveOut(model);
            return promise;
        }

        updateCarveOut(carveOutId: number, model: IManagementCarveOut) {
            var promise = this.analyticsGatewaySvc.updateCarveOut(carveOutId, model);
            return promise;
        }

        deleteCarveOut(carveOutId: number) {
            var promise = this.analyticsGatewaySvc.deleteCarveOut(carveOutId);
            return promise;
        }

        navigateToCarveOutListPage() {
            window.location.href = '/em/Administration/Analytics/Index#/ManagementCarveOut';
        }

        navigateToCarveOutCreatePage() {
            window.location.href = '/em/Administration/Analytics/CarveOut#/NewCarveOut';
        }

        navigateToCarveOutEditPage(carveOutId: number) {
            window.location.href = `/em/Administration/Analytics/CarveOut#/CarveOut/${carveOutId}`;
        }
        // #endregion

        // #region  Carve-Out Allocation
        validateAndCreateCarveOutAllocation(onlyValidate: boolean) {
            this.uiAlertsService.clearAlerts();

            if (onlyValidate) {
                this.validateCarveOutAllocation(this.allocationsDto)
                    .then(valid => {
                        this.isValidNewCarveOutAllocation = valid;
                    });
            } else {
                this.createCarveOutAllocation(this.allocationsDto);
            }

        }

        getCarveOutAllocations() {
            const promise = this.analyticsGatewaySvc.getCarveOutAllocations();
            return promise;
        }

        getCarveOutAllocation(id: number) {
            const promise = this.analyticsGatewaySvc.getCarveOutAllocation(id)
                .then(res => {
                    if (res.data && res.data.allocationDate) {
                        res.data.allocationDate = this.parseDate(res.data.allocationDate as any);
                    }
                    return res.data;
                });
            return promise;
        }

        updateCarveOutAllocation(id: number, allocation: CarveOutAllocation) {
            const promise = this.analyticsGatewaySvc.updateCarveOutAllocation(id, allocation);
            return promise;
        }

        getParticipants(pageSize: number, pageNum: number, asOfDate: Date, filters: any) {
            const promise = this.analyticsGatewaySvc.getParticipants(pageSize, pageNum, asOfDate, filters);
            return promise;
        }

        getProposedSecurities() {
            var promise = this.analyticsGatewaySvc.getProposedSecurities();
            return promise;
        }

        initNewCarveOutAllocation() {
            this.carveOutAllocation = {};
        }

        initCarveOutOptions(): ng.IPromise<void> {
            if (this.carveOutOptions.carveOuts) {
                return Promise.resolve();
            }
            return this.analyticsGatewaySvc.getCarveOutsForAllocation()
                .then((res) => {
                    this.carveOutOptions.carveOuts = res.data;
                });
        }

        goToCarveOutAllocationList() {
            window.location.href = '/em/Administration/Analytics/Index#/CarveOutAllocation';
        }

        deleteCarveOutAllocations(ids: number[]) {
            var promise = this.analyticsGatewaySvc.deleteCarveOutAllocation(ids);
            return promise;
        }

        navigateToCarveOutAllocationCreatePage() {
            window.location.href = '/em/Administration/Analytics/CarveOutAllocation#/ParticipantSelection';
        }

        navigateToCarveOutAllocationEditPage(allocation: CarveOutAllocation) {
            window.location.href = `/em/Administration/Analytics/CarveOutAllocationDetail#/Allocation/${allocation.allocationId}`;
        }

        // #endregion

        // #region Waterfall Analysis
        getWaterfallAnalysisOptions() {
            var promise = this.analyticsGatewaySvc.getWaterfallAnalysisOptions();
            return promise;
        }
        // #endregion

        //#region Methods: Private
        private validateCarveOutAllocation(allocations: CarveOutAllocation[]) {
            this.uiAlertsService.clearAlerts();
            let valid = true;

            this.uiAlertsService.addNew('info', 'Validation', 'Validation ...');

            return this.analyticsGatewaySvc.validateCarveOutAllocations(allocations)
                .then(validationResult => {
                    valid = validationResult.isValid;
                    this.isValidNewCarveOutAllocation = valid;

                    this.uiAlertsService.clearAlerts();
                    if (valid) {
                        this.newCarveOutAllocations.forEach(a => a.validationMessage = null);
                    } else {
                        this.newCarveOutAllocations.forEach(a => a.validationMessage = this.AllocationPctErrorMessage);
                        this.uiAlertsService.clearAndErrors('Allocation', validationResult.errors.map(e => e.errorMessage));
                    }

                    return valid
                });

        }
        private createCarveOutAllocation(allocationsDto: CarveOutAllocation[]) {
            this.isLoading = true;
            this.uiAlertsService.clearAndSaving();

            this.analyticsGatewaySvc.createCarveOutAllocations(allocationsDto)
                .then(r => {
                    if (r.successful) {
                        this.submitted = true;
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            message: `${this.newCarveOutAllocations.length} allocation(s) have been created`,
                            type: 'success'
                        });
                        setTimeout(() => this.goToCarveOutAllocationList(), 200);
                    } else {
                        this.uiAlertsService.clearAndErrors('Create Allocations', r.errors);
                    }
                })
                .catch(e => {
                    console.error(e);
                    this.uiAlertsService.clearAndError('Saving', 'Error while creating Allocations');
                })
                .finally(() => this.isLoading = false);
        }
        private parseDate(dateStr: string): Date {
            const dateVal = Date.parse(dateStr);
            const date = dateVal ? new Date(dateVal) : null;
            return date;
        }
        //#endregion
    }

    (function () {
        angular.module('admin.analytics')
            .service('analyticsSvc', AdminAnalyticsService);

    })();
}
