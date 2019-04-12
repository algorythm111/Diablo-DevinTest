(function() {
    'use strict';

    angular.module("uic").directive("formInput", directiveFunction);

    directiveFunction.$inject = ["$compile", "$filter"];
    function directiveFunction($compile, $filter) {
        return {
            restrict: 'E',
            scope: {
                labeltext: "@", // label's text for this input control
                inputVal: "=model", // standard ng-Model you pass in
                format: "@",    // filter for the input
                alignclass: "@",
                isRequired: "@?isrequired"
            },
            compile: function () {
                return {
                    post: function (scope, elem, attr) {
                        var attributes = elem.prop("attributes");
                        var input = elem.find("input");
                        //loop over all attributes and copy them to the <input/>
                        $.each(attributes, function () {
                            if (this.name !== "class") {
                                input.attr(this.name, this.value);
                            }
                            if (this.name == "alignclass" && this.value == "pull-right") {
                                input.attr("style", "text-align: right");
                            }
                        });

                        if (scope.format) {
                            //filtered value is what we display to the user. This can have commas 
                            scope.filteredValue = angular.copy(scope.inputVal);
                            // In case the value isn't set by the time directive is called we'll keep checking till it gets set
                            scope.$watch('inputVal',
                                function () {
                                    if (!scope.filteredValue) scope.filteredValue = scope.inputVal;
                                });
                            if (scope.filteredValue) {
                                if (scope.format) {
                                    scope.filteredValue = $filter(scope.format)(scope.filteredValue);
                                }
                                scope.$watch('filteredValue',
                                    function (value) {
                                        if (scope.format) {
                                            if (scope.format == "number") {
                                                value = value.replace(/,/g, "");
                                            }
                                            scope.inputVal = Number(value);
                                            scope.filteredValue = $filter(scope.format)(value);
                                        } else {
                                            scope.inputVal = value;
                                        }
                                    });
                            }
                        }
                       
                        $compile(input)(scope);
                    }
                }
            },
            template: '<div class="form form-group">' +
                      '<label class="control-label" ng-class="alignclass" for="name">{{labeltext}}</label>' +
                      '<input type="type" class="form-control input-sm" name="name" element-modifier="inputValModifier" ng-model="inputVal" ng-required="isRequired" />' +
                      '</div>'

        }

    }

})();