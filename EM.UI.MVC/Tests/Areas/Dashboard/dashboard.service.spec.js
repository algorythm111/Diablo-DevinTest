(function() {
    describe('Dashboard services', function () {

        var $scope;
        var $q;
        var dashboardService;

        beforeEach(function () {
            angular.mock.module('dashboard', function ($provide) {
                $provide.service('dashboardGatewaySvc', function () {
                    this.getAwardVestingCountPromise = dummyArray();
                    this.getOptionExpirationCountPromise = dummyArray();
                    this.getPendingExerciseCountPromise = dummyObject();
                    this.getPlanListPromise = dummyArray();
                    this.getSecurityListPromise = dummyArray();
                    this.getPriceListPromise = dummyArray();
                    this.getBatchReportsPromise = dummyArray();
                });
            });
            module('dashboard');
        });

        beforeEach(inject(function (dashboardSvc,_$rootScope_, _$q_) {
            $q = _$q_;
            $scope = _$rootScope_;
            dashboardService = dashboardSvc;
        }));

        it('calls through to the gateway correctly', function() {
            var promise = dashboardService.getShareBalancePromise();
            expect(promise).not.toBeUndefined();
            promise = dashboardService.getSecuritiesPromise();
            expect(promise).not.toBeUndefined();
            promise = dashboardService.getPricesPromise();
            expect(promise).not.toBeUndefined();
            promise = dashboardService.getBatchReportsPromise();
            expect(promise).not.toBeUndefined();

        });


    });

})();
