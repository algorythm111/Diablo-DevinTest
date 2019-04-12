(function () {
	angular
		.module("util")
		.directive('autofocus', drtvFn);


	drtvFn.$inject = ["$timeout"];
	function drtvFn($timeout) {
		return {
			require: 'ngModel',
			restrict: 'A',
			link: function (scope, element, attrs) {
				$timeout(function () {
					element[0].focus();
					element[0].select();
				}, 100);
					
			}
		};
	}

})();
