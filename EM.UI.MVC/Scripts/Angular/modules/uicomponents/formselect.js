(function () {
    'use strict';

    angular.module("uic").directive("formSelect", directiveFunction);

    directiveFunction.$inject = ["$compile"];
    function directiveFunction($compile) {

        return {
            restrict: 'E',
            scope: {
                labeltext: "@", // label's text for this input control
                inputVal: "=model", // standard ng-Model you pass in
                itemList: "=itemList", // collection of data for the options
                itemDisplayName: "@itemDisplayName", // property of an item to render as the display name
                itemKey: "@itemKey" // property of an item to use as the unique key
            },
            compile: function () {
                return function (scope, element) {
                    var attributes = element.prop("attributes");
                    var input = element.find("select");
                    //loop over all attributes and copy them to the <select/>
                    $.each(attributes, function () {
                        if (this.name !== "class") {
                            input.attr(this.name, this.value);
                        }
                    });
                    $compile(input)(scope);
                }
            },
            template:   '<div class="form form-group">' +
                        '<label class="control-label" for="name">{{labeltext}}</label>' +
                        '<select name="name" ng-model="inputVal" class="form-control input-sm" element-modifier="inputValModifier" ' +
                        'ng-options="item.{{itemKey}} as item.{{itemDisplayName}} for item in itemList | orderBy: \'{{itemDisplayName}}\'"></select>' +
                        '</div>'

        }

    }

})();