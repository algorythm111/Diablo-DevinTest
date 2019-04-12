(function () {
    describe('actions dropdown directive spec', function () {
        var compile;
        var scope;
        var theDirective;
        var vm;
        beforeEach(function () {
            module('uic');
            vm = {
                actions: [{ displayName: "name1", action: "action1" }, { displayName: "name2", action: "action2" }],
                actionMenuBtnSzClass: "btn-lg",
                actionMenuName: "Save"
            }
            inject(function ($templateCache, $location, $compile, $rootScope, $sce) {
                var directiveTemplateUrl = $sce.trustAsResourceUrl("/em/Scripts/Angular/modules/uicomponents/actionsdropdown.template.html");
                var directiveTemplate = null;
                var req = new XMLHttpRequest();
                req.onload = function() {
                    directiveTemplate = this.responseText;
                }

                req.open("get", directiveTemplateUrl, false);
                req.send();
                $templateCache.put(directiveTemplateUrl, directiveTemplate);
                compile = $compile;
                scope = $rootScope.$new();
                scope.vm = vm;
                theDirective = compile('<actions-dropdown action-list="vm.actions"></actions-dropdown>')(scope);
                scope.$digest();
            });
        });


        it("should have the directive menu", function () {
            var directiveHtml = $(theDirective).html();
            expect(directiveHtml).toBeDefined();
        });

        it("should have the dropdown menu", function () {
            var dropdownDiv = $(theDirective).find('.dropdown');
            expect(dropdownDiv).toBeDefined();
        });

        it("should have 2 actions", function () {
            var dropdownDiv = $(theDirective).find('.dropdown');
            var actionListItemsLength = dropdownDiv.find('li').length;
            expect(actionListItemsLength).toEqual(2);
        });

    });

})();