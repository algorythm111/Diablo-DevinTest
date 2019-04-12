(function () {
    describe('Administration services spec', function () {
        var pptService;
        var $scope;
        var $q;

        function dummyArray() {
            return function () {
                return {
                    then: function (callback) {
                        return callback([{ id: 1 }, { id: 2 }, { id: 3 }]);
                    }
                }
            }
        }

        function dummyObject() {
            return function () {
                return {
                    then: function (callback) {
                        return callback({ id: 1 });
                    }
                }
            }
        }

        beforeEach(function () {
            angular.mock.module('admin.participants', function ($provide) {
                $provide.service('participantGatewaySvc', function () {
                    this.getParticipantListPromise = dummyArray();
                    this.getOptions = dummyObject();
                    this.getCompensationSourceHistory = dummyArray();
                    this.getCitizenHistory = dummyArray();
                    this.getExerciseTaxTreatmentHistory = dummyArray();
                    this.getHomeCountryHistory = dummyArray();
                    this.getHostCountryHistory = dummyArray();
                    this.getExpatriateTaxStatusHistory = dummyArray();
                    this.getParticipant = dummyObject();
                    this.updateParticipant = dummyObject();
                    this.createParticipant = dummyObject();
                    this.deleteParticipant = dummyObject();
                });
            });
            module('admin.participants');
        });

        beforeEach(inject(function (participantSvc, _$rootScope_, _$q_) {
            $q = _$q_;
            $scope = _$rootScope_;

            pptService = participantSvc;//$injector.get('participantSvc');
            spyOn(pptService, 'getParticipant').and.callThrough();
            spyOn(pptService, 'getOptions').and.callThrough();

        }));

        it('verify services are present', function () {
            expect(angular.isDefined(pptService)).toEqual(true);
        });

        it('should initialize data with equityholder', function (done) {
            var eqhId = 1;
            var promise = pptService.initializeData(eqhId);
            promise.then(function() {
                    expect(pptService.getParticipant).toHaveBeenCalled();
                    expect(pptService.getOptions).toHaveBeenCalled();
                    expect(pptService.equityHolderId).toEqual(1);
                })
                .catch(function(err) {
                    expect(err).toBeUndefined();
                })
                .finally(done);

            $scope.$digest();

        });

        it('should initialize data with defaults', function () {
            var eqhId = 0;
            pptService.initializeData(eqhId);

            expect(pptService.getParticipant).not.toHaveBeenCalled();
            expect(pptService.getOptions).not.toHaveBeenCalled();
            expect(pptService.isInitialized.initialized).toEqual(true);
        });

        it('should have a valid initial validation context', function() {
            var isValid = pptService.validationContext.isValid();
            expect(isValid).toEqual(true);
        });

        it('should become invalid if profile form is invalid', function() {

            pptService.validationContext.profileForm = false;
            pptService.validationContext.employmentForm = true;
            pptService.validationContext.contactForm = true;

            var isValid = pptService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if employment form is invalid', function () {

            pptService.validationContext.profileForm = true;
            pptService.validationContext.employmentForm = false;
            pptService.validationContext.contactForm = true;

            var isValid = pptService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if contact form is invalid', function () {

            pptService.validationContext.profileForm = true;
            pptService.validationContext.employmentForm = true;
            pptService.validationContext.contactForm = false;

            var isValid = pptService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should become invalid if all forms are invalid', function () {

            pptService.validationContext.profileForm = false;
            pptService.validationContext.employmentForm = false;
            pptService.validationContext.contactForm = false;

            var isValid = pptService.validationContext.isValid();
            expect(isValid).toEqual(false);
        });

        it('should not double initialize if an equityHolder is already set', function () {
            pptService.isInitialized.initialized = true;
            var equityHolderId = 1;
            var result = pptService.initializeData(equityHolderId);
            expect(result).toEqual(true);
        });

    });

})();
