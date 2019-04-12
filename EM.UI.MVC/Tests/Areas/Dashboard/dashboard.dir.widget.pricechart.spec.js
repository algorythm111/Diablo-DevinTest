(function() {
    describe('Dashboard price chart widget tests', function() {
        var scope;
        var $q;
        var dashboardGateway;
        var theDirective;
        var compile;

        beforeEach(function() {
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

        function dummyArrayPromiseForPrices($q) {
            var deferredValue = $q.defer();
            var dummyArray = [{ security: { securityName: 'foo1' }, prices: [] }, { security: { securityName: 'foo2' }, prices: [] }];
            deferredValue.resolve(dummyArray);
            return deferredValue.promise;
        }

        beforeEach(inject(function (dashboardGatewaySvc, _$q_, $templateCache, $location, $compile, $rootScope, $sce) {
            $q = _$q_;
            dashboardGateway = dashboardGatewaySvc;

            var vm = {
                priceData: dummyArrayPromiseForPrices($q)
            }

            var directiveTemplateUrl = $sce.trustAsResourceUrl("/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.pricechart.html");
            var directiveTemplate = null;
            var req = new XMLHttpRequest();
            req.onload = function () {
                directiveTemplate = this.responseText;
            }

            req.open("get", directiveTemplateUrl, false);
            req.send();
            $templateCache.put(directiveTemplateUrl, directiveTemplate);
            compile = $compile;
            scope = $rootScope.$new();
            scope.vm = vm;
            theDirective = compile(' <widget-price-chart header="Prices" data="vm.priceData"></widget-price-chart>')(scope);
            scope.$digest();
        }));

        it('should render', function () {
            var directiveHtml = $(theDirective).html();
            expect(directiveHtml).toBeDefined();
        });

        it('should have a header', function () {

            var header = $(theDirective).find('.card-heading');
            expect(header[0].innerText.indexOf('Prices') > -1).toEqual(true);
        });

    });

})();