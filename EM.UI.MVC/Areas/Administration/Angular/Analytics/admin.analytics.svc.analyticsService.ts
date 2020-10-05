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
            private analyticsGatewaySvc,
            private gatewaySvc,
            private $q,
            private $localStorage,
            private roleEnum,
            private $state
        ) {

            console.log(Date.now());
        }

        // #region Outcome Scenarios
        getOutcomeScenarios = function () {
            // var promise = this.analyticsGateway.getOutcomeScenarios();
            var promise = Promise.resolve([]);
            return promise;
        }
        getOutcomeScenario = function (outcomeScenarioId) {
            // var promise = this.analyticsGateway.getOutcomeScenario(outcomeScenarioId);
            var promise = Promise.resolve({ outcomeScenarioId } as any);
            return promise;
        }
        createOutcomeScenario = function (model) {
            var promise = this.participantGateway.createOutcomeScenario(model);
            return promise;
        }
        deleteOutcomeScenario = function (outcomeScenarioId) {
            var promise = this.participantGateway.deleteOutcomeScenario(outcomeScenarioId);
            return promise;
        }
        // #endregion

        // #region Management Carve-Out

        getCarveOuts = function () {
            var promise = this.analyticsGateway.getCarveOuts();
            return promise;
        }

        getCarveOut = function (id) {
            var promise = this.analyticsGateway.getCarveOut(id);
            return promise;
        }

        createCarveOut = function (model) {
            var promise = this.analyticsGateway.createCarveOut(model);
            return promise;
        }

        deleteCarveOut = function (carveOutId) {
            var promise = this.analyticsGateway.deleteCarveOut(carveOutId);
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
