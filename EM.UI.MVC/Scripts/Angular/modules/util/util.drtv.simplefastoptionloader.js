(function () {
	angular
		.module("util")
		.directive('simplefastoptionloader', drtvFn);


	//drtvFn.$inject = [];

	function drtvFn() {
	    return {
	        restrict: 'A',
	        link: function (scope, elm, attrs, ctrl) {
	            var parent = elm[0].parentElement;
	            if (parent.tagName === 'SELECT') {

	                var select = parent;
	                var defaultValue = attrs.defaultvalue;
	                var currentChoice = attrs.currentchoice;

	                function updateOptions(data) {
	                    var fragment = document.createDocumentFragment();
	                    select.innerHTML = "";

	                    // Create default option
	                    var option = document.createElement("OPTION");
	                    option.value = ""
	                    option.innerHTML = defaultValue;
                        fragment.appendChild(option)

	                    if (angular.isArray(data)) {
	                        for (var i = 0; i < data.length; i++) {
	                            option = document.createElement("OPTION");
	                            option.value = data[i].id
	                            option.innerHTML = data[i].value;
	                            fragment.appendChild(option);
	                            if (currentChoice == data[i].id) {
	                                option.selected = true;
	                            }
	                        }
	                        select.appendChild(fragment);
	                    }
	                }

	                scope.$watch(attrs.data, function (newVal, oldVal) {
	                    updateOptions(newVal);
	                });

                    /*
	                scope.$watch(attrs.ngModel, function (newVal, oldVal) {
	                    var option = select.querySelector("option[value=\"" + newVal + "\"]");
	                    if (option) {
	                        option.selected = true;
	                        option.setAttribute('selected', 'selected');
	                    }
	                });

	                select.addEventListener("change", function (event) {
	                    ctrl.$setViewValue(select.selectedOptions[0].value);
	                });
                    */

	            }// end element[0].tagName === 'SELECT'
	        }// end link function
	    };
	}

})();
