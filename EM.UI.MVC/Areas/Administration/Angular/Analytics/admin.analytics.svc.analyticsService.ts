namespace admin.analytics {
    (function () {
        angular.module("admin.analytics")
            .service("analyticsSvc", svcFn);

        //Injection notation needed for proper minification
        svcFn.$inject = ["analyticsGatewaySvc", "gatewaySvc", "$q", "$localStorage", "roleEnum", "$state"];

        function svcFn(analyticsGatewaySvc, gatewaySvc, $q, $localStorage, roleEnum, $state) {
            var me = this;
            me.analyticsGateway = analyticsGatewaySvc;

            me.isInitialized = {
                initialized: false
            };

            me.outcomeScenario = null;

            me.availablePayputBases = [
                { value: "Enterprise Value", type: "EnterpriseValue" },
                { value: "Distributable Equity", type: "DistributableEquity" },
            ];

            me.availableCarveOutBases = [
                { value: "Fixed Amount ($)", type: "FixedAmount" },
                { value: "Fixed Rate (%)", type: "FixedRate" },
                { value: "Variable Amount ($)", type: "VariableAmount" },
                { value: "Variable Rates (%)", type: "VariableRate" },
            ];

            me.getCarveOuts = function () {
                var promise = me.analyticsGateway.getCarveOuts();
                return promise;
            }

            me.getCarveOut = function (id) {
                var promise = me.analyticsGateway.getCarveOut(id);
                return promise;
            }

            me.createCarveOut = function (model) {
                var promise = me.participantGateway.createCarveOut(model);
                return promise;
            }

            me.deleteCarveOut = function (carveOutId) {
                var promise = me.participantGateway.deleteCarveOut(carveOutId);
                return promise;
            }
        }
    })();
}
