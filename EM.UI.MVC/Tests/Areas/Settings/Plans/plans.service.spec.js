(function () {
    describe('Plan services spec', function () {
        var planService;
        var $scope;
        var $q;

        beforeEach(function () {
    
            angular.mock.module('settings.plans', function ($provide) {
                $provide.service('planGatewaySvc', function () {
                    this.getSecurityListPromise = dummyArray();
                    this.getPlanListPromise = dummyArray();
                    this.getPlanDetailPromise = dummyObject();
                    this.getPlanReserveShareParametersPromise = dummyArray();
                    this.getPlanReserveSharesPromise = dummyArray();
                    this.getPlanGrantNamingRulesPromise = dummyArray();
                    this.getPlanProvisionsPromise = dummyArray();
                    this.getPlanFMVDefinitionsPromise = dummyArray();
                    this.getPlanRoundingRulesPromise = dummyArray();
                    this.getPlanTaxPaymentConfigsPromise = dummyArray();
                    this.getPlanDEUConfigsPromise = dummyArray();
                    this.getPlanTerminationConfigsPromise = dummyArray();
                    this.getPlanExercisePaymentShareElectionsPromise = dummyArray();
                    this.updatePlan = dummyObject();
                    this.createPlan = dummyObject();
                    this.deletePlan = dummyObject();
                });
            });
            module('settings.plans');
        });

        beforeEach(inject(function (planSvc, _$rootScope_, _$q_) {
            planService = planSvc;

            $q = _$q_;
            $scope = _$rootScope_;

            spyOn(planService, 'getPlanDetail').and.callThrough();
            spyOn(planService, 'getPlanReserveShareParameters').and.callThrough();
            spyOn(planService, 'getPlanReserveShares').and.callThrough();
            spyOn(planService, 'getPlanGrantNamingRules').and.callThrough();
            spyOn(planService, 'getPlanProvisions').and.callThrough();
            spyOn(planService, 'getPlanFMVDefinitions').and.callThrough();
            spyOn(planService, 'getPlanRoundingRules').and.callThrough();
            spyOn(planService, 'getPlanTaxPaymentConfigs').and.callThrough();
            spyOn(planService, 'getPlanDEUConfigs').and.callThrough();
            spyOn(planService, 'getPlanTerminationConfigs').and.callThrough();
            spyOn(planService, 'getPlanExercisePaymentShareElections').and.callThrough();
        }));

        it('verify services are present', function () {
            expect(angular.isDefined(planService)).toEqual(true);
        });

        it('should initialize data with plan', function (done) {
            var planId = 1;
            var promise = planService.initializeData(planId);

            promise.then(function() {
                    expect(planService.getPlanDetail).toHaveBeenCalled();
                    expect(planService.getPlanReserveShareParameters).toHaveBeenCalled();
                    expect(planService.getPlanReserveShares).toHaveBeenCalled();
                    expect(planService.getPlanGrantNamingRules).toHaveBeenCalled();
                    expect(planService.getPlanProvisions).toHaveBeenCalled();
                    expect(planService.getPlanFMVDefinitions).toHaveBeenCalled();
                    expect(planService.getPlanRoundingRules).toHaveBeenCalled();
                    expect(planService.getPlanTaxPaymentConfigs).toHaveBeenCalled();
                    expect(planService.getPlanDEUConfigs).toHaveBeenCalled();
                    expect(planService.getPlanTerminationConfigs).toHaveBeenCalled();
                    expect(planService.getPlanExercisePaymentShareElections).toHaveBeenCalled();
                    expect(planService.planId).toEqual(1);
                })
                .catch(function(err) {
                    expect(err).toBeUndefined();
                })
                .finally(done);

            $scope.$digest();

        });

        it('should initialize data with defaults', function () {
            var planId = 0;
            planService.initializeData(planId);

            expect(planService.getPlanDetail).not.toHaveBeenCalled();
            expect(planService.getPlanReserveShareParameters).not.toHaveBeenCalled();
            expect(planService.getPlanReserveShares).not.toHaveBeenCalled();
            expect(planService.getPlanGrantNamingRules).not.toHaveBeenCalled();
            expect(planService.getPlanProvisions).not.toHaveBeenCalled();
            expect(planService.getPlanFMVDefinitions).not.toHaveBeenCalled();
            expect(planService.getPlanRoundingRules).not.toHaveBeenCalled();
            expect(planService.getPlanTaxPaymentConfigs).not.toHaveBeenCalled();
            expect(planService.getPlanDEUConfigs).not.toHaveBeenCalled();
            expect(planService.getPlanTerminationConfigs).not.toHaveBeenCalled();
            expect(planService.getPlanExercisePaymentShareElections).not.toHaveBeenCalled();

            expect(planService.isInitialized.initialized).toEqual(true);
        });

        it('should have a valid initial validation context', function () {
            var isValid = planService.validationContext.isValid();
            expect(isValid).toEqual(true);
        });

        it('should become invalid if profile form is invalid', function () {

            planService.validationContext.profileForm = false;
            planService.validationContext.fmvForm = true;
            planService.validationContext.roundingForm = true;
            planService.validationContext.transactionsForm = true;

            var isValid = planService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if FMV form is invalid', function () {
            planService.validationContext.profileForm = true;
            planService.validationContext.fmvForm = false;
            planService.validationContext.roundingForm = true;
            planService.validationContext.transactionsForm = true;

            var isValid = planService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if rounding form is invalid', function () {
            planService.validationContext.profileForm = true;
            planService.validationContext.fmvForm = true;
            planService.validationContext.roundingForm = false;
            planService.validationContext.transactionsForm = true;

            var isValid = planService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if transactions form is invalid', function () {
            planService.validationContext.profileForm = true;
            planService.validationContext.fmvForm = true;
            planService.validationContext.roundingForm = true;
            planService.validationContext.transactionsForm = false;

            var isValid = planService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if all forms are invalid', function () {
            planService.validationContext.profileForm = false;
            planService.validationContext.fmvForm = false;
            planService.validationContext.roundingForm = false;
            planService.validationContext.transactionsForm = false;

            var isValid = planService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it ('should correctly find selected award types', function() {
            planService.planDetail.linkedAwardTypes = ['ISO', 'ISO', 'ISO', 'ISO', 'NQSO', 'NQSO', 'CSPU', 'RSU'];
            var selected = planService.selectedAwardTypes();

            expect(selected).toContain('ISO');
            expect(selected).toContain('NQSO');
            expect(selected).toContain('CSPU');
            expect(selected).toContain('RSU');
            expect(selected.length).toEqual(4);
        });

        it('should not double initialize if a plan is already set', function() {
            planService.isInitialized.initialized = true;
            var planId = 1;
            var result = planService.initializeData(planId);
            expect(result).toEqual(true);
        });


    });

})();
