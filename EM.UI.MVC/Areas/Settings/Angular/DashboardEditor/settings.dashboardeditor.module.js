(function () {
	angular.module("settings.dashboardEditor", 
	    ["tokenmgmt"
	        , "gateway"
	        , "ngResource"
	        , 'ngAnimate'
	        , 'treasure-overlay-spinner'
	        , 'ui.router'
	        , "ui.bootstrap"
	        , 'ngStorage'
	        , 'account'
	        , 'ngAria'
	        , 'util'
	        , "checklist-model"
	        , "jcs-autoValidate"
	        , "uic"
	        , "angular-confirm"
	    ]);
	angular.element(document).ready(function () {
		angular.bootstrap(document.getElementById("settings.dashboardEditor"), ["settings.dashboardEditor"]);
	});
})();
