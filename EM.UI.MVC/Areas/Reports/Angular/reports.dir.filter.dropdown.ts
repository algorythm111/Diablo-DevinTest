(function() {
    'use strict';
    angular.module('reports').directive('filterDropdown', dirFn);

    dirFn.$inject = ["$compile"];
    function dirFn($compile) {

        var controller = function($scope) {
            
            this.$onInit = () : void => {};
            
            var vm = this;
        }

        return {
            restrict: 'E',
            scope: {
                filterName: "@", // label's text for this input control
                model: "=", // standard ng-Model you pass in
                options: "=", // collection of data for the options
                selectChange: "&?"
            },          
            //TODO: make sure we can safely comment the compile function

            //compile: function () {
            //    return function (scope, element) {
            //        var attributes = element.prop("attributes");
            //        var input = element.find("select");
            //        //loop over all attributes and copy them to the <select/>
            //        $.each(attributes, function () {
            //            if (this.name !== "class") {
            //                input.attr(this.name, this.value);
            //            }
            //        });
            //        //$compile(input)(scope);
            //    }
            //},
            template: '<div class="form form-group">' +
                      '<label class="control-label" for="{{filterName}}-dropdown">{{filterName | uppercase}}</label>' +
                      '<select name="{{filterName}}" ng-model="model" class="form-control input-sm" ' +
                      'id="{{filterName}}-dropdown" element-modifier="inputValModifier" ng-change="selectChange()" ' +
                      'ng-options="item as item.value for item in options">' +
                      '<option value="" disabled>-- Choose --</option>' +
                      '</select>' +
                      '</div>'

        }
    }
    
})();