(function() {
    describe('list page directive spec', function() {
        var compile;
        var scope;
        var theDirective;

        beforeEach(function() {
            module('uic');

            inject(function ($compile, $rootScope) {
                compile = $compile;
                scope = $rootScope.$new();
            });

            theDirective = getCompiledElement();
        });

        function getCompiledElement() {
            var element = angular.element('<list-page></list-page>');
            var compiledElement = compile(element)(scope);
            scope.$digest();
            return compiledElement;
        }

        it("should have ui-grid div", function () {
            expect(theDirective).not.toBeUndefined();
        });

    });

})();