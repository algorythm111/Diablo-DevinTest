(function() {
    'use strict';
    angular.module('reports').directive('filterDropdownMulti', dirFn);

    dirFn.$inject = ["$compile"];
    function dirFn($compile) {
        return {
            restrict: 'E',
            scope: {
                filterName: "@", // label's text for this input control
                inputVal: "=model", // standard ng-Model you pass in
                options: "=", // collection of data for the options
                chkVal : "@"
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
            template: '<div class="form form-group" ng-cloak>' +
                      '<label class="control-label">{{filterName | uppercase}}</label>' +
                      '<multiselect class="multiselect" ng-model="inputVal"' +
                      'options="p.identifier as p.value for p in options"' +
                      'header="-- All --" selected-header="options selected" multiple="true" complex-models="true"' +
                      'enable-filter="true" filter-placeholder="Filter..">' +
                      '</multiselect>' +
                      '</div>'

        }

    }


})();