namespace admin.analytics {

    export class AdminAnalyticsService {

        isInitialized: { initialized: boolean } = {
            initialized: false
        }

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

        constructor(
            private analyticsGatewaySvc: IAnalyticsGatewayService,
            private gatewaySvc,
            private $q: ng.IQService,
            private $localStorage: LocalStorageService,
            private roleEnum,
            private $state: ng.ui.IState,
        ) { }

        // #region Outcome Scenarios
        getOutcomeScenarios = function () {
            // var promise = this.analyticsGatewaySvc.getOutcomeScenarios();
            var promise = Promise.resolve([]);
            return promise;
        }
        getOutcomeScenario = function (outcomeScenarioId) {
            // var promise = this.analyticsGatewaySvc.getOutcomeScenario(outcomeScenarioId);
            var promise = Promise.resolve({ outcomeScenarioId } as any);
            return promise;
        }
        createOutcomeScenario = function (model) {
            var promise = this.analyticsGatewaySvc.createOutcomeScenario(model);
            return promise;
        }
        deleteOutcomeScenario = function (outcomeScenarioId) {
            var promise = this.analyticsGatewaySvc.deleteOutcomeScenario(outcomeScenarioId);
            return promise;
        }
        // #endregion

        // #region Management Carve-Out

        getCarveOuts = function () {
            var promise = this.analyticsGatewaySvc.getCarveOuts();
            return promise;
        }

        getCarveOut = function (id) {
            var promise = this.analyticsGatewaySvc.getCarveOut(id);
            return promise;
        }

        createCarveOut = function (model) {
            var promise = this.analyticsGatewaySvc.createCarveOut(model);
            return promise;
        }

        deleteCarveOut = function (carveOutId) {
            var promise = this.analyticsGatewaySvc.deleteCarveOut(carveOutId);
            return promise;
        }
        // #endregion

    }

    (function () {
        angular.module('admin.analytics')
            .service('analyticsSvc', AdminAnalyticsService);

        //Injection notation needed for proper minification
        AdminAnalyticsService.$inject = ['analyticsGatewaySvc', 'gatewaySvc', '$q', '$localStorage', 'roleEnum', '$state'];

    })();
}
